var date = new DateTime(2014, 8, 8);
Console.WriteLine(date.DaysToEndOfMonth());
string[] employees = ["Alice", "Dan", "Avi"];
Console.WriteLine(string.Join(", ", employees.Where(name => name.StartsWith("A"))));

public static class DateTimeExtensions
{
    public static int DaysToEndOfMonth(this DateTime date)
    {
        return DateTime.DaysInMonth(date.Year, date.Month) - date.Day;
    }
}
