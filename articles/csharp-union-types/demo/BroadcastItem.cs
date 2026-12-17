namespace Owned;

public closed class BroadcastItem
{
    public abstract int Seconds { get; }
}
public sealed class Song(string title, string artist, int seconds) : BroadcastItem
{
    public string Title { get; } = title;
    public string Artist { get; } = artist;
    public override int Seconds => seconds;
}
public sealed class Ad(string client, TimeSpan duration) : BroadcastItem
{
    public string Client { get; } = client;
    public override int Seconds => (int)duration.TotalSeconds;
}
public static class Display
{
public static string Label(BroadcastItem item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}",
    NewsAdapter n => n.Headline
};
}
