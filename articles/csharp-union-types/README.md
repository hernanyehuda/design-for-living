# שירים, פרסומות ו-Union Types בשפת ‎C#‎

[למאמר המקורי בבלוג](https://hernan-yehuda.net/csharp-union-types/) · 2026-12-16

השוו בין לוח שידורים שמבוסס על Union, היררכיה סגורה ו-Visitor. בדקו מה קורה במשבצת ריקה ומדוע חסרות 220 שניות לשיבוץ השיר.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

### ניסוי עם הקומפיילר

הפקודה הבאה מוסיפה את הג'ינגל ל-Item ומגדירה את CS8509 כשגיאה. הבנייה אמורה להיכשל פעמיים, ב-Label וב-Seconds.

```sh
dotnet build demo -p:DefineConstants=EXTRA -p:WarningsAsErrors=CS8509
```

בדקו מדוע שתי המתודות ב-[Coverage.cs](demo/Coverage.cs) עוברות את אותה בדיקה. נסו להוסיף ל-Label ול-Seconds טיפול מפורש בג'ינגל. להרצה רגילה חזרו לפקודה הראשונה. החריגה SwitchExpressionException בתחילת הניסוי עם המערך הריק נתפסת בכוונה.

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · לוח השידורים

```csharp
public record Song(string Title, string Artist, int Seconds);
public record Ad(string Client, TimeSpan Duration);
```

### 02 · לוח השידורים

```csharp
var playlist = new List<object>
{
    new Song("Alive", "Pearl Jam", 340),
    new Ad("Coffee", TimeSpan.FromSeconds(30)),
    new Song("Yesterday", "The Beatles", 125)
};

playlist.Add(new DateTime(1970, 1, 1));
```

### 03 · Union Types

```csharp
public union Item(Song, Ad);
```

### 04 · Union Types

```csharp
Item song = new Song("Alive", "Pearl Jam", 340);
Item ad = new Ad("Coffee", TimeSpan.FromSeconds(30));
```

### 05 · Union Types

```csharp
var playlist = new List<Item>
{
    new Song("Alive", "Pearl Jam", 340),
    new Ad("Coffee", TimeSpan.FromSeconds(30)),
    new Song("Yesterday", "The Beatles", 125)
};
```

### 06 · Union Types

```csharp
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

foreach (var item in playlist)
    Console.WriteLine(Label(item));

Console.WriteLine(playlist.Sum(Seconds));
```

### 07 · Union Types

```text
Pearl Jam - Alive
Advertisement: Coffee
The Beatles - Yesterday
495
```

### 08 · ג’ינגל

```csharp
public record Jingle(int Seconds);
public union Item(Song, Ad, Jingle);
```

### 09 · ג’ינגל

```csharp
static void Print(Item item)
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
```

### 10 · ג’ינגל

```xml
<PropertyGroup>
    <WarningsAsErrors>$(WarningsAsErrors);CS8509</WarningsAsErrors>
</PropertyGroup>
```

### 11 · אותה אזהרה גם ב-Enum

```csharp
public enum Status
{
    New,
    Sent,
    Cancelled
}

static string GetDescription(Status status) => status switch
{
    Status.New => "New order",
    Status.Sent => "Order sent"
};
```

### 12 · אותה אזהרה גם ב-Enum

```csharp
Status status = (Status)123;
```

### 13 · אותה אזהרה גם ב-Enum

```csharp
static string Label(Item item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}",
    _ => "Unknown"
};
```

### 14 · עוד לפני ששיבצתי את השיר הראשון

```csharp
var slots = new Item[10];
Console.WriteLine(slots[0].Value is null); // True
```

### 15 · עוד לפני ששיבצתי את השיר הראשון

```csharp
static string Label(Item item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}",
    null => "Empty slot"
};
```

### 16 · ומה רע בירושה?

```csharp
public abstract class BroadcastItem
{
    public abstract int Seconds { get; }
}

public sealed class Song(string title, string artist, int seconds)
    : BroadcastItem
{
    public string Title { get; } = title;
    public string Artist { get; } = artist;
    public override int Seconds => seconds;
}

public sealed class Ad(string client, TimeSpan duration)
    : BroadcastItem
{
    public string Client { get; } = client;
    public override int Seconds => (int)duration.TotalSeconds;
}
```

### 17 · ומה רע בירושה?

```csharp
var totalSeconds = playlist.Sum(item => item.Seconds);
```

### 18 · ומה רע בירושה?

```csharp
static string Label(BroadcastItem item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}"
};
```

### 19 · Closed Hierarchies

```csharp
public closed class BroadcastItem
{
    public abstract int Seconds { get; }
}
```

### 20 · Closed Hierarchies

```csharp
public sealed class Jingle : BroadcastItem
{
    public override int Seconds => 10;
}
```

### 21 · Closed Hierarchies

```csharp
public class ExternalContent(int seconds) : BroadcastItem
{
    public override int Seconds => seconds;
}
```

### 22 · רגע, ומה עם עקרון ה-Open/Closed?

```csharp
static decimal CalculateCost(Item item) => item switch
{
    Song s => s.Seconds * 0.02m,
    Ad a => -150m,
    Jingle j => 0m
};
```

### 23 · ביקור קצר אצל Visitor

```csharp
public interface IVisitor<T>
{
    T Visit(Song song);
    T Visit(Ad ad);
}

public interface IItem
{
    T Accept<T>(IVisitor<T> visitor);
}
```

### 24 · ביקור קצר אצל Visitor

```csharp
public record Song(string Title, string Artist, int Seconds) : IItem
{
    public T Accept<T>(IVisitor<T> visitor) => visitor.Visit(this);
}

public record Ad(string Client, TimeSpan Duration) : IItem
{
    public T Accept<T>(IVisitor<T> visitor) => visitor.Visit(this);
}
```

### 25 · ביקור קצר אצל Visitor

```csharp
public class LabelVisitor : IVisitor<string>
{
    public string Visit(Song s) => $"{s.Artist} - {s.Title}";
    public string Visit(Ad a) => $"Advertisement: {a.Client}";
}
```

### 26 · ביקור קצר אצל Visitor

```csharp
IItem item = new Song("Alive", "Pearl Jam", 340);
var visitor = new LabelVisitor();
Console.WriteLine(item.Accept(visitor));
```

### 27 · ביקור קצר אצל Visitor

```csharp
static string Label(Item item) => item switch
{
    Song s => $"{s.Artist} - {s.Title}",
    Ad a => $"Advertisement: {a.Client}"
};
```

### 28 · של מי המחלקות האלה בכלל?

```csharp
public sealed class NewsBulletin
{
    public string Headline { get; init; }
    public int LengthMilliseconds { get; init; }
}
```

### 29 · של מי המחלקות האלה בכלל?

```csharp
public sealed class NewsAdapter(NewsBulletin news) : BroadcastItem
{
    public string Headline => news.Headline;
    public override int Seconds => news.LengthMilliseconds / 1000;
}
```

### 30 · של מי המחלקות האלה בכלל?

```csharp
NewsAdapter n => n.Headline
```

### 31 · של מי המחלקות האלה בכלל?

```csharp
public union Item(Song, Ad, Jingle, NewsBulletin);

static int Seconds(Item item) => item switch
{
    Song s => s.Seconds,
    Ad a => (int)a.Duration.TotalSeconds,
    Jingle j => j.Seconds,
    NewsBulletin n => n.LengthMilliseconds / 1000
};
```

### 32 · אז מתי בכל זאת הייתי משתמש ב-Union בלי להתלבט יותר מדי?

```csharp
public record Scheduled(Guid Id);
public record MissingBroadcastRights(string Title);
public record InsufficientTime(int RequiredSeconds, int AvailableSeconds);

public union ScheduleResult(
    Scheduled,
    MissingBroadcastRights,
    InsufficientTime);
```

### 33 · אז מתי בכל זאת הייתי משתמש ב-Union בלי להתלבט יותר מדי?

```csharp
static ScheduleResult Schedule(
    Song song, bool hasRights, int availableSeconds)
{
    if (!hasRights)
        return new MissingBroadcastRights(song.Title);

    if (song.Seconds > availableSeconds)
        return new InsufficientTime(song.Seconds, availableSeconds);

    return new Scheduled(Guid.NewGuid());
}
```

### 34 · אז מתי בכל זאת הייתי משתמש ב-Union בלי להתלבט יותר מדי?

```csharp
var result = Schedule(new Song("Alive", "Pearl Jam", 340), true, 120);

var message = result switch
{
    Scheduled s => $"Scheduled successfully. Id: {s.Id}",
    MissingBroadcastRights r => $"No broadcast rights for {r.Title}",
    InsufficientTime t =>
        $"Missing {t.RequiredSeconds - t.AvailableSeconds} seconds"
};

Console.WriteLine(message);
```

### 35 · אז מתי בכל זאת הייתי משתמש ב-Union בלי להתלבט יותר מדי?

```text
Missing 220 seconds
```
