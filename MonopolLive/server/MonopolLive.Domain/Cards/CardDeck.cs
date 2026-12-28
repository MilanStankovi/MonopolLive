using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Cards;

public class CardDeck(DeckType deckType, IEnumerable<Card> cards)
{
    private readonly Queue<Card> _cards = new(cards);

    public DeckType DeckType { get; } = deckType;
    public IReadOnlyCollection<Card> Cards => _cards;

    
    public Card Draw()
    {
        var card = _cards.Dequeue();
        _cards.Enqueue(card);
        return card;
    }
}