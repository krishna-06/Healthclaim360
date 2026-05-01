using HealthClaim360.Domain.Enums;

namespace HealthClaim360.Application.Common;

public record ClaimDto(
    Guid Id,
    string ClaimNumber,
    string MemberId,
    string ProviderId,
    string DiagnosisCode,
    string ProcedureCode,
    decimal ClaimAmount,
    decimal ApprovedAmount,
    ClaimStatus Status,
    DateTime ServiceDate,
    DateTime SubmittedDate,
    DateTime? ProcessedDate,
    string? RejectionReason
);

public record CreateClaimDto(
    string MemberId,
    string ProviderId,
    string DiagnosisCode,
    string ProcedureCode,
    decimal ClaimAmount,
    DateTime ServiceDate
);

public record UpdateClaimStatusDto(
    ClaimStatus Status,
    decimal? ApprovedAmount,
    string? RejectionReason
);

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    IEnumerable<string>? Errors = null
);

public record PagedResponse<T>(
    IEnumerable<T> Data,
    int TotalCount,
    int Page,
    int PageSize
);
