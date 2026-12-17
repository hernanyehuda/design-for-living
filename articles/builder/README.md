# תבנית Builder

[למאמר המקורי בבלוג](https://hernan-yehuda.net/builder/) · 2026-11-23

הרכיבו דוח מכירות משתי שורות בעזרת Director ו-Builder ובדקו שהסכום הוא 540.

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
var report = new SalesReport(
    orders,
    true,
    false,
    true,
    "Monthly Sales",
    null,
    true);
```

### 02

```csharp
var report = new SalesReport(
    orders: orders,
    includeDetails: true,
    includeCharts: false,
    includeSummary: true,
    title: "Monthly Sales",
    footer: null,
    groupByCustomer: true);
```

### 03 · לבנות את אותו הדוח, בכמה צורות

```csharp
if (format == ReportFormat.Html)
{
    // Add an HTML heading.
}
else
{
    // Add a plain-text heading.
}
```

### 04 · לבנות את אותו הדוח, בכמה צורות

```csharp
public sealed record Sale(
    string Product,
    int Quantity,
    decimal UnitPrice);
```

### 05 · לבנות את אותו הדוח, בכמה צורות

```csharp
public interface ISalesReportBuilder
{
    void SetTitle(string title);

    void AddSale(Sale sale);

    void SetTotal(decimal total);
}
```

### 06 · מישהו צריך לנהל את העבודה

```csharp
public sealed class SalesReportDirector
{
    public void Construct(
        string title,
        IEnumerable<Sale> sales,
        ISalesReportBuilder builder)
    {
        builder.SetTitle(title);

        decimal total = 0;

        foreach (Sale sale in sales)
        {
            builder.AddSale(sale);

            total += sale.Quantity * sale.UnitPrice;
        }

        builder.SetTotal(total);
    }
}
```

### 07 · המימוש הראשון: טקסט פשוט

```csharp
using System.Text;

public sealed class TextSalesReportBuilder
    : ISalesReportBuilder
{
    private readonly StringBuilder _text = new();

    public void SetTitle(string title)
    {
        _text.AppendLine(title);
        _text.AppendLine(new string('=', title.Length));
    }

    public void AddSale(Sale sale)
    {
        decimal amount = sale.Quantity * sale.UnitPrice;

        _text.AppendLine(
            $"{sale.Product}: {sale.Quantity} x " +
            $"{sale.UnitPrice:0.00} = {amount:0.00}");
    }

    public void SetTotal(decimal total)
    {
        _text.AppendLine($"Total: {total:0.00}");
    }

    public string Build()
    {
        return _text.ToString();
    }
}
```

### 08 · המימוש הראשון: טקסט פשוט

```csharp
Sale[] sales =
[
    new("Keyboard", 2, 150m),
    new("Mouse", 3, 80m)
];

var director = new SalesReportDirector();
var builder = new TextSalesReportBuilder();

director.Construct("Monthly Sales", sales, builder);

string report = builder.Build();

Console.WriteLine(report);
```

### 09 · המימוש הראשון: טקסט פשוט

```text
Monthly Sales
=============
Keyboard: 2 x 150.00 = 300.00
Mouse: 3 x 80.00 = 240.00
Total: 540.00
```

### 10 · עכשיו נוסיף HTML

```csharp
using System.Net;
using System.Text;

public sealed class HtmlSalesReportBuilder
    : ISalesReportBuilder
{
    private readonly StringBuilder _html = new();

    public void SetTitle(string title)
    {
        _html.AppendLine(
            $"<h1>{WebUtility.HtmlEncode(title)}</h1>");
    }

    public void AddSale(Sale sale)
    {
        string product =
            WebUtility.HtmlEncode(sale.Product);

        decimal amount = sale.Quantity * sale.UnitPrice;

        _html.AppendLine(
            $"<p>{product}: {sale.Quantity} x " +
            $"{sale.UnitPrice:0.00} = {amount:0.00}</p>");
    }

    public void SetTotal(decimal total)
    {
        _html.AppendLine(
            $"<strong>Total: {total:0.00}</strong>");
    }

    public string Build()
    {
        return $"<article>\n{_html}</article>";
    }
}
```

### 11 · עכשיו נוסיף HTML

```csharp
var builder = new HtmlSalesReportBuilder();

director.Construct("Monthly Sales", sales, builder);

string html = builder.Build();
```

### 12 · ומה עם הבונים שיש בהם שרשרת מתודות?

```csharp
var message = new EmailMessageBuilder()
    .To("customer@example.com")
    .WithSubject("Your order")
    .WithBody("The order is ready.")
    .Build();
```

### 13 · ומה עם הבונים שיש בהם שרשרת מתודות?

```csharp
public sealed class EmailMessage
{
    public string Recipient { get; }
    public string Subject { get; }
    public string Body { get; }

    internal EmailMessage(
        string recipient,
        string subject,
        string body)
    {
        Recipient = recipient;
        Subject = subject;
        Body = body;
    }
}

public sealed class EmailMessageBuilder
{
    private string? _recipient;
    private string _subject = "";
    private string _body = "";

    public EmailMessageBuilder To(string recipient)
    {
        _recipient = recipient;
        return this;
    }

    public EmailMessageBuilder WithSubject(string subject)
    {
        _subject = subject;
        return this;
    }

    public EmailMessageBuilder WithBody(string body)
    {
        _body = body;
        return this;
    }

    public EmailMessage Build()
    {
        if (string.IsNullOrWhiteSpace(_recipient))
        {
            throw new InvalidOperationException(
                "A recipient is required.");
        }

        return new EmailMessage(
            _recipient,
            _subject,
            _body);
    }
}
```

### 14 · מתי אפשר להסתפק בפחות?

```csharp
var options = new ReportOptions
{
    Title = "Monthly Sales",
    IncludeDetails = true,
    IncludeSummary = true
};
```
