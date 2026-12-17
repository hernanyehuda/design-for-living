using System.Globalization;
using System.Text;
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
void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS: " + name); }
var amounts = calculator.Calculate(order, 0.10m);
Check(amounts == new InvoiceAmounts(380m,38m,418m), "Totals");
Check(archive.Get(documentId).Contains("Total: 418.00"), "Rendered document");
Check(invoices.CreateInvoice(42) != documentId, "Documented repeated creation");
Check(calculator.Calculate(order,0).Total == 380m, "Zero tax");
var rounded = calculator.Calculate(new Order(1,"Test",new[]{new OrderLine("Test",1,0.05m)}),0.10m);
Check(rounded.Tax == 0.01m, "Rounding midpoint away from zero");
bool missing = false;
try { invoices.CreateInvoice(-1); } catch (KeyNotFoundException) { missing=true; }
Check(missing, "Missing order");
bool invalid = false;
try { calculator.Calculate(order,1.1m); } catch (ArgumentOutOfRangeException) { invalid=true; }
Check(invalid, "Invalid tax rate");
{
int orderId=42; decimal taxRate=0.10m;
Order directOrder = orderReader.GetById(orderId);

InvoiceAmounts directAmounts = calculator.Calculate(
    directOrder,
    taxRate);

string document = renderer.Render(directOrder, directAmounts);

Guid directId = archive.Save(document);
Check(archive.Get(directId).Contains("418.00"), "Direct subsystem flow");
}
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

