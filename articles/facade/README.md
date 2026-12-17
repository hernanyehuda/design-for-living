# תבנית Facade

[למאמר המקורי בבלוג](https://hernan-yehuda.net/facade/) · 2026-12-01

השוו בין הפקת חשבונית דרך ה-Facade להפעלה ישירה של הרכיבים.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · לפני שמוסיפים מחלקה

```csharp
public sealed record OrderLine(
    string Description,
    int Quantity,
    decimal UnitPrice);

public sealed record Order(
    int Id,
    string CustomerName,
    IReadOnlyList<OrderLine> Lines);

public sealed record InvoiceAmounts(
    decimal Subtotal,
    decimal Tax,
    decimal Total);
```

### 02 · לפני שמוסיפים מחלקה

```csharp
public sealed class OrderReader
{
    private readonly Dictionary<int, Order> _orders;

    public OrderReader(IEnumerable<Order> orders)
    {
        _orders = orders.ToDictionary(order => order.Id);
    }

    public Order GetById(int orderId)
    {
        if (!_orders.TryGetValue(orderId, out var order))
        {
            throw new KeyNotFoundException(
                $"Order {orderId} was not found.");
        }

        return order;
    }
}
```

### 03 · לפני שמוסיפים מחלקה

```csharp
public sealed class InvoiceCalculator
{
    public InvoiceAmounts Calculate(
        Order order,
        decimal taxRate)
    {
        if (taxRate < 0 || taxRate > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(taxRate));
        }

        decimal subtotal = order.Lines.Sum(
            line => line.Quantity * line.UnitPrice);

        decimal tax = decimal.Round(
            subtotal * taxRate,
            2,
            MidpointRounding.AwayFromZero);

        return new InvoiceAmounts(
            subtotal,
            tax,
            subtotal + tax);
    }
}
```

### 04 · לפני שמוסיפים מחלקה

```csharp
using System.Globalization;
using System.Text;

public sealed class InvoiceRenderer
{
    public string Render(
        Order order,
        InvoiceAmounts amounts)
    {
        var text = new StringBuilder();

        text.AppendLine($"Invoice for order {order.Id}");
        text.AppendLine($"Customer: {order.CustomerName}");

        foreach (var line in order.Lines)
        {
            text.AppendLine(
                $"{line.Description}: " +
                $"{line.Quantity} x {Format(line.UnitPrice)}");
        }

        text.AppendLine($"Subtotal: {Format(amounts.Subtotal)}");
        text.AppendLine($"Tax: {Format(amounts.Tax)}");
        text.AppendLine($"Total: {Format(amounts.Total)}");

        return text.ToString();
    }

    private static string Format(decimal value)
    {
        return value.ToString(
            "0.00",
            CultureInfo.InvariantCulture);
    }
}
```

### 05 · לפני שמוסיפים מחלקה

```csharp
public sealed class InvoiceArchive
{
    private readonly Dictionary<Guid, string> _documents = new();

    public Guid Save(string document)
    {
        Guid documentId = Guid.NewGuid();

        _documents.Add(documentId, document);

        return documentId;
    }

    public string Get(Guid documentId)
    {
        return _documents[documentId];
    }
}
```

### 06 · לפני שמוסיפים מחלקה

```csharp
Order order = orderReader.GetById(orderId);

InvoiceAmounts amounts = calculator.Calculate(
    order,
    taxRate);

string document = renderer.Render(order, amounts);

Guid documentId = archive.Save(document);
```

### 07 · נוסיף Facade

```csharp
public sealed class InvoiceFacade
{
    private readonly OrderReader _orderReader;
    private readonly InvoiceCalculator _calculator;
    private readonly InvoiceRenderer _renderer;
    private readonly InvoiceArchive _archive;
    private readonly decimal _taxRate;

    public InvoiceFacade(
        OrderReader orderReader,
        InvoiceCalculator calculator,
        InvoiceRenderer renderer,
        InvoiceArchive archive,
        decimal taxRate)
    {
        _orderReader = orderReader;
        _calculator = calculator;
        _renderer = renderer;
        _archive = archive;
        _taxRate = taxRate;
    }

    public Guid CreateInvoice(int orderId)
    {
        Order order = _orderReader.GetById(orderId);

        InvoiceAmounts amounts = _calculator.Calculate(
            order,
            _taxRate);

        string document = _renderer.Render(order, amounts);

        return _archive.Save(document);
    }
}
```

### 08 · נוסיף Facade

```csharp
Guid documentId = invoices.CreateInvoice(orderId);
```

### 09 · נוסיף Facade

```csharp
var order = new Order(
    42,
    "Dana",
    new OrderLine[]
    {
        new("Keyboard", 2, 150m),
        new("Mouse", 1, 80m)
    });

var orderReader = new OrderReader(new[] { order });
var calculator = new InvoiceCalculator();
var renderer = new InvoiceRenderer();
var archive = new InvoiceArchive();

var invoices = new InvoiceFacade(
    orderReader,
    calculator,
    renderer,
    archive,
    taxRate: 0.10m);

Guid documentId = invoices.CreateInvoice(42);

Console.WriteLine(archive.Get(documentId));
```

### 10 · נוסיף Facade

```text
Invoice for order 42
Customer: Dana
Keyboard: 2 x 150.00
Mouse: 1 x 80.00
Subtotal: 380.00
Tax: 38.00
Total: 418.00
```
