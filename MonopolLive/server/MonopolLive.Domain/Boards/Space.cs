using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public abstract class Space(int index, string name)
{
    public int Index { get; } = index;
    public string Name { get; } = name;

    public abstract void OnLand(Player player, Game game);
}