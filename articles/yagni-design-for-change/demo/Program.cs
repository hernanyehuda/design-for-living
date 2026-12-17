using System.Globalization;

SalesReportRow[] rows = [new("Smith, Ltd.", 125m, 25m, 100m)];
Console.WriteLine("Customer,Total,Discount,AmountDue");
foreach (var row in rows)
{
    var name = row.CustomerName.Replace("\"", "\"\"");
    Console.WriteLine(FormattableString.Invariant($"\"{name}\",{row.TotalSales},{row.Discount},{row.AmountDue}"));
}

public record SalesReportRow(
    string CustomerName,
    decimal TotalSales,
    decimal Discount,
    decimal AmountDue);
