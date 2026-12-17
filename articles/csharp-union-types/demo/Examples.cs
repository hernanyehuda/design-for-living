public record Scheduled(Guid Id);
public record MissingBroadcastRights(string Title);
public record InsufficientTime(int RequiredSeconds, int AvailableSeconds);
public union ScheduleResult(Scheduled, MissingBroadcastRights, InsufficientTime);
public record StationJingle(int Seconds);
public union ProgramItem(Song, Ad, StationJingle);
public sealed class NewsBulletin
{
    public string Headline { get; init; }
    public int LengthMilliseconds { get; init; }
}
public sealed class NewsAdapter(NewsBulletin news) : Owned.BroadcastItem
{
    public string Headline => news.Headline;
    public override int Seconds => news.LengthMilliseconds / 1000;
}
public static class Examples
{
    static decimal CalculateCost(ProgramItem item) => item switch
    {
        Song s => s.Seconds * 0.02m,
        Ad a => -150m,
        StationJingle j => 0m
    };
    static ScheduleResult Schedule(Song song, bool hasRights, int availableSeconds)
    {
        if (!hasRights) return new MissingBroadcastRights(song.Title);
        if (song.Seconds > availableSeconds)
            return new InsufficientTime(song.Seconds, availableSeconds);
        return new Scheduled(Guid.NewGuid());
    }
    public static string Run()
    {
        var song = new Song("Alive", "Pearl Jam", 340);
        var result = Schedule(song, true, 120);
        Console.WriteLine(CalculateCost(song));
        Console.WriteLine(new NewsAdapter(new NewsBulletin { LengthMilliseconds = 30000 }).Seconds);
        Classic.IItem track = new Classic.Song(song.Title, song.Artist, song.Seconds);
        Console.WriteLine(track.Accept(new Classic.LabelVisitor()));
        return result switch
        {
            Scheduled s => $"Scheduled successfully. Id: {s.Id}",
            MissingBroadcastRights r => $"No broadcast rights for {r.Title}",
            InsufficientTime t => $"Missing {t.RequiredSeconds - t.AvailableSeconds} seconds"
        };
    }
}
