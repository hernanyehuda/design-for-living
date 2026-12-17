// Compare these two forms with Label and Seconds in Program.cs.
public static class Coverage
{
    public static void Print(Item item)
    {
        switch (item)
        {
            case Song s:
                Console.WriteLine(s.Title);
                break;
            case Ad a:
                Console.WriteLine(a.Client);
                break;
        }
    }

    public static string Fallback(Item item) => item switch
    {
        Song s => $"{s.Artist} - {s.Title}",
        Ad a => $"Advertisement: {a.Client}",
        _ => "Unknown"
    };
}
