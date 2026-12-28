using MonopolLive.Domain.Events;

namespace MonopolLive.Application.Interfaces;

public interface IEventBus
{
    Task PublishAsync(IReadOnlyList<GameEvent> events);
}