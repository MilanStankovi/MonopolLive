namespace MonopolLive.Domain.Games;

public record Debt(int Amount, Guid? CreditorId);