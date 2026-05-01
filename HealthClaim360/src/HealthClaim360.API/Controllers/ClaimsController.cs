using HealthClaim360.Application.Claims.Commands;
using HealthClaim360.Application.Claims.Queries;
using HealthClaim360.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthClaim360.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
public class ClaimsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ClaimsController> _logger;

    public ClaimsController(IMediator mediator, ILogger<ClaimsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all claims
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClaimDto>>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllClaimsQuery(), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get claim by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ClaimDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetClaimByIdQuery(id), cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get claims by member ID
    /// </summary>
    [HttpGet("member/{memberId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClaimDto>>), 200)]
    public async Task<IActionResult> GetByMemberId(string memberId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetClaimsByMemberIdQuery(memberId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get claim by claim number
    /// </summary>
    [HttpGet("number/{claimNumber}")]
    [ProducesResponseType(typeof(ApiResponse<ClaimDto>), 200)]
    public async Task<IActionResult> GetByClaimNumber(string claimNumber, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetClaimByNumberQuery(claimNumber), cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Submit a new claim
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ClaimDto>), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Submit([FromBody] CreateClaimDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var command = new SubmitClaimCommand(
            dto.MemberId,
            dto.ProviderId,
            dto.DiagnosisCode,
            dto.ProcedureCode,
            dto.ClaimAmount,
            dto.ServiceDate,
            userId
        );

        var result = await _mediator.Send(command, cancellationToken);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : BadRequest(result);
    }

    /// <summary>
    /// Update claim status
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<ClaimDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateClaimStatusDto dto,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var command = new UpdateClaimStatusCommand(id, dto.Status, dto.ApprovedAmount, dto.RejectionReason, userId);
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Delete a claim
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteClaimCommand(id), cancellationToken);
        return result.Success ? NoContent() : NotFound(result);
    }
}
