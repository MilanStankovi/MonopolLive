using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Cards;

namespace MonopolLive.Domain.Factories;

public interface IBoardFactory
{
    Board CreateBoard();
    IReadOnlyList<CardDeck> CreateDecks();
}