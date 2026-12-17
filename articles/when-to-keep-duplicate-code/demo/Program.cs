using System;
void Equal(decimal expected, decimal actual) { if (expected != actual) throw new Exception($"Expected {expected}, got {actual}"); }
foreach (decimal total in new[] { 0m, 100m, 500m, 1000m }) {
 Equal(total * 0.1m, Initial.MemberDiscount.Calculate(total));
 Equal(total * 0.1m, Initial.BirthdayDiscount.Calculate(total));
 Equal(total * 0.1m, Shared.DiscountCalculator.Calculate(total));
 Equal(total * 0.1m, Separate.MemberDiscount.Calculate(total));
 Equal(Math.Min(total * 0.1m, 50m), Separate.BirthdayDiscount.Calculate(total));
 Equal(Separate.MemberDiscount.Calculate(total), Flag.Calculator.Calculate(total, false));
 Equal(Separate.BirthdayDiscount.Calculate(total), Flag.Calculator.Calculate(total, true));
}
Console.WriteLine("28 checks passed: unchanged membership; birthday cap; before, at and above cap; zero.");

namespace Initial {
public static class MemberDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}

public static class BirthdayDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}
}
namespace Shared {
public static class DiscountCalculator
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}
}
namespace Flag { public static class Calculator {
public static decimal Calculate(decimal total, bool isBirthday)
{
    decimal discount = total * 0.10m;

    return isBirthday ? Math.Min(discount, 50m) : discount;
}
}}
namespace Separate {
public static class MemberDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}

public static class BirthdayDiscount
{
    public static decimal Calculate(decimal total)
    {
        return Math.Min(total * 0.10m, 50m);
    }
}
}
