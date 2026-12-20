namespace Claims.Application.Interfaces;

public interface IClaimEventPublisher
{
    Task PublishAsync<T>(
        string eventType,
        Guid claimId,
        T eventData,
        CancellationToken cancellationToken = default);
}
