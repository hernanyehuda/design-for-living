var order = new Order(2.5m);
var calculator = new ShippingCalculator(new ExpressShipping());

decimal price = calculator.Calculate(order); // 52.5
Console.WriteLine(price);

public record Order(decimal WeightKg);

public interface IShippingStrategy
{
    decimal Calculate(Order order);
}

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
