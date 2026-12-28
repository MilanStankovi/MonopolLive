using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Commands;
using MonopolLive.Domain.Events;
using MonopolLive.Domain.States;
 
namespace MonopolLive.Domain.Games;
 
public class Game
{
    private const int StartBonus = 200;
    private const int Bail = 50;
    private const int MaxJailTurns = 3;
 
    private readonly List<Player> _players = [];
    private readonly List<GameEvent> _events = [];
 
    public Guid Id { get; } = Guid.NewGuid();
    public GameStatus Status { get; private set; } = GameStatus.Lobby;
    public int MaxPlayers { get; }
    public int StartCash { get; }
    public Board Board { get; }
    public int LastRoll { get; private set; }
    public Debt? PendingDebt { get; private set; }
    public Guid? WinnerId { get; private set; }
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
        if (GetPlayer(command.PlayerId).IsBankrupt)
            throw new DomainException("Ispao si iz igre.");
 
        // Predaja je dozvoljena i kad igrac nije na potezu.
        if (command is SurrenderCommand)
        {
            if (Status != GameStatus.InProgress)
                throw new DomainException("Partija nije u toku.");
        }
        else
        {
            if (Status == GameStatus.InProgress && CurrentPlayer.UserId != command.PlayerId)
                throw new DomainException("Nisi na potezu.");
            if (!TurnState.Allows(command))
                throw new DomainException("Ova akcija sada nije dozvoljena.");
        }
 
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
        var player = CurrentPlayer;
 
        if (!isDouble)
        {
            player.StayInJail();
            if (player.JailTurns < MaxJailTurns)
            {
                TurnState = new TurnFinished();
                return;
            }
        }
 
        player.LeaveJail();
        Raise("LeftJail", new { player.Cash });
 
        if (!isDouble)
            Charge(player, Bail, null);
        if (PendingDebt is not null || player.IsBankrupt)
            return;
 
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
 
        // Dug ili bankrot su vec odredili sledecu fazu.
        if (PendingDebt is not null || player.IsBankrupt)
            return;
 
        if (player.InJail)
            SendToJail();
        else if (space is OwnableSpace { OwnerId: null })
            TurnState = new AwaitingDecision();
        else
            ContinueTurn();
    }
 
    private void SendToJail()
    {
        CurrentPlayer.GoToJail();
        DoublesCount = 0;
        TurnState = new TurnFinished();
        Raise("WentToJail");
    }
 
    // Posle duplog broja igrac baca ponovo.
    private void ContinueTurn() =>
        TurnState = DoublesCount > 0 ? new AwaitingRoll() : new TurnFinished();
 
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
        // Nije kupio polje, ali posle duplog broja ima jos jedno bacanje.
        if (TurnState is AwaitingDecision && DoublesCount > 0)
        {
            TurnState = new AwaitingRoll();
            Raise("PurchaseDeclined");
            return;
        }
 
        NextPlayer();
    }
 
    private void NextPlayer()
    {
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
 
    internal void Charge(Player player, int amount, Guid? creditorId)
    {
        if (player.Cash >= amount)
        {
            player.Pay(amount);
            FindCreditor(creditorId)?.Receive(amount);
            Raise("Paid", new { amount, creditorId, player.Cash });
            return;
        }
 
        var available = player.Cash + Board.Spaces.OfType<OwnableSpace>()
            .Where(s => s.OwnerId == player.UserId && !s.IsMortgaged)
            .Sum(s => s.MortgageValue);
 
        if (available < amount)
        {
            GoBankrupt(player, creditorId);
            return;
        }
 
        PendingDebt = new Debt(amount, creditorId);
        TurnState = new PayingDebt();
        Raise("DebtCreated", new { amount, creditorId });
    }
 
    internal void Mortgage(int spaceIndex)
    {
        GetOwnable(spaceIndex).Mortgage(CurrentPlayer);
        Raise("PropertyMortgaged", new { spaceIndex, CurrentPlayer.Cash });
 
        if (PendingDebt is not { } debt || CurrentPlayer.Cash < debt.Amount)
            return;
 
        PendingDebt = null;
        Charge(CurrentPlayer, debt.Amount, debt.CreditorId);
        ContinueTurn();
    }
 
    internal void Unmortgage(int spaceIndex)
    {
        GetOwnable(spaceIndex).Unmortgage(CurrentPlayer);
        Raise("PropertyUnmortgaged", new { spaceIndex, CurrentPlayer.Cash });
    }
 
    internal void Surrender(Guid playerId)
    {
        var player = GetPlayer(playerId);
        GoBankrupt(player, player == CurrentPlayer ? PendingDebt?.CreditorId : null);
    }
 
    private void GoBankrupt(Player player, Guid? creditorId)
    {
        var creditor = FindCreditor(creditorId);
        creditor?.Receive(player.Cash);
        foreach (var space in Board.Spaces.OfType<OwnableSpace>().Where(s => s.OwnerId == player.UserId))
            space.TransferTo(creditor?.UserId);
 
        player.GoBankrupt();
        Raise("PlayerBankrupt", new { player.UserId, CreditorId = creditor?.UserId });
 
        if (player == CurrentPlayer)
            PendingDebt = null;
 
        var active = _players.Where(p => !p.IsBankrupt).ToList();
        if (active.Count == 1)
        {
            Status = GameStatus.Finished;
            WinnerId = active[0].UserId;
            TurnState = new GameOver();
            Raise("GameFinished", new { WinnerId });
        }
        else if (player == CurrentPlayer)
        {
            NextPlayer();
        }
    }
 
    // Banka (null) i igrac koji je ispao ne primaju novac.
    private Player? FindCreditor(Guid? id) =>
        _players.FirstOrDefault(p => p.UserId == id && !p.IsBankrupt);
 
    private OwnableSpace GetOwnable(int spaceIndex) =>
        Board.Spaces.ElementAtOrDefault(spaceIndex) as OwnableSpace
        ?? throw new DomainException("Ovo polje ne može da se kupi.");
 
    private void Raise(string type, object? payload = null) =>
        _events.Add(new GameEvent(Id, ++Sequence, type, CurrentPlayer.UserId, payload));
}
 