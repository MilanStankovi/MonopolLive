namespace MonopolLive.Domain.Games;
using MonopolLive.Domain.Boards;
public class Game
{
    private readonly List<Player> _players = [];

    public Guid Id { get; } = Guid.NewGuid();
    public GameStatus Status { get; private set; } = GameStatus.Lobby;
    public int MaxPlayers { get; }
    public int StartCash { get; }
    public Board Board { get; }
    public int LastRoll { get; private set; }
    public IReadOnlyList<Player> Players => _players;

        public Game(int maxPlayers, int startCash, Board board)
    {
        if (maxPlayers < 2 || maxPlayers > 6)
            throw new DomainException("Partija mora imati od 2 do 6 igrača.");
        if (startCash <= 0)
            throw new DomainException("Početni novac mora biti veći od nule.");

        MaxPlayers = maxPlayers;
        StartCash = startCash;
        Board = board;
    }

    public void AddPlayer(Guid userId)
    {
        if (Status != GameStatus.Lobby)
            throw new DomainException("Partija je već počela.");
        if (_players.Count >= MaxPlayers)
            throw new DomainException("Partija je puna.");
        if (_players.Any(p => p.UserId == userId))
            throw new DomainException("Igrač je već u partiji.");

        _players.Add(new Player(userId, StartCash));
    }

    public Player GetPlayer(Guid userId) =>
        _players.FirstOrDefault(p => p.UserId == userId)
        ?? throw new DomainException("Igrač nije u ovoj partiji.");
}