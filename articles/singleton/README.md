# תבנית Singleton

[למאמר המקורי בבלוג](https://hernan-yehuda.net/singleton/) · 2026-11-25

בדקו אם שתי קריאות ל-Instance אכן מחזירות את אותו מופע של AppSettings.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · איך מונעים יצירה של מופעים נוספים?

```csharp
var first = new AppSettings();
var second = new AppSettings();

Console.WriteLine(ReferenceEquals(first, second));
// False
```

### 02 · איך מונעים יצירה של מופעים נוספים?

```csharp
public sealed class AppSettings
{
    private AppSettings()
    {
    }
}
```

### 03 · איך מונעים יצירה של מופעים נוספים?

```csharp
var settings = new AppSettings();
```

### 04 · איך מונעים יצירה של מופעים נוספים?

```csharp
public sealed class AppSettings
{
    private static AppSettings? _instance;

    private AppSettings()
    {
    }

    public static AppSettings Instance
    {
        get
        {
            if (_instance is null)
            {
                _instance = new AppSettings();
            }

            return _instance;
        }
    }

    public string ApplicationName { get; } = "Document Editor";
}
```

### 05 · איך מונעים יצירה של מופעים נוספים?

```csharp
var first = AppSettings.Instance;
var second = AppSettings.Instance;

Console.WriteLine(ReferenceEquals(first, second));
// True

Console.WriteLine(first.ApplicationName);
// Document Editor
```

### 06 · שני Threads, מופע אחד?

```csharp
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
```

### 07 · אתחול בטוח אינו אובייקט בטוח

```csharp
public int DocumentsOpened { get; private set; }

public void RegisterDocumentOpened()
{
    DocumentsOpened++;
}
```

### 08 · אתחול בטוח אינו אובייקט בטוח

```csharp
private int _documentsOpened;

public int DocumentsOpened =>
    Volatile.Read(ref _documentsOpened);

public void RegisterDocumentOpened()
{
    Interlocked.Increment(ref _documentsOpened);
}
```

### 09 · האם חייבים להשתמש ב-Lazy?

```csharp
public sealed class AppSettings
{
    private static readonly AppSettings _instance = new();

    private AppSettings()
    {
    }

    public static AppSettings Instance => _instance;

    public string ApplicationName { get; } = "Document Editor";
}
```

### 10 · אז למה קוראים לזה Anti-Pattern?

```csharp
public sealed class DocumentExporter
{
    public string Export(string content)
    {
        string applicationName =
            AppSettings.Instance.ApplicationName;

        return $"{applicationName}: {content}";
    }
}
```

### 11 · ומה קורה ב-Dependency Injection?

```csharp
public interface IAppSettings
{
    string ApplicationName { get; }
}

public sealed class AppSettings : IAppSettings
{
    public string ApplicationName { get; } = "Document Editor";
}
```

### 12 · ומה קורה ב-Dependency Injection?

```csharp
builder.Services.AddSingleton<IAppSettings, AppSettings>();
```

### 13 · ומה קורה ב-Dependency Injection?

```csharp
public sealed class DocumentExporter
{
    private readonly IAppSettings _settings;

    public DocumentExporter(IAppSettings settings)
    {
        _settings = settings;
    }

    public string Export(string content)
    {
        return $"{_settings.ApplicationName}: {content}";
    }
}
```
