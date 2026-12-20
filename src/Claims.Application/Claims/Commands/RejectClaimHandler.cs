using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Commands;

public class RejectClaimHandler
{
    private readonly IClaimRepository _claimRepository;
    private readonly IClaimEventPublisher _eventPublisher;

    public RejectClaimHandler(
        IClaimRepository claimRepository,
        IClaimEventPublisher eventPublisher)
    {
        _claimRepository = claimRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(
        RejectClaimCommand command,
        CancellationToken cancellationToken = default)
    {
        var claim = await _claimRepository.GetByIdAsync(
            command.ClaimId,
            cancellationToken);

        if (claim == null)
            throw new KeyNotFoundException("Claim not found.");

        claim.Reject(command.OfficerId, command.Reason);

        await _claimRepository.UpdateAsync(
            claim,
            cancellationToken);

        await _eventPublisher.PublishAsync(
            "ClaimRejected",
            claim.Id,
            new
            {
                claim.ClaimNumber,
                command.OfficerId,
                Reason = command.Reason,
                claim.Status
            },
            cancellationToken);
    }
}
