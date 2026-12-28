using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Cards;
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
    private readonly List<Spectator> _spectators = [];
    private readonly List<GameEvent> _events = [];
 
    public Guid Id { get; private set; } = Guid.NewGuid();
    public GameStatus Status { get; private set; } = GameStatus.Lobby;
    public int MaxPlayers { get; }
    public int StartCash { get; }
    public Board Board { get; }
    public IReadOnlyList<CardDeck> Decks { get; }
    public int LastRoll { get; private set; }
    public Debt? PendingDebt { get; private set; }
    public TradeOffer? ActiveTrade { get; private set; }
    public Guid? WinnerId { get; private set; }
    public int DoublesCount { get; private set; }
    public int CurrentPlayerIndex { get; private set; }
    public Player CurrentPlayer => _players[CurrentPlayerIndex];
    public ITurnState TurnState { get; private set; } = new WaitingForStart();
    public long Version { get; private set; }
    public long Sequence { get; private set; }
    public IReadOnlyList<Player> Players => _players;
    public IReadOnlyList<Spectator> Spectators => _spectators;
 
    // Partija se pauzira kad je prisutno manje od dva igrača.
    public bool IsPaused =>
        Status == GameStatus.InProgress && _players.Count(p => !p.IsBankrupt && !p.IsAway) < 2;
 
    public Game(int maxPlayers, int startCash, Board board, IReadOnlyList<CardDeck> decks)
    {
        if (maxPlayers < 2 || maxPlayers > 6)
            throw new DomainException("Partija mora imati od 2 do 6 igrača.");
        if (startCash <= 0)
            throw new DomainException("Početni novac mora biti veći od nule.");
 
        MaxPlayers = maxPlayers;
        StartCash = startCash;
        Board = board;
        Decks = decks;
    }
 
    // Obnavlja partiju iz sačuvanog stanja.
    public static Game Restore(GameData data, Board board, IReadOnlyList<CardDeck> decks)
    {
        var game = new Game(data.MaxPlayers, data.StartCash, board, decks)
        {
            Id = data.Id,
            Status = data.Status,
            CurrentPlayerIndex = data.CurrentPlayerIndex,
            TurnState = data.TurnState,
            LastRoll = data.LastRoll,
            DoublesCount = data.DoublesCount,
            PendingDebt = data.PendingDebt,
            ActiveTrade = data.ActiveTrade,
            WinnerId = data.WinnerId,
            Version = data.Version,
            Sequence = data.Sequence
        };
        game._players.AddRange(data.Players);
        game._spectators.AddRange(data.Spectators);
        return game;
    }
 
    public IReadOnlyList<GameEvent> AddPlayer(Guid userId)
    {
        if (Status != GameStatus.Lobby)
            throw new DomainException("Partija je već počela.");
        if (_players.Count >= MaxPlayers)
            throw new DomainException("Partija je puna.");
        if (_players.Any(p => p.UserId == userId))
            throw new DomainException("Igrač je već u partiji.");
 
        _players.Add(new Player(userId, StartCash));
        _spectators.RemoveAll(s => s.UserId == userId);
        return MembershipChanged("PlayerJoined", userId);
    }
 
    // Izlazak pre početka partije. Ako ode domaćin, to postaje sledeći igrač.
    public IReadOnlyList<GameEvent> RemovePlayer(Guid userId)
    {
        if (Status != GameStatus.Lobby)
            throw new DomainException("Partija je već počela.");
 
        _players.Remove(GetPlayer(userId));
        return MembershipChanged("PlayerLeft", userId);
    }
 
    public IReadOnlyList<GameEvent> AddSpectator(Guid userId)
    {
        if (_players.Any(p => p.UserId == userId) || _spectators.Any(s => s.UserId == userId))
            throw new DomainException("Korisnik je već u partiji.");
 
        _spectators.Add(new Spectator(userId));
        return MembershipChanged("SpectatorJoined", userId);
    }
 
    public IReadOnlyList<GameEvent> RemoveSpectator(Guid userId)
    {
        if (_spectators.RemoveAll(s => s.UserId == userId) == 0)
            throw new DomainException("Korisnik nije posmatrač ove partije.");
 
        return MembershipChanged("SpectatorLeft", userId);
    }
 
    // Ulazak i izlazak nisu potezi, ali i za njih ostali treba da saznaju.
    private IReadOnlyList<GameEvent> MembershipChanged(string type, Guid userId)
    {
        Version++;
        return [new GameEvent(Id, ++Sequence, type, userId, null)];
    }
 
    public Player GetPlayer(Guid userId) =>
        _players.FirstOrDefault(p => p.UserId == userId)
        ?? throw new DomainException("Igrač nije u ovoj partiji.");
 
    public IReadOnlyList<GameEvent> Execute(GameCommand command)
    {
        if (GetPlayer(command.PlayerId).IsBankrupt)
            throw new DomainException("Ispao si iz igre.");
 
        // Npr. predaja i odgovor na trgovinu su dozvoljeni i kad igrač nije na potezu.
        if (command.AllowedOutOfTurn)
        {
            if (Status != GameStatus.InProgress)
                throw new DomainException("Partija nije u toku.");
        }
        else
        {
            if (IsPaused)
                throw new DomainException("Partija je pauzirana dok se igrači ne vrate.");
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
        Raise("LeftJail");
 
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
        Raise("PlayerMoved", new { player.Position });
 
        Board.Spaces[player.Position].OnLand(player, this);
 
        // Dug ili bankrot su već odredili sledeću fazu.
        if (PendingDebt is not null || player.IsBankrupt)
            return;
 
        if (player.InJail)
            SendToJail();
        else if (Board.Spaces[player.Position] is OwnableSpace { OwnerId: null })
            TurnState = new AwaitingDecision();
        else
            ContinueTurn();
    }
 
    internal void DrawCard(Player player, DeckType deckType)
    {
        var card = Decks.First(d => d.DeckType == deckType).Draw();
        Raise("CardDrawn", new { deckType, card.Code, card.Text });
        card.Apply(player, this);
    }
 
    // Karta šalje igrača na određeno polje, pa važe i pravila tog polja.
    internal void MoveTo(Player player, int target)
    {
        if (player.MoveTo(target))
            player.Receive(StartBonus);
        Raise("PlayerMoved", new { player.Position });
 
        Board.Spaces[target].OnLand(player, this);
    }
 
    private void SendToJail()
    {
        CurrentPlayer.GoToJail();
        DoublesCount = 0;
        TurnState = new TurnFinished();
        Raise("WentToJail");
    }
 
    // Posle duplog broja igrač baca ponovo.
    private void ContinueTurn() =>
        TurnState = DoublesCount > 0 ? new AwaitingRoll() : new TurnFinished();
 
    internal void PayBail()
    {
        CurrentPlayer.Pay(Bail);
        CurrentPlayer.LeaveJail();
        TurnState = new AwaitingRoll();
        Raise("LeftJail");
    }
 
    internal void UseJailCard()
    {
        CurrentPlayer.UseJailCard();
        TurnState = new AwaitingRoll();
        Raise("LeftJail");
    }
 
    internal void BuyCurrentSpace()
    {
        var space = (OwnableSpace)Board.Spaces[CurrentPlayer.Position];
        space.Buy(CurrentPlayer);
        Raise("PropertyBought", new { space.Index, space.Price });
        ContinueTurn();
    }
 
    internal void EndTurn()
    {
        // Nije kupio polje, ali posle duplog broja ima još jedno bacanje.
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
 
        ActiveTrade = null;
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
            Raise("Paid", new { amount, creditorId });
            return;
        }
 
        var mortgages = Board.Spaces.OfType<OwnableSpace>()
            .Where(s => s.OwnerId == player.UserId && !s.IsMortgaged)
            .Sum(s => s.MortgageValue);
        var houses = Board.Spaces.OfType<PropertySpace>()
            .Where(s => s.OwnerId == player.UserId)
            .Sum(s => s.Houses * s.HouseSellPrice);
        var available = player.Cash + mortgages + houses;
 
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
        var space = GetOwnable(spaceIndex);
        if (space is PropertySpace street && Board.GetGroup(street.ColorGroup).Any(s => s.Houses > 0))
            throw new DomainException("Prvo prodaj kuće na ulicama ove boje.");
 
        space.Mortgage(CurrentPlayer);
        Raise("PropertyMortgaged", new { spaceIndex });
        TrySettleDebt();
    }
 
    internal void BuildHouse(int spaceIndex)
    {
        var street = GetStreet(spaceIndex);
        street.Build(CurrentPlayer, Board);
        Raise("HouseBuilt", new { spaceIndex, street.Houses });
    }
 
    internal void SellHouse(int spaceIndex)
    {
        var street = GetStreet(spaceIndex);
        street.SellHouse(CurrentPlayer, Board);
        Raise("HouseSold", new { spaceIndex, street.Houses });
        TrySettleDebt();
    }
 
    // Čim igrač skupi dovoljno novca, dug se plaća i potez se nastavlja.
    private void TrySettleDebt()
    {
        if (PendingDebt is not { } debt || CurrentPlayer.Cash < debt.Amount)
            return;
 
        PendingDebt = null;
        Charge(CurrentPlayer, debt.Amount, debt.CreditorId);
        ContinueTurn();
    }
 
    internal void Unmortgage(int spaceIndex)
    {
        GetOwnable(spaceIndex).Unmortgage(CurrentPlayer);
        Raise("PropertyUnmortgaged", new { spaceIndex });
    }
 
    internal void ProposeTrade(TradeOffer offer)
    {
        if (ActiveTrade is not null)
            throw new DomainException("Već postoji ponuda koja čeka odgovor.");
 
        offer.Validate(this);
        ActiveTrade = offer;
        Raise("TradeProposed", new { offer.FromPlayer, offer.ToPlayer });
    }
 
    internal void RespondToTrade(Guid playerId, Guid tradeId, bool accept)
    {
        if (ActiveTrade is not { } offer || offer.Id != tradeId)
            throw new DomainException("Ponuda više ne važi.");
        if (offer.ToPlayer != playerId)
            throw new DomainException("Ponuda nije upućena tebi.");
 
        if (accept)
        {
            if (PendingDebt is not null)
                throw new DomainException("Sačekaj da igrač plati dug.");
 
            // Stanje se možda promenilo od slanja ponude, pa proveravamo ponovo.
            offer.Validate(this);
            offer.Apply(this);
        }
 
        ActiveTrade = null;
        Raise(accept ? "TradeAccepted" : "TradeRejected", new { offer.FromPlayer, offer.ToPlayer });
    }
 
    internal void Leave(Guid playerId)
    {
        var player = GetPlayer(playerId);
        if (player.IsAway)
            throw new DomainException("Igrač je već odsutan.");
 
        player.SetAway(true);
        Raise("PlayerLeft", new { player.UserId });
 
        if (ActiveTrade?.ToPlayer == playerId)
            ActiveTrade = null;
        if (player != CurrentPlayer)
            return;
 
        // Izlaskom ne može da se izbegne dug.
        if (PendingDebt is not null)
            GoBankrupt(player, PendingDebt.CreditorId);
        else
            NextPlayer();
    }
 
    internal void Return(Guid playerId)
    {
        var player = GetPlayer(playerId);
        if (!player.IsAway)
            throw new DomainException("Igrač je već prisutan.");
 
        player.SetAway(false);
        Raise("PlayerReturned", new { player.UserId });
 
        if (CurrentPlayer.IsAway || CurrentPlayer.IsBankrupt)
            NextPlayer();
    }
 
    internal void Surrender(Guid playerId)
    {
        var player = GetPlayer(playerId);
        GoBankrupt(player, player == CurrentPlayer ? PendingDebt?.CreditorId : null);
    }
 
    private void GoBankrupt(Player player, Guid? creditorId)
    {
        foreach (var street in Board.Spaces.OfType<PropertySpace>().Where(s => s.OwnerId == player.UserId))
            player.Receive(street.RemoveAllHouses());
 
        var creditor = FindCreditor(creditorId);
        creditor?.Receive(player.Cash);
        foreach (var space in Board.Spaces.OfType<OwnableSpace>().Where(s => s.OwnerId == player.UserId))
            space.TransferTo(creditor?.UserId);
 
        player.GoBankrupt();
        Raise("PlayerBankrupt", new { player.UserId, CreditorId = creditor?.UserId });
 
        if (player == CurrentPlayer)
            PendingDebt = null;
        if (ActiveTrade?.ToPlayer == player.UserId)
            ActiveTrade = null;
 
        var active = _players.Where(p => !p.IsBankrupt).ToList();
        if (active.Count == 1)
        {
            Status = GameStatus.Finished;
            WinnerId = active[0].UserId;
            PendingDebt = null;
            ActiveTrade = null;
            TurnState = new GameOver();
            Raise("GameFinished", new { WinnerId });
        }
        else if (player == CurrentPlayer)
        {
            NextPlayer();
        }
    }
 
    private Player? FindCreditor(Guid? id) =>
        _players.FirstOrDefault(p => p.UserId == id && !p.IsBankrupt);
 
    internal OwnableSpace GetOwnable(int spaceIndex) =>
        Board.Spaces.ElementAtOrDefault(spaceIndex) as OwnableSpace
        ?? throw new DomainException("Ovo polje ne može da se kupi.");
 
    private PropertySpace GetStreet(int spaceIndex) =>
        Board.Spaces.ElementAtOrDefault(spaceIndex) as PropertySpace
        ?? throw new DomainException("Na ovom polju ne može da se gradi.");
 
    private void Raise(string type, object? payload = null) =>
        _events.Add(new GameEvent(Id, ++Sequence, type, CurrentPlayer.UserId, payload));
}
 