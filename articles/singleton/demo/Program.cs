var first = AppSettings.Instance;
var second = AppSettings.Instance;

Console.WriteLine(ReferenceEquals(first, second));
// True

Console.WriteLine(first.ApplicationName);
// Document Editor

public sealed class AppSettings
{
    private static readonly Lazy<AppSettings> _instance =
        new(() => new AppSettings());

    private AppSettings()
    {
    }

    public static AppSettings Instance => _instance.Value;

    public string ApplicationName { get; } = "Document Editor";
}
