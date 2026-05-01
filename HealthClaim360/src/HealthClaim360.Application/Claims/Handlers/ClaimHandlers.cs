using HealthClaim360.Application.Claims.Commands;
using HealthClaim360.Application.Claims.Queries;
using HealthClaim360.Application.Common;
using HealthClaim360.Domain.Entities;
using HealthClaim360.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthClaim360.Application.Claims.Handlers;

public class SubmitClaimHandler : IRequestHandler<SubmitClaimCommand, ApiResponse<ClaimDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<SubmitClaimHandler> _logger;

    public SubmitClaimHandler(IUnitOfWork unitOfWork, IKafkaProducer kafkaProducer, ILogger<SubmitClaimHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<ApiResponse<ClaimDto>> Handle(SubmitClaimCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var claim = new Claim
            {
                ClaimNumber = $"CLM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}",
                MemberId = request.MemberId,
                ProviderId = request.ProviderId,
                DiagnosisCode = request.DiagnosisCode,
                ProcedureCode = request.ProcedureCode,
                ClaimAmount = request.ClaimAmount,
                ServiceDate = request.ServiceDate,
                CreatedBy = request.SubmittedBy
            };

            var savedClaim = await _unitOfWork.Claims.AddAsync(claim, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Publish to Kafka for async processing
            await _kafkaProducer.PublishAsync("claims-submitted", new
            {
                ClaimId = savedClaim.Id,
                ClaimNumber = savedClaim.ClaimNumber,
                MemberId = savedClaim.MemberId,
                Amount = savedClaim.ClaimAmount,
                SubmittedAt = DateTime.UtcNow
            }, cancellationToken);

            _logger.LogInformation("Claim {ClaimNumber} submitted successfully", savedClaim.ClaimNumber);

            return new ApiResponse<ClaimDto>(true, "Claim submitted successfully", MapToDto(savedClaim));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting claim for member {MemberId}", request.MemberId);
            return new ApiResponse<ClaimDto>(false, "Failed to submit claim", null, new[] { ex.Message });
        }
    }

    private static ClaimDto MapToDto(Claim claim) => new(
        claim.Id, claim.ClaimNumber, claim.MemberId, claim.ProviderId,
        claim.DiagnosisCode, claim.ProcedureCode, claim.ClaimAmount,
        claim.ApprovedAmount, claim.Status, claim.ServiceDate,
        claim.SubmittedDate, claim.ProcessedDate, claim.RejectionReason
    );
}

public class GetClaimByIdHandler : IRequestHandler<GetClaimByIdQuery, ApiResponse<ClaimDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetClaimByIdHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ClaimDto>> Handle(GetClaimByIdQuery request, CancellationToken cancellationToken)
    {
        var claim = await _unitOfWork.Claims.GetByIdAsync(request.ClaimId, cancellationToken);
        if (claim is null)
            return new ApiResponse<ClaimDto>(false, "Claim not found", null);

        return new ApiResponse<ClaimDto>(true, "Success", MapToDto(claim));
    }

    private static ClaimDto MapToDto(Claim claim) => new(
        claim.Id, claim.ClaimNumber, claim.MemberId, claim.ProviderId,
        claim.DiagnosisCode, claim.ProcedureCode, claim.ClaimAmount,
        claim.ApprovedAmount, claim.Status, claim.ServiceDate,
        claim.SubmittedDate, claim.ProcessedDate, claim.RejectionReason
    );
}

public class GetAllClaimsHandler : IRequestHandler<GetAllClaimsQuery, ApiResponse<IEnumerable<ClaimDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllClaimsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IEnumerable<ClaimDto>>> Handle(GetAllClaimsQuery request, CancellationToken cancellationToken)
    {
        var claims = await _unitOfWork.Claims.GetAllAsync(cancellationToken);
        var dtos = claims.Select(c => new ClaimDto(
            c.Id, c.ClaimNumber, c.MemberId, c.ProviderId,
            c.DiagnosisCode, c.ProcedureCode, c.ClaimAmount,
            c.ApprovedAmount, c.Status, c.ServiceDate,
            c.SubmittedDate, c.ProcessedDate, c.RejectionReason
        ));
        return new ApiResponse<IEnumerable<ClaimDto>>(true, "Success", dtos);
    }
}

public class UpdateClaimStatusHandler : IRequestHandler<UpdateClaimStatusCommand, ApiResponse<ClaimDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<UpdateClaimStatusHandler> _logger;

    public UpdateClaimStatusHandler(IUnitOfWork unitOfWork, IKafkaProducer kafkaProducer, ILogger<UpdateClaimStatusHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public async Task<ApiResponse<ClaimDto>> Handle(UpdateClaimStatusCommand request, CancellationToken cancellationToken)
    {
        var claim = await _unitOfWork.Claims.GetByIdAsync(request.ClaimId, cancellationToken);
        if (claim is null)
            return new ApiResponse<ClaimDto>(false, "Claim not found", null);

        claim.Status = request.NewStatus;
        claim.ProcessedDate = DateTime.UtcNow;
        claim.UpdatedAt = DateTime.UtcNow;

        if (request.ApprovedAmount.HasValue)
            claim.ApprovedAmount = request.ApprovedAmount.Value;

        if (!string.IsNullOrEmpty(request.RejectionReason))
            claim.RejectionReason = request.RejectionReason;

        await _unitOfWork.Claims.UpdateAsync(claim, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _kafkaProducer.PublishAsync("claims-status-updated", new
        {
            ClaimId = claim.Id,
            ClaimNumber = claim.ClaimNumber,
            NewStatus = claim.Status.ToString(),
            ProcessedAt = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation("Claim {ClaimNumber} status updated to {Status}", claim.ClaimNumber, claim.Status);

        return new ApiResponse<ClaimDto>(true, "Claim status updated successfully", new ClaimDto(
            claim.Id, claim.ClaimNumber, claim.MemberId, claim.ProviderId,
            claim.DiagnosisCode, claim.ProcedureCode, claim.ClaimAmount,
            claim.ApprovedAmount, claim.Status, claim.ServiceDate,
            claim.SubmittedDate, claim.ProcessedDate, claim.RejectionReason
        ));
    }
}
