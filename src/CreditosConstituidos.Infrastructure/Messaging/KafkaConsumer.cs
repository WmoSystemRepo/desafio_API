using Confluent.Kafka;
using CreditosConstituidos.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CreditosConstituidos.Infrastructure.Messaging;

public class KafkaConsumer : IKafkaConsumer, IDisposable
{
    private readonly IConsumer<Null, string> _consumer;
    private readonly ILogger<KafkaConsumer> _logger;

    public KafkaConsumer(string bootstrapServers, string groupId, ILogger<KafkaConsumer> logger)
    {
        _logger = logger;
        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };
        _consumer = new ConsumerBuilder<Null, string>(config).Build();
    }

    public Task<IEnumerable<string>> ConsumeAsync(string topic, int maxMessages = 10, CancellationToken cancellationToken = default)
    {
        var messages = new List<string>();

        try
        {
            _consumer.Subscribe(topic);

            var timeout = TimeSpan.FromMilliseconds(100);
            var consumedCount = 0;

            while (consumedCount < maxMessages && !cancellationToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(timeout);
                
                if (result == null)
                    break;

                messages.Add(result.Message.Value);
                _consumer.Commit(result);
                consumedCount++;

                _logger.LogDebug("Mensagem consumida do tópico {Topic} com offset {Offset}", topic, result.Offset);
            }
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Erro ao consumir mensagens do tópico {Topic}", topic);
        }

        return Task.FromResult<IEnumerable<string>>(messages);
    }

    public void Dispose()
    {
        _consumer?.Unsubscribe();
        _consumer?.Dispose();
    }
}
