using System.Text.Json;
using Confluent.Kafka;
using MyApp.Infrastructure.Messaging.Inbox;
using MyApp.Infrastructure.Messaging.Kafka;
using MyApp.Infrastructure.Messaging.Outbox;
using MyApp.SharedKernel.Constants;

namespace MyApp.WorkerHost.HostedServices;

public sealed class KafkaConsumerHostedService(
    IServiceScopeFactory scopeFactory,
    KafkaConsumer kafkaConsumer,
    ILogger<KafkaConsumerHostedService> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        kafkaConsumer.Subscribe([
            KafkaTopics.Orders,
            KafkaTopics.Customers,
            KafkaTopics.Products
        ]);

        return Task.Run(async () =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    ConsumeResult<string, string>? result = await kafkaConsumer.ConsumeAsync(stoppingToken);
                    if (result is null) continue;

                    using IServiceScope scope = scopeFactory.CreateScope();
                    InboxWriter inboxWriter = scope.ServiceProvider.GetRequiredService<InboxWriter>();

                    KafkaMessageEnvelope? envelope = JsonSerializer.Deserialize<KafkaMessageEnvelope>(result.Message.Value);
                    if (envelope is null) continue;

                    await inboxWriter.WriteAsync(
                        envelope.MessageId,
                        envelope.EventType,
                        envelope.Payload,
                        envelope.CorrelationId,
                        stoppingToken);

                    kafkaConsumer.Commit(result);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error consuming Kafka message");
                    await Task.Delay(1000, stoppingToken);
                }
            }
        }, stoppingToken);
    }
}

public sealed class OutboxProcessorHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxProcessorHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                OutboxProcessor processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
                await processor.ProcessBatchAsync(20, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox processor error");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}

public sealed class InboxProcessorHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<InboxProcessorHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                InboxProcessor processor = scope.ServiceProvider.GetRequiredService<InboxProcessor>();
                await processor.ProcessBatchAsync(20, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Inbox processor error");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
