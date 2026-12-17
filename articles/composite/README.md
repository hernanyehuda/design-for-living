# תבנית Composite

[למאמר המקורי בבלוג](https://hernan-yehuda.net/composite/) · 2026-11-30

חשבו ברקורסיה את הגודל של תיקייה שמכילה קבצים ותיקיות משנה.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · קובץ ותיקייה

```csharp
public interface IFileSystemItem
{
    string Name { get; }

    long GetSize();
}
```

### 02 · קובץ ותיקייה

```csharp
public sealed class FileItem : IFileSystemItem
{
    private readonly long _sizeInBytes;

    public string Name { get; }

    public FileItem(string name, long sizeInBytes)
    {
        if (sizeInBytes < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sizeInBytes));
        }

        Name = name;
        _sizeInBytes = sizeInBytes;
    }

    public long GetSize()
    {
        return _sizeInBytes;
    }
}
```

### 03 · קובץ ותיקייה

```csharp
public sealed class Folder : IFileSystemItem
{
    private readonly List<IFileSystemItem> _children = new();

    public string Name { get; }

    public Folder(string name)
    {
        Name = name;
    }

    public void Add(IFileSystemItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _children.Add(item);
    }

    public long GetSize()
    {
        long total = 0;

        foreach (var child in _children)
        {
            total += child.GetSize();
        }

        return total;
    }
}
```

### 04 · נבנה עץ קטן

```csharp
var documents = new Folder("Documents");

documents.Add(new FileItem("spec.pdf", 1_200));
documents.Add(new FileItem("notes.txt", 300));

var project = new Folder("Project");

project.Add(new FileItem("readme.txt", 100));
project.Add(documents);

Console.WriteLine(project.GetSize()); // 1600
```

### 05 · נבנה עץ קטן

```text
Project
├── readme.txt       100
└── Documents
    ├── spec.pdf    1200
    └── notes.txt    300
```

### 06 · נבנה עץ קטן

```csharp
static void PrintSize(IFileSystemItem item)
{
    Console.WriteLine(
        $"{item.Name}: {item.GetSize()} bytes");
}
```

### 07 · נבנה עץ קטן

```csharp
PrintSize(new FileItem("logo.png", 800));
PrintSize(project);
```

### 08 · נבנה עץ קטן

```text
logo.png: 800 bytes
Project: 1600 bytes
```

### 09 · איפה צריכה להיות המתודה Add?

```csharp
var folder = new Folder("Documents");

folder.Add(new FileItem("notes.txt", 300));
```

### 10 · איפה צריכה להיות המתודה Add?

```csharp
IFileSystemItem item = folder;

// Does not compile:
// item.Add(new FileItem("todo.txt", 200));
```

### 11 · עץ צריך להישאר עץ

```csharp
var folder = new Folder("Loop");

folder.Add(folder);
```
