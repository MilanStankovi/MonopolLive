namespace MonopolLive.Domain.Boards;

public class Board
{
    public const int Size = 40;
    public const int JailPosition = 10;

    public IReadOnlyList<Space> Spaces { get; }

    public Board(IReadOnlyList<Space> spaces)
    {
        if (spaces.Count != Size)
            throw new DomainException("Tabla mora imati tačno 40 polja.");

        Spaces = spaces;
    }

    public int CountOwned<T>(Guid? ownerId) where T : OwnableSpace =>
        Spaces.OfType<T>().Count(s => s.OwnerId == ownerId);

    public IReadOnlyList<PropertySpace> GetGroup(string colorGroup) =>
        [.. Spaces.OfType<PropertySpace>().Where(s => s.ColorGroup == colorGroup)];

    public bool OwnsWholeGroup(Guid? ownerId, string colorGroup) =>
        GetGroup(colorGroup).All(s => s.OwnerId == ownerId);
}