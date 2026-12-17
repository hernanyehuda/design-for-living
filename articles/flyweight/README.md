# תבנית Flyweight

[למאמר המקורי בבלוג](https://hernan-yehuda.net/flyweight/) · 2026-12-08

בדקו כמה אובייקטים של עצים משתמשים באותו מרקם ומה קורה כשמנסים לשנות את נתוני המקור.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · נחלק את המידע

```csharp
public sealed class TreeType
{
    private readonly byte[] _texture;

    public string Name { get; }

    public TreeType(string name, byte[] texture)
    {
        ArgumentNullException.ThrowIfNull(texture);

        Name = name;
        _texture = (byte[])texture.Clone();
    }

    public void Draw(int x, int y, double scale)
    {
        Console.WriteLine(
            $"{Name} at ({x}, {y}), " +
            $"scale: {scale}, " +
            $"texture: {_texture.Length} bytes");
    }
}
```

### 02 · איך מקבלים את אותו אובייקט?

```csharp
public sealed class TreeTypeFactory
{
    private readonly Dictionary<string, TreeType> _types =
        new(StringComparer.Ordinal);

    private readonly Func<string, byte[]> _loadTexture;

    public int Count => _types.Count;

    public TreeTypeFactory(
        Func<string, byte[]> loadTexture)
    {
        ArgumentNullException.ThrowIfNull(loadTexture);

        _loadTexture = loadTexture;
    }

    public TreeType Get(string name)
    {
        if (_types.TryGetValue(name, out var existing))
        {
            return existing;
        }

        byte[] texture = _loadTexture(name);

        var created = new TreeType(name, texture);

        _types.Add(name, created);

        return created;
    }
}
```

### 03 · ועכשיו העץ

```csharp
public sealed class Tree
{
    private readonly TreeType _type;

    public int X { get; }
    public int Y { get; }
    public double Scale { get; }

    public Tree(
        int x,
        int y,
        double scale,
        TreeType type)
    {
        ArgumentNullException.ThrowIfNull(type);

        X = x;
        Y = y;
        Scale = scale;
        _type = type;
    }

    public void Draw()
    {
        _type.Draw(X, Y, Scale);
    }
}
```

### 04 · ועכשיו העץ

```csharp
var factory = new TreeTypeFactory(name =>
{
    Console.WriteLine($"Loading texture: {name}");

    return name switch
    {
        "Oak" => new byte[] { 1, 2, 3 },
        "Pine" => new byte[] { 4, 5, 6, 7 },
        _ => throw new ArgumentException(
            $"Unknown tree type: {name}")
    };
});

var trees = new[]
{
    new Tree(10, 20, 1.0, factory.Get("Oak")),
    new Tree(80, 35, 1.5, factory.Get("Oak")),
    new Tree(40, 90, 0.8, factory.Get("Pine"))
};

foreach (var tree in trees)
{
    tree.Draw();
}

Console.WriteLine($"Tree objects: {trees.Length}");
Console.WriteLine($"Shared types: {factory.Count}");
```

### 05 · ועכשיו העץ

```text
Loading texture: Oak
Loading texture: Pine
```

### 06 · ועכשיו העץ

```text
Tree objects: 3
Shared types: 2
```

### 07 · ועכשיו העץ

```csharp
TreeType first = factory.Get("Oak");
TreeType second = factory.Get("Oak");

Console.WriteLine(
    ReferenceEquals(first, second)); // True
```
