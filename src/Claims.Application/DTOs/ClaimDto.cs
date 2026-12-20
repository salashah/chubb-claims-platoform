namespace Claims.Application.DTOs;
public record ClaimStatusHistoryDto(
    Guid Id,
    string? PreviousStatus,
    string NewStatus,
    Guid? ChangedByUserId,
    string? Notes,
    DateTime ChangedAtUtc
);

public record ClaimDto(
    Guid Id,
    string ClaimNumber,
    Guid ClaimantId,
    string PolicyNumber,
    string ClaimType,
    string Description,
    DateTime IncidentDate,
    decimal EstimatedAmount,
    string CurrencyCode,
    decimal? ApprovedAmount,
    string Status,
    Guid? AssignedOfficerId,
    DateTime CreatedAtUtc,
    IReadOnlyList<ClaimStatusHistoryDto> StatusHistory
);
