using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Cards;

namespace MonopolLive.Domain.Factories;

public interface IBoardFactory
{
    string BoardType { get; }
    Board CreateBoard();
    IReadOnlyList<CardDeck> CreateDecks();
}