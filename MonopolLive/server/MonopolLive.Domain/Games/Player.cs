namespace MonopolLive.Domain.Games;
using MonopolLive.Domain.Boards;
public class Player
{
    public Guid UserId { get; }
    public int Cash { get; private set; }
    public int Position { get; private set; }
    public bool InJail { get; private set; }
    public int JailTurns { get; private set; }
    public int JailCards { get; private set; }
    public bool IsBankrupt { get; private set; }
    public bool IsAway { get; private set; }

    public Player(Guid userId, int startCash)
    {
        if (startCash <= 0)
            throw new DomainException("Početni novac mora biti veći od nule.");

        UserId = userId;
        Cash = startCash;
    }

    private Player(Guid userId) => UserId = userId;

    
    public static Player Restore(Guid userId, int cash, int position, bool inJail,
        int jailTurns, int jailCards, bool isBankrupt, bool isAway) =>
        new(userId)
        {
            Cash = cash,
            Position = position,
            InJail = inJail,
            JailTurns = jailTurns,
            JailCards = jailCards,
            IsBankrupt = isBankrupt,
            IsAway = isAway
        };

    public void Receive(int amount)
    {
        EnsureNotNegative(amount);
        Cash += amount;
    }

    public void Pay(int amount)
    {
        EnsureNotNegative(amount);
        if (amount > Cash)
            throw new DomainException("Igrač nema dovoljno novca.");
        Cash -= amount;
    }

    // Vraća true ako je igrač prešao preko Starta.
    public bool Move(int steps)
    {
        EnsureNotNegative(steps);
        var target = Position + steps;
        Position = target % Board.Size;
        return target >= Board.Size;
    }

    public bool MoveTo(int target)
    {
        var passedStart = target < Position;
        Position = target;
        return passedStart;
    }

    public void AddJailCard() => JailCards++;

    public void SetAway(bool isAway) => IsAway = isAway;


    public void GoToJail()
    {
        Position = Board.JailPosition;
        InJail = true;
        JailTurns = 0;
    }

        public void GoBankrupt()
    {
        Cash = 0;
        JailCards = 0;
        InJail = false;
        IsBankrupt = true;
    }

    public void StayInJail() => JailTurns++;

    public void LeaveJail()
    {
        InJail = false;
        JailTurns = 0;
    }

    public void UseJailCard()
    {
        if (JailCards == 0)
            throw new DomainException("Nemaš kartu za izlazak iz zatvora.");

        JailCards--;
        LeaveJail();
    }

    private static void EnsureNotNegative(int value)
    {
        if (value < 0)
            throw new DomainException("Vrednost ne sme biti negativna.");
    }

}