# תבנית Strategy בשפת #C: האם באמת צריך מחלקה לכל דבר?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/strategy-pattern-csharp/) · 2026-09-16

החליפו את ExpressShipping ב-RegularShipping ובדקו איך משתנה מחיר המשלוח.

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
public decimal CalculateShipping(Order order, ShippingType type)
{
    return type switch
    {
        ShippingType.Regular => 20 + order.WeightKg * 3,
        ShippingType.Express => 40 + order.WeightKg * 5,
        ShippingType.Pickup  => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
```

### 02 · לתת לכל דרך חישוב מקום משלה

```csharp
public interface IShippingStrategy
{
    decimal Calculate(Order order);
}
```

### 03 · לתת לכל דרך חישוב מקום משלה

```csharp
public sealed class RegularShipping : IShippingStrategy
{
    public decimal Calculate(Order order) =>
        20 + order.WeightKg * 3;
}

public sealed class ExpressShipping : IShippingStrategy
{
    public decimal Calculate(Order order) =>
        40 + order.WeightKg * 5;
}

public sealed class PickupShipping : IShippingStrategy
{
    public decimal Calculate(Order order) => 0;
}
```

### 04 · לתת לכל דרך חישוב מקום משלה

```csharp
public sealed class ShippingCalculator
{
    private readonly IShippingStrategy _strategy;

    public ShippingCalculator(IShippingStrategy strategy)
    {
        _strategy = strategy;
    }

    public decimal Calculate(Order order) =>
        _strategy.Calculate(order);
}
```

### 05 · לתת לכל דרך חישוב מקום משלה

```csharp
var order = new Order(2.5m);
var calculator = new ShippingCalculator(new ExpressShipping());

decimal price = calculator.Calculate(order); // 52.5
```

### 06 · לתת לכל דרך חישוב מקום משלה

```csharp
public record Order(decimal WeightKg);
```

### 07 · ומה אם כל החישוב הוא שורה אחת?

```csharp
public sealed class ShippingCalculator
{
    private readonly Func<Order, decimal> _calculateShipping;

    public ShippingCalculator(Func<Order, decimal> calculateShipping)
    {
        _calculateShipping = calculateShipping;
    }

    public decimal Calculate(Order order) =>
        _calculateShipping(order);
}
```

### 08 · ומה אם כל החישוב הוא שורה אחת?

```csharp
var order = new Order(2.5m);

var calculator = new ShippingCalculator(
    order => 40 + order.WeightKg * 5);

decimal price = calculator.Calculate(order); // 52.5
```
