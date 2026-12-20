using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Commands;

public class ApproveClaimHandler
{
    private readonly IClaimRepository _claimRepository;

    public ApproveClaimHandler(
        IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task Handle(ApproveClaimCommand command, CancellationToken cancellationToken = default)
    {
        var claim = await _claimRepository.GetByIdAsync(
            command.ClaimId,
            cancellationToken);

        if (claim == null)
            throw new KeyNotFoundException("Claim not found.");

        claim.Approve(
            command.OfficerId,
            command.ApprovedAmount,
            command.Notes);

        await _claimRepository.UpdateAsync(
            claim,
            cancellationToken);
    }
}