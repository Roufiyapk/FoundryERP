namespace IdentityService.Application.Interfaces.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(
        T message,
        string routingKey,
        CancellationToken cancellationToken = default)
        where T : class;
}