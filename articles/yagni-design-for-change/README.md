# לתכנן להרחבה בלי לממש את כל העתיד

[למאמר המקורי בבלוג](https://hernan-yehuda.net/yagni-design-for-change/) · 2026-12-13

ייצוא מקומי ל-CSV עם שם לקוח שמכיל פסיק. נסו להוסיף פורמט נוסף רק כשתהיה דרישה כזאת.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · בחזרה לדוח

```csharp
public record SalesReportRow(
    string CustomerName,
    decimal TotalSales,
    decimal Discount,
    decimal AmountDue);
```

### 02 · וכאן מתחילים להתכונן

```csharp
public interface IReportExporter
{
    Task ExportAsync(
        IReadOnlyList<SalesReportRow> rows,
        Stream destination,
        CancellationToken cancellationToken);
}
```
