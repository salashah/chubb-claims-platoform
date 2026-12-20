using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Commands;
public class AssignClaimHandler
{
    private readonly IClaimRepository _claimRepository;
    public AssignClaimHandler(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task HandleAsync(AssignClaimCommand command, CancellationToken cancellationToken = default)
    {
        if (command.OfficerId == Guid.Empty)
            throw new ArgumentException("Invalid officer ID.");

        var claim = await _claimRepository.GetByIdAsync(command.ClaimId, cancellationToken);

        if (claim is null)
            throw new KeyNotFoundException("Claim not found.");

        // Domain layer enforces the assignment rules.
        claim.AssignTo(command.OfficerId);

        await _claimRepository.UpdateAsync(claim, cancellationToken);
    }
}
