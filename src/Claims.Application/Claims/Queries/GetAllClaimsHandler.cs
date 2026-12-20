
using Claims.Application.DTOs;
using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Queries;

public class GetAllClaimsHandler
{
    private readonly IClaimRepository _claimRepository;
    public GetAllClaimsHandler(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }
    public async Task<IReadOnlyList<ClaimDto>> HandleAsync(GetAllClaimsQuery query, CancellationToken cancellationToken = default)
    {
        var claims = await _claimRepository.GetAllAsync(
            cancellationToken);

        return claims.Select(claim => new ClaimDto(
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
        )).ToList();
    }
}
