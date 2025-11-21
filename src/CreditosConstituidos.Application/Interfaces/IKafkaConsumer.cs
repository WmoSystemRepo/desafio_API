namespace CreditosConstituidos.Application.Interfaces;

public interface IKafkaConsumer
{
    Task<IEnumerable<string>> ConsumeAsync(string topic, int maxMessages = 10, CancellationToken cancellationToken = default);
}


