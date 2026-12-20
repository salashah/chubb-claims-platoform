using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Commands;

public class RejectClaimHandler
{
    private readonly IClaimRepository _claimRepository;
    public RejectClaimHandler(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task Handle(RejectClaimCommand command, CancellationToken cancellationToken = default)
    {
        var claim = await _claimRepository.GetByIdAsync(
            command.ClaimId,
            cancellationToken);

        if (claim == null)
            throw new KeyNotFoundException("Claim not found.");

        claim.Reject(command.OfficerId, command.Reason);

        await _claimRepository.UpdateAsync(claim, cancellationToken);
    }
}