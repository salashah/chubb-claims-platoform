
using Claims.Application.Interfaces;
using Confluent.Kafka;
using System.Text.Json;

namespace Claims.Infrastructure.Messaging;

public class ClaimEventPublisher : IClaimEventPublisher
{
    private readonly IProducer<string, string> _producer;
    private const string Topic = "claims.events";
    public ClaimEventPublisher(string bootstrapServers)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync<T>(
        string eventType,
        Guid claimId,
        T eventData,
        CancellationToken cancellationToken = default)
    {
        var message = new
        {
            EventType = eventType,
            ClaimId = claimId,
            OccurredAtUtc = DateTime.UtcNow,
            Data = eventData
        };

        var kafkaMessage = new Message<string, string>
        {
            Key = claimId.ToString(),
            Value = JsonSerializer.Serialize(message)
        };

        await _producer.ProduceAsync(
            Topic,
            kafkaMessage,
            cancellationToken);
    }
}
