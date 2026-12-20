using Claims.Application.Interfaces;

namespace Claims.Application.Claims.Commands;

public class ApproveClaimHandler
{
    private readonly IClaimRepository _claimRepository;
    private readonly IClaimEventPublisher _eventPublisher;

    public ApproveClaimHandler(
        IClaimRepository claimRepository,
        IClaimEventPublisher eventPublisher)
    {
        _claimRepository = claimRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(
        ApproveClaimCommand command,
        CancellationToken cancellationToken = default)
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

        await _eventPublisher.PublishAsync(
            "ClaimApproved",
            claim.Id,
            new
            {
                claim.ClaimNumber,
                command.OfficerId,
                command.ApprovedAmount,
                command.Notes,
                claim.CurrencyCode,
                claim.Status
            },
            cancellationToken);
    }
}
