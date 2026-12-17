# תבנית Bridge

[למאמר המקורי בבלוג](https://hernan-yehuda.net/bridge/) · 2026-11-29

הרכיבו דוחות טקסט ו-HTML ובדקו את התוצאה בכל אחד מאופני התצוגה.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01

```text
TextSalesReport
HtmlSalesReport
TextInventoryReport
HtmlInventoryReport
```

### 02 · נתחיל מהפלט

```csharp
public interface IReportOutput
{
    void WriteHeading(string text);

    void WriteValue(string label, string value);
}
```

### 03 · נתחיל מהפלט

```csharp
public sealed class ConsoleReportOutput : IReportOutput
{
    public void WriteHeading(string text)
    {
        Console.WriteLine(text);
        Console.WriteLine(new string('=', text.Length));
    }

    public void WriteValue(string label, string value)
    {
        Console.WriteLine($"{label}: {value}");
    }
}
```

### 04 · נתחיל מהפלט

```csharp
using System.Net;
using System.Text;

public sealed class HtmlReportOutput : IReportOutput
{
    private readonly StringBuilder _html = new();

    public void WriteHeading(string text)
    {
        _html.Append("<h2>")
             .Append(WebUtility.HtmlEncode(text))
             .AppendLine("</h2>");
    }

    public void WriteValue(string label, string value)
    {
        _html.Append("<p><strong>")
             .Append(WebUtility.HtmlEncode(label))
             .Append(":</strong> ")
             .Append(WebUtility.HtmlEncode(value))
             .AppendLine("</p>");
    }

    public string GetHtml()
    {
        return _html.ToString();
    }
}
```

### 05 · משפחת הדוחות

```csharp
public abstract class Report
{
    protected IReportOutput Output { get; }

    protected Report(IReportOutput output)
    {
        Output = output;
    }

    public abstract void Generate();
}
```

### 06 · משפחת הדוחות

```csharp
public sealed record Sale(
    string Product,
    int Quantity,
    decimal UnitPrice);

public sealed class SalesReport : Report
{
    private readonly IReadOnlyList<Sale> _sales;

    public SalesReport(
        IReadOnlyList<Sale> sales,
        IReportOutput output)
        : base(output)
    {
        _sales = sales;
    }

    public override void Generate()
    {
        Output.WriteHeading("Sales report");

        decimal total = 0;

        foreach (var sale in _sales)
        {
            decimal amount = sale.Quantity * sale.UnitPrice;

            Output.WriteValue(
                sale.Product,
                $"{sale.Quantity} x {sale.UnitPrice:0.00} = {amount:0.00}");

            total += amount;
        }

        Output.WriteValue("Total", $"{total:0.00}");
    }
}
```

### 07 · משפחת הדוחות

```csharp
public sealed record StockItem(
    string Product,
    int Available,
    int Minimum);

public sealed class InventoryReport : Report
{
    private readonly IReadOnlyList<StockItem> _items;

    public InventoryReport(
        IReadOnlyList<StockItem> items,
        IReportOutput output)
        : base(output)
    {
        _items = items;
    }

    public override void Generate()
    {
        Output.WriteHeading("Inventory report");

        foreach (var item in _items)
        {
            string status = item.Available < item.Minimum
                ? "Below minimum"
                : "OK";

            Output.WriteValue(
                item.Product,
                $"{item.Available} available ({status})");
        }
    }
}
```

### 08 · נחבר את החלקים

```csharp
Sale[] sales =
[
    new("Keyboard", 2, 150m),
    new("Mouse", 3, 80m)
];

Report report = new SalesReport(
    sales,
    new ConsoleReportOutput());

report.Generate();
```

### 09 · נחבר את החלקים

```csharp
var htmlOutput = new HtmlReportOutput();

Report report = new SalesReport(sales, htmlOutput);

report.Generate();

string html = htmlOutput.GetHtml();
```

### 10 · נחבר את החלקים

```csharp
StockItem[] items =
[
    new("Keyboard", 4, 10),
    new("Mouse", 25, 10)
];

var htmlOutput = new HtmlReportOutput();

Report report = new InventoryReport(items, htmlOutput);

report.Generate();

string html = htmlOutput.GetHtml();
```
