using System.Text;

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

public sealed record Sale(
    string Product,
    int Quantity,
    decimal UnitPrice);

public interface ISalesReportBuilder
{
    void SetTitle(string title);

    void AddSale(Sale sale);

    void SetTotal(decimal total);
}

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
