# תבנית Proxy

[למאמר המקורי בבלוג](https://hernan-yehuda.net/proxy/) · 2026-12-09

השוו טעינה עצלה ידנית ל-Lazy כשקובץ עדיין חסר וכשכמה קריאות מתחרות זו בזו. ההדגמה משתמשת בקבצים זמניים.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · המסמך

```csharp
public interface IDocument
{
    string Title { get; }

    string Read();
}
```

### 02 · המסמך

```csharp
public sealed class TextDocument : IDocument
{
    private readonly string _content;

    public string Title { get; }

    public TextDocument(string title, string path)
    {
        Title = title;

        Console.WriteLine($"Loading: {title}");

        _content = File.ReadAllText(path);
    }

    public string Read()
    {
        return _content;
    }
}
```

### 03 · המסמך

```csharp
IDocument[] documents =
{
    new TextDocument("Report", "report.txt"),
    new TextDocument("Manual", "manual.txt"),
    new TextDocument("Notes", "notes.txt")
};

foreach (var document in documents)
{
    Console.WriteLine(document.Title);
}
```

### 04 · המסמך

```text
Loading: Report
Loading: Manual
Loading: Notes
Report
Manual
Notes
```

### 05 · נוסיף Proxy

```csharp
public sealed class DocumentProxy : IDocument
{
    private readonly string _path;
    private TextDocument? _document;

    public string Title { get; }

    public DocumentProxy(string title, string path)
    {
        Title = title;
        _path = path;
    }

    public string Read()
    {
        if (_document is null)
        {
            _document = new TextDocument(Title, _path);
        }

        return _document.Read();
    }
}
```

### 06 · נוסיף Proxy

```csharp
IDocument[] documents =
{
    new DocumentProxy("Report", "report.txt"),
    new DocumentProxy("Manual", "manual.txt"),
    new DocumentProxy("Notes", "notes.txt")
};

foreach (var document in documents)
{
    Console.WriteLine(document.Title);
}
```

### 07 · נוסיף Proxy

```text
Report
Manual
Notes
```

### 08 · נוסיף Proxy

```csharp
Console.WriteLine(documents[1].Read());
```

### 09 · נוסיף Proxy

```text
Loading: Manual
```

### 10 · אותו Interface

```csharp
static void ShowDocument(IDocument document)
{
    Console.WriteLine(document.Title);
    Console.WriteLine(document.Read());
}
```

### 11 · אותו Interface

```csharp
ShowDocument(
    new TextDocument("Report", "report.txt"));
```

### 12 · אותו Interface

```csharp
ShowDocument(
    new DocumentProxy("Report", "report.txt"));
```

### 13 · אפשר גם עם Lazy

```csharp
public sealed class DocumentProxy : IDocument
{
    private readonly Lazy<TextDocument> _document;

    public string Title { get; }

    public DocumentProxy(string title, string path)
    {
        Title = title;

        _document = new Lazy<TextDocument>(
            () => new TextDocument(title, path));
    }

    public string Read()
    {
        return _document.Value.Read();
    }
}
```
