using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Cards;

namespace MonopolLive.Domain.Factories;

public class ClassicBoardFactory : IBoardFactory
{
    public string BoardType => "Classic";
    public Board CreateBoard() => new(BoardType,
    [
        new NeutralSpace(0, "Start"),
        new PropertySpace(1, "Mediterranean Avenue", 60, "Brown", 50, [2, 10, 30, 90, 160, 250]),
        new CardSpace(2, "Izazov", DeckType.CommunityChest),
        new PropertySpace(3, "Baltic Avenue", 60, "Brown", 50, [4, 20, 60, 180, 320, 450]),
        new TaxSpace(4, "Porez na prihod", 200),
        new RailroadSpace(5, "Reading Railroad", 200),
        new PropertySpace(6, "Oriental Avenue", 100, "LightBlue", 50, [6, 30, 90, 270, 400, 550]),
        new CardSpace(7, "Šansa", DeckType.Chance),
        new PropertySpace(8, "Vermont Avenue", 100, "LightBlue", 50, [6, 30, 90, 270, 400, 550]),
        new PropertySpace(9, "Connecticut Avenue", 120, "LightBlue", 50, [8, 40, 100, 300, 450, 600]),

        new NeutralSpace(10, "Zatvor (u prolazu)"),
        new PropertySpace(11, "St. Charles Place", 140, "Pink", 100, [10, 50, 150, 450, 625, 750]),
        new UtilitySpace(12, "Elektrana", 150),
        new PropertySpace(13, "States Avenue", 140, "Pink", 100, [10, 50, 150, 450, 625, 750]),
        new PropertySpace(14, "Virginia Avenue", 160, "Pink", 100, [12, 60, 180, 500, 700, 900]),
        new RailroadSpace(15, "Pennsylvania Railroad", 200),
        new PropertySpace(16, "St. James Place", 180, "Orange", 100, [14, 70, 200, 550, 750, 950]),
        new CardSpace(17, "Izazov", DeckType.CommunityChest),
        new PropertySpace(18, "Tennessee Avenue", 180, "Orange", 100, [14, 70, 200, 550, 750, 950]),
        new PropertySpace(19, "New York Avenue", 200, "Orange", 100, [16, 80, 220, 600, 800, 1000]),

        new NeutralSpace(20, "Besplatan parking"),
        new PropertySpace(21, "Kentucky Avenue", 220, "Red", 150, [18, 90, 250, 700, 875, 1050]),
        new CardSpace(22, "Šansa", DeckType.Chance),
        new PropertySpace(23, "Indiana Avenue", 220, "Red", 150, [18, 90, 250, 700, 875, 1050]),
        new PropertySpace(24, "Illinois Avenue", 240, "Red", 150, [20, 100, 300, 750, 925, 1100]),
        new RailroadSpace(25, "B. & O. Railroad", 200),
        new PropertySpace(26, "Atlantic Avenue", 260, "Yellow", 150, [22, 110, 330, 800, 975, 1150]),
        new PropertySpace(27, "Ventnor Avenue", 260, "Yellow", 150, [22, 110, 330, 800, 975, 1150]),
        new UtilitySpace(28, "Vodovod", 150),
        new PropertySpace(29, "Marvin Gardens", 280, "Yellow", 150, [24, 120, 360, 850, 1025, 1200]),

        new GoToJailSpace(30, "Idi u zatvor"),
        new PropertySpace(31, "Pacific Avenue", 300, "Green", 200, [26, 130, 390, 900, 1100, 1275]),
        new PropertySpace(32, "North Carolina Avenue", 300, "Green", 200, [26, 130, 390, 900, 1100, 1275]),
        new CardSpace(33, "Izazov", DeckType.CommunityChest),
        new PropertySpace(34, "Pennsylvania Avenue", 320, "Green", 200, [28, 150, 450, 1000, 1200, 1400]),
        new RailroadSpace(35, "Short Line", 200),
        new CardSpace(36, "Šansa", DeckType.Chance),
        new PropertySpace(37, "Park Place", 350, "DarkBlue", 200, [35, 175, 500, 1100, 1300, 1500]),
        new TaxSpace(38, "Porez na luksuz", 100),
        new PropertySpace(39, "Boardwalk", 400, "DarkBlue", 200, [50, 200, 600, 1400, 1700, 2000])
    ]);

    public IReadOnlyList<CardDeck> CreateDecks() =>
    [
        CreateDeck(DeckType.Chance,
            new MoveToCard("CH1", "Idi na Start i primi 200.", 0),
            new MoveToCard("CH2", "Idi na Illinois Avenue.", 24),
            new MoveToCard("CH3", "Idi na St. Charles Place.", 11),
            new MoveToCard("CH4", "Idi na Reading Railroad.", 5),
            new GoToJailCard("CH5", "Idi pravo u zatvor."),
            new JailFreeCard("CH6", "Izađi iz zatvora besplatno."),
            new MoneyCard("CH7", "Banka ti isplaćuje dividendu od 50.", 50),
            new MoneyCard("CH8", "Kazna za brzu vožnju: plati 15.", -15)),

        CreateDeck(DeckType.CommunityChest,
            new MoveToCard("CC1", "Idi na Start i primi 200.", 0),
            new MoneyCard("CC2", "Greška banke u tvoju korist: primi 200.", 200),
            new MoneyCard("CC3", "Troškovi lekara: plati 50.", -50),
            new MoneyCard("CC4", "Povraćaj poreza: primi 20.", 20),
            new MoneyCard("CC5", "Nasledio si 100.", 100),
            new MoneyCard("CC6", "Školarina: plati 50.", -50),
            new GoToJailCard("CC7", "Idi pravo u zatvor."),
            new JailFreeCard("CC8", "Izađi iz zatvora besplatno."))
    ];

    private static CardDeck CreateDeck(DeckType deckType, params Card[] cards)
    {
        Random.Shared.Shuffle(cards);
        return new CardDeck(deckType, cards);
    }
}