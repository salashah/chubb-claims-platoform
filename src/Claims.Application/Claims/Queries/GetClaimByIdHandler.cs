using Claims.Application.DTOs;
using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Queries;

public class GetClaimByIdHandler
{
    private readonly IClaimRepository _claimRepository;

    public GetClaimByIdHandler(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task<ClaimDto?> HandleAsync(
        GetClaimByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var claim = await _claimRepository.GetByIdAsync(
            query.ClaimId,
            cancellationToken);

        if (claim == null)
            return null;

        return new ClaimDto(
            claim.Id,
            claim.ClaimNumber,
            claim.ClaimantId,
            claim.PolicyNumber,
            claim.ClaimType.ToString(),
            claim.Description,
            claim.IncidentDate,
            claim.EstimatedAmount,
            claim.CurrencyCode,
            claim.ApprovedAmount,
            claim.Status.ToString(),
            claim.AssignedOfficerId,
            claim.CreatedAtUtc,
            claim.StatusHistory
                .OrderBy(h => h.ChangedAtUtc)
                .Select(h => new ClaimStatusHistoryDto(
                    h.Id,
                    h.PreviousStatus?.ToString(),
                    h.NewStatus.ToString(),
                    h.ChangedByUserId,
                    h.Notes,
                    h.ChangedAtUtc
                ))
                .ToList()
        );
    }
}
