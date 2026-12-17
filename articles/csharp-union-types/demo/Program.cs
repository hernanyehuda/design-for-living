using System.Runtime.CompilerServices;

var playlist = new List<Item>
{
    new Song("Alive", "Pearl Jam", 340),
    new Ad("Coffee", TimeSpan.FromSeconds(30)),
    new Song("Yesterday", "The Beatles", 125)
};

foreach (var item in playlist)
    Console.WriteLine(Label(item));

Console.WriteLine(playlist.Sum(Seconds));

if (playlist.Sum(Seconds) != 495)
    throw new InvalidOperationException("Incorrect broadcast duration");

var slots = new Item[10];
Console.WriteLine(slots[0].Value is null);
try
{
    Console.WriteLine(Label(slots[0]));
    throw new InvalidOperationException("Missing case should have failed");
}
catch (SwitchExpressionException)
{
    Console.WriteLine(nameof(SwitchExpressionException));
}
Console.WriteLine(SafeLabel(slots[0]));
Console.WriteLine(Examples.Run());

static string Label(Item item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}"
};

static int Seconds(Item item) => item switch
{
    Song s => s.Seconds,
    Ad a => (int)a.Duration.TotalSeconds
};

static string SafeLabel(Item item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}",
    null => "Empty slot",
#if EXTRA
    Jingle => "Station ID"
#endif
};

public record Song(string Title, string Artist, int Seconds);
public record Ad(string Client, TimeSpan Duration);

#if EXTRA
public record Jingle(int Seconds);
public union Item(Song, Ad, Jingle);
#else
public union Item(Song, Ad);
#endif

