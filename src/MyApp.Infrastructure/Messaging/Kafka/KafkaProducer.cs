using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;

namespace MyApp.Infrastructure.Messaging.Kafka;

public sealed class KafkaProducer : IMessagePublisher, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaProducer> _logger;

    public KafkaProducer(IOptions<KafkaOptions> options, ILogger<KafkaProducer> logger)
    {
        _logger = logger;
        ProducerConfig config = new ProducerConfig
        {
            BootstrapServers = options.Value.BootstrapServers,
            ClientId = options.Value.ClientId,
            Acks = Acks.All
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync(
        string topic,
        string messageType,
        string payload,
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        KafkaMessageEnvelope envelope = new KafkaMessageEnvelope
        {
            EventType = messageType,
            Payload = payload,
            CorrelationId = correlationId
        };

        Message<string, string> message = new Message<string, string>
        {
            Key = envelope.MessageId,
            Value = JsonSerializer.Serialize(envelope, JsonOptions),
            Headers = new Headers
            {
                { "message-id", System.Text.Encoding.UTF8.GetBytes(envelope.MessageId) },
                { "event-type", System.Text.Encoding.UTF8.GetBytes(messageType) },
                { "correlation-id", System.Text.Encoding.UTF8.GetBytes(correlationId) }
            }
        };

        DeliveryResult<string, string> result = await _producer.ProduceAsync(topic, message, cancellationToken);
        _logger.LogInformation(
            "Published message {MessageId} to {Topic} at {Offset}",
            envelope.MessageId, result.Topic, result.Offset);
    }

    public void Dispose() => _producer.Dispose();
}

public sealed class KafkaConsumer : IDisposable
{
    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<KafkaConsumer> _logger;

    public KafkaConsumer(IOptions<KafkaOptions> options, ILogger<KafkaConsumer> logger)
    {
        _logger = logger;
        ConsumerConfig config = new ConsumerConfig
        {
            BootstrapServers = options.Value.BootstrapServers,
            GroupId = options.Value.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };
        _consumer = new ConsumerBuilder<string, string>(config).Build();
    }

    public void Subscribe(IEnumerable<string> topics) => _consumer.Subscribe(topics);

    public async Task<ConsumeResult<string, string>?> ConsumeAsync(CancellationToken cancellationToken)
    {
        try
        {
            ConsumeResult<string, string> result = _consumer.Consume(cancellationToken);
            return await Task.FromResult(result);
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Kafka consume error");
            return null;
        }
    }

    public void Commit(ConsumeResult<string, string> result) => _consumer.Commit(result);

    public void Dispose() => _consumer.Dispose();
}
