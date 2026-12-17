# מה חדש בשפת ‎C# 15‎?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/whats-new-csharp-15/) · 2026-11-19

נסו את ה-indexer שנוסף לטווח באמצעות extension. האינדקס 2 מחזיר 22 בטווח שמתחיל ב-20.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · 1. Union Types: מתודה אחת, כמה סוגי תוצאות

```csharp
public class CustomerResult
{
    public Customer? Customer { get; init; }
    public string? Error { get; init; }
    public bool NotFound { get; init; }
}
```

### 02 · 1. Union Types: מתודה אחת, כמה סוגי תוצאות

```csharp
public sealed record CustomerFound(int Id, string Name);

public sealed record CustomerNotFound(int Id);

public sealed record InvalidCustomerId(string Reason);
```

### 03 · 1. Union Types: מתודה אחת, כמה סוגי תוצאות

```csharp
public union CustomerLookupResult(
    CustomerFound,
    CustomerNotFound,
    InvalidCustomerId);
```

### 04 · 1. Union Types: מתודה אחת, כמה סוגי תוצאות

```csharp
static CustomerLookupResult FindCustomer(int id)
{
    if (id <= 0)
        return new InvalidCustomerId("Id must be positive.");

    if (id == 42)
        return new CustomerFound(42, "Dana");

    return new CustomerNotFound(id);
}
```

### 05 · 1. Union Types: מתודה אחת, כמה סוגי תוצאות

```csharp
CustomerLookupResult result = FindCustomer(42);

string message = result switch
{
    CustomerFound customer =>
        $"Hello, {customer.Name}",

    CustomerNotFound missing =>
        $"Customer {missing.Id} was not found.",

    InvalidCustomerId invalid =>
        invalid.Reason,

    null =>
        "No result was initialized."
};
```

### 06 · מאיפה הגיע ה-null הזה?

```csharp
CustomerLookupResult result = default;
```

### 07 · 2. Closed Hierarchies: ירושה, אבל עם גבולות

```csharp
public closed record class JobState;

public sealed record Queued : JobState;

public sealed record Running(int Percent) : JobState;

public sealed record Completed(string FileName) : JobState;

public sealed record Failed(string Reason) : JobState;
```

### 08 · 2. Closed Hierarchies: ירושה, אבל עם גבולות

```csharp
static string Describe(JobState state) => state switch
{
    Queued => "Waiting",
    Running running => $"{running.Percent}%",
    Completed completed => completed.FileName,
    Failed failed => failed.Reason,
    null => "No state"
};
```

### 09 · 3. התחביר המקוצר של אוספים מקבל פרמטרים

```csharp
List<string> names = ["Dana", "Avi", "Noa"];
```

### 10 · 3. התחביר המקוצר של אוספים מקבל פרמטרים

```csharp
HashSet<string> names =
    new(StringComparer.OrdinalIgnoreCase)
    {
        "Dana",
        "DANA",
        "Avi"
    };
```

### 11 · 3. התחביר המקוצר של אוספים מקבל פרמטרים

```csharp
HashSet<string> names =
[
    with(StringComparer.OrdinalIgnoreCase),
    "Dana",
    "DANA",
    "Avi"
];

Console.WriteLine(names.Count); // 2
```

### 12 · 3. התחביר המקוצר של אוספים מקבל פרמטרים

```csharp
List<int> numbers = [with(capacity: 100), 10, 20, 30];
```

### 13 · 4. Extension Indexers: אינדקסרים כהרחבה

```csharp
public sealed record NumberRange(int Start, int Count);
```

### 14 · 4. Extension Indexers: אינדקסרים כהרחבה

```csharp
public static class NumberRangeExtensions
{
    extension(NumberRange range)
    {
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= range.Count)
                    throw new ArgumentOutOfRangeException(
                        nameof(index));

                return range.Start + index;
            }
        }
    }
}
```

### 15 · 4. Extension Indexers: אינדקסרים כהרחבה

```csharp
var range = new NumberRange(20, 5);
```

### 16 · 4. Extension Indexers: אינדקסרים כהרחבה

```text
20, 21, 22, 23, 24
```

### 17 · 4. Extension Indexers: אינדקסרים כהרחבה

```csharp
Console.WriteLine(range[0]); // 20
Console.WriteLine(range[1]); // 21
Console.WriteLine(range[2]); // 22
```

### 18 · 5. פקודות break ו-continue עם תווית

```csharp
int[,] values =
{
    { 3, 8, 1 },
    { 6, 9, 4 }
};

int target = 9;
(int Row, int Column)? found = null;

search:
for (int row = 0; row < values.GetLength(0); row++)
{
    for (int column = 0;
         column < values.GetLength(1);
         column++)
    {
        if (values[row, column] == target)
        {
            found = (row, column);
            break search;
        }
    }
}

Console.WriteLine(found);
```

### 19 · 6. איברים סטטיים בממשקים בסביבות ריצה ישנות

```csharp
public interface IFileSize
{
    public static long KilobytesToBytes(long value)
        => checked(value * 1024);
}
```

### 20 · 6. איברים סטטיים בממשקים בסביבות ריצה ישנות

```csharp
long bytes = IFileSize.KilobytesToBytes(64);
```

### 21 · 7. בטיחות זיכרון: עדיין ב-Preview

```csharp
unsafe
{
    int number = 10;
    int* pointer = &number;

    *pointer = 25;

    Console.WriteLine(number); // 25
}
```
