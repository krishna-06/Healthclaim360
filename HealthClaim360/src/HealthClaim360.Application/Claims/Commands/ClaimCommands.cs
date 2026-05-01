using HealthClaim360.Application.Common;
using HealthClaim360.Domain.Enums;
using MediatR;

namespace HealthClaim360.Application.Claims.Commands;

public record SubmitClaimCommand(
    string MemberId,
    string ProviderId,
    string DiagnosisCode,
    string ProcedureCode,
    decimal ClaimAmount,
    DateTime ServiceDate,
    string SubmittedBy
) : IRequest<ApiResponse<ClaimDto>>;

public record UpdateClaimStatusCommand(
    Guid ClaimId,
    ClaimStatus NewStatus,
    decimal? ApprovedAmount,
    string? RejectionReason,
    string UpdatedBy
) : IRequest<ApiResponse<ClaimDto>>;

public record DeleteClaimCommand(Guid ClaimId) : IRequest<ApiResponse<bool>>;
