using System.Globalization;
using System.Net;
using System.Text;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine("PASS: " + name); }
var original = Console.Out;
var capture = new StringWriter();
Console.SetOut(capture);
{
Sale[] sales =
[
    new("Keyboard", 2, 150m),
    new("Mouse", 3, 80m)
];

Report report = new SalesReport(
    sales,
    new ConsoleReportOutput());

report.Generate();
}
Console.SetOut(original);
Check(capture.ToString().Contains("Total: 540.00"), "Console sales total");
{
Sale[] sales = [new("Keyboard", 2, 150m), new("Mouse", 3, 80m)];
var htmlOutput = new HtmlReportOutput();

Report report = new SalesReport(sales, htmlOutput);

report.Generate();

string html = htmlOutput.GetHtml();
Check(html.Contains("<strong>Total:</strong> 540.00"), "HTML sales total");
Check(html.Contains("2 x 150.00 = 300.00"), "Sale calculation");
}
{
StockItem[] items =
[
    new("Keyboard", 4, 10),
    new("Mouse", 25, 10)
];

var htmlOutput = new HtmlReportOutput();

Report report = new InventoryReport(items, htmlOutput);

report.Generate();

string html = htmlOutput.GetHtml();
Check(html.Contains("4 available (Below minimum)"), "Below minimum inventory");
Check(html.Contains("25 available (OK)"), "Sufficient inventory");
}
capture = new StringWriter();
Console.SetOut(capture);
new InventoryReport([new("Keyboard", 10, 10)], new ConsoleReportOutput()).Generate();
Console.SetOut(original);
Check(capture.ToString().Contains("10 available (OK)"), "Console inventory and threshold equality");
var safe = new HtmlReportOutput();
safe.WriteHeading("<script>");
safe.WriteValue("<label>", "A&B");
Check(safe.GetHtml().Contains("&lt;script&gt;") && safe.GetHtml().Contains("&lt;label&gt;") && safe.GetHtml().Contains("A&amp;B"), "HTML encoding");
var empty = new HtmlReportOutput();
new SalesReport([], empty).Generate();
Check(empty.GetHtml().Contains("0.00"), "Empty sales");
var before = empty.GetHtml();
new SalesReport([], empty).Generate();
Check(empty.GetHtml() == before + before, "Documented accumulation");
Console.WriteLine("All checks passed.");
public interface IReportOutput
{
    void WriteHeading(string text);

    void WriteValue(string label, string value);
}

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

public abstract class Report
{
    protected IReportOutput Output { get; }

    protected Report(IReportOutput output)
    {
        Output = output;
    }

    public abstract void Generate();
}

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
