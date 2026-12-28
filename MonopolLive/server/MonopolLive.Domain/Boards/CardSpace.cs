using MonopolLive.Domain.Cards;
using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class CardSpace(int index, string name, DeckType deckType) : Space(index, name)
{
    public DeckType DeckType { get; } = deckType;

    public override void OnLand(Player player, Game game)
    {
                game.DrawCard(player, DeckType);
    }
}