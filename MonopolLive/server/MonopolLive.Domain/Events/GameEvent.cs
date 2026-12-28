namespace MonopolLive.Domain.Events;

public record GameEvent(Guid GameId, long Sequence, string Type, Guid PlayerId, object? Payload);