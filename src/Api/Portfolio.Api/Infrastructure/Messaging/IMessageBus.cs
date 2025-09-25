namespace Portfolio.Api.Infrastructure.Messaging;

public interface IMessageBus
{
    Task PublishAsync(string topic, object payload, CancellationToken cancellationToken = default);
}

public class NullMessageBus : IMessageBus
{
    public Task PublishAsync(string topic, object payload, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
