using MonopolLive.Domain.Boards;

namespace MonopolLive.Domain.Factories;

public interface IBoardFactory
{
    Board CreateBoard();
}