using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class NeutralSpace(int index, string name) : Space(index, name)
{
    public override void OnLand(Player player, Game game)
    {
    }
}