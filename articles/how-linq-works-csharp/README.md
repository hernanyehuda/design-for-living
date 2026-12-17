# איך עובד Linq ב- #C

[למאמר המקורי בבלוג](https://hernan-yehuda.net/how-linq-works-csharp/) · 2021-07-13

בדקו כמה ימים נשארו עד סוף החודש וסננו שמות שמתחילים באות A.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01

```csharp
DateTime date = new DateTime(2014, 8, 8);
int daysUntilEndOfMonth = DateTime.DaysInMonth(date.Year, date.Month) - date.Day;
```

### 02

```csharp
public static class DateTimeExtensions
{
    public static int DaysToEndOfMonth(DateTime date)
    {
        return DateTime.DaysInMonth(date.Year, date.Month) - date.Day;
    }
}
```

### 03

```csharp
DateTime date = new DateTime(2014, 8, 8);
int daysUntilEndOfMonth = DateTimeExtensions.DaysToEndOfMonth(date);
```

### 04

```csharp
public static int DaysToEndOfMonth(this DateTime date)
{
    return DateTime.DaysInMonth(date.Year, date.Month) - date.Day;
}
```

### 05

```csharp
int daysUntilEndOfMonth = date.DaysToEndOfMonth();
```

### 06

```csharp
public static class FilterExtensions
{
    public static IEnumerable<string> StringThatStartWith
    (this IEnumerable<string> input,string start )
    {
        foreach (var s in input)
        {
            if (s.StartsWith(start))
            {
                yield return s;
            }
        }
    }
}
```

### 07

```csharp
IEnumerable<string> employees = new[] {"Avi", "Danny", "Moshe"};
var startWithA = employees.StringThatStartWith("A");
```

### 08

```csharp
public static class FilterExtensions
{
    public static IEnumerable<T> Filter<T>
    (this IEnumerable<T> input,FilterDelegate<T> issue)
    {
        foreach (var item in input)
        {
            if (issue(item))
            {
                yield return item;
            }
        }
    }
  
    public delegate bool FilterDelegate<T>(T item);
}
```

### 09

```csharp
static void Main(string[] args)
{
    IEnumerable<string> employees = new[] { "Avi", "Danny", "Moshe" };
    var startWithA = employees.Filter(StringThatStartWithA);
}
  
private static bool StringThatStartWithA(string s)
{
    return s.StartsWith("A");
}
```

### 10

```csharp
var startWithA = employees.Filter(delegate(string item)
{
    return item.StartsWith("A");
});
```

### 11

```csharp
var startWithA = employees.Filter((item)=>item.StartsWith("A"));
```

### 12

```csharp
Func<int, int, int> Multi = (x, y) => x*y;
Console.WriteLine(Multi(3,5));
```

### 13

```csharp
public static class FilterExtensions
{
  public static IEnumerable<T> Filter<T>
  (this IEnumerable<T> input, Func<T,bool> issue)
  {
      foreach (var item in input)
      {
          if (issue(item))
          {
              yield return item;
          }
      }
  }
}
```

### 14

```csharp
var result = employees.Where(e => e.StartsWith("A"))
                      .OrderByDescending(e => e.Length);
```
