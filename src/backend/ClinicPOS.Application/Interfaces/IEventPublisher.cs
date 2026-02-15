namespace ClinicPOS.Application.Interfaces;

/// <summary>
/// Event publisher abstraction for message broker (RabbitMQ).
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<T>(string eventName, T payload, CancellationToken ct = default);
}
