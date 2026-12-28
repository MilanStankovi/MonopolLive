namespace MonopolLive.Domain.Games;
using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Commands;
using MonopolLive.Domain.Events;
using MonopolLive.Domain.States;
public class Game
{
    private readonly List<Player> _players = [];
    private const int StartBonus = 200;
    private const int Bail = 50;
    private const int MaxJailTurns = 3;
    private readonly List<GameEvent> _events = [];
    public Guid Id { get; } = Guid.NewGuid();
    public GameStatus Status { get; private set; } = GameStatus.Lobby;
    public int MaxPlayers { get; }
    public int StartCash { get; }
    public Board Board { get; }
    public int LastRoll { get; private set; }
    public int DoublesCount { get; private set; }
    public int CurrentPlayerIndex { get; private set; }
    public Player CurrentPlayer => _players[CurrentPlayerIndex];
    public ITurnState TurnState { get; private set; } = new WaitingForStart();
    public long Version { get; private set; }
    public long Sequence { get; private set; }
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
    
        public IReadOnlyList<GameEvent> Execute(GameCommand command)
    {
        GetPlayer(command.PlayerId);

        if (Status == GameStatus.InProgress && CurrentPlayer.UserId != command.PlayerId)
            throw new DomainException("Nisi na potezu.");
        if (!TurnState.Allows(command))
            throw new DomainException("Ova akcija sada nije dozvoljena.");

        _events.Clear();
        command.Execute(this);
        Version++;
        return [.. _events];
    }

    internal void Start()
    {
        if (_players.Count < 2)
            throw new DomainException("Potrebna su bar dva igrača.");

        Status = GameStatus.InProgress;
        TurnState = new AwaitingRoll();
        Raise("GameStarted");
    }

    internal void PlayRoll(int die1, int die2)
    {
        var isDouble = die1 == die2;
        LastRoll = die1 + die2;
        Raise("DiceRolled", new { die1, die2 });

        if (CurrentPlayer.InJail)
        {
            RollInJail(isDouble);
            return;
        }

        DoublesCount = isDouble ? DoublesCount + 1 : 0;
        if (DoublesCount == 3)
        {
            SendToJail();
            return;
        }

        MoveCurrentPlayer();
    }

    private void RollInJail(bool isDouble)
    {
        if (!isDouble)
        {
            CurrentPlayer.StayInJail();
            if (CurrentPlayer.JailTurns < MaxJailTurns)
            {
                TurnState = new TurnFinished();
                return;
            }
            CurrentPlayer.Pay(Bail);
        }

        CurrentPlayer.LeaveJail();
        Raise("LeftJail", new { CurrentPlayer.Cash });
        MoveCurrentPlayer();
    }

    private void MoveCurrentPlayer()
    {
        var player = CurrentPlayer;
        if (player.Move(LastRoll))
            player.Receive(StartBonus);
        Raise("PlayerMoved", new { player.Position, player.Cash });

        var space = Board.Spaces[player.Position];
        space.OnLand(player, this);

        if (player.InJail)
            SendToJail();
        else if (space is OwnableSpace { OwnerId: null })
            TurnState = new AwaitingDecision();
        else
            ContinueTurn();
    }

    private void ContinueTurn() =>
        TurnState = DoublesCount > 0 ? new AwaitingRoll() : new TurnFinished();

    private void SendToJail()
    {
        CurrentPlayer.GoToJail();
        DoublesCount = 0;
        TurnState = new TurnFinished();
        Raise("WentToJail");
    }

    internal void PayBail()
    {
        CurrentPlayer.Pay(Bail);
        CurrentPlayer.LeaveJail();
        TurnState = new AwaitingRoll();
        Raise("LeftJail", new { CurrentPlayer.Cash });
    }

    internal void UseJailCard()
    {
        CurrentPlayer.UseJailCard();
        TurnState = new AwaitingRoll();
        Raise("LeftJail", new { CurrentPlayer.Cash });
    }


internal void BuyCurrentSpace()
    {
        var space = (OwnableSpace)Board.Spaces[CurrentPlayer.Position];
        space.Buy(CurrentPlayer);
        Raise("PropertyBought", new { space.Index, space.Price, CurrentPlayer.Cash });
        ContinueTurn();
    }

internal void EndTurn()
    {
        // Nije kupio polje, ali posle duplog broja ima jos jedno bacanje
        if (TurnState is AwaitingDecision && DoublesCount > 0)
        {
            TurnState = new AwaitingRoll();
            Raise("PurchaseDeclined");
            return;
        }

        for (var i = 1; i <= _players.Count; i++)
        {
            var next = (CurrentPlayerIndex + i) % _players.Count;
            if (_players[next].IsBankrupt || _players[next].IsAway)
                continue;

            CurrentPlayerIndex = next;
            break;
        }

        DoublesCount = 0;
        TurnState = CurrentPlayer.InJail ? new InJailState() : new AwaitingRoll();
        Raise("TurnChanged");
    }

    private void Raise(string type, object? payload = null) =>
        _events.Add(new GameEvent(Id, ++Sequence, type, CurrentPlayer.UserId, payload));
}