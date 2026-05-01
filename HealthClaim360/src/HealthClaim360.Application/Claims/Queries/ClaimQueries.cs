using HealthClaim360.Application.Common;
using MediatR;

namespace HealthClaim360.Application.Claims.Queries;

public record GetClaimByIdQuery(Guid ClaimId) : IRequest<ApiResponse<ClaimDto>>;
public record GetAllClaimsQuery() : IRequest<ApiResponse<IEnumerable<ClaimDto>>>;
public record GetClaimsByMemberIdQuery(string MemberId) : IRequest<ApiResponse<IEnumerable<ClaimDto>>>;
public record GetClaimByNumberQuery(string ClaimNumber) : IRequest<ApiResponse<ClaimDto>>;
