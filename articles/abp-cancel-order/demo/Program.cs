// Focus on the domain rule, independent of the ABP runtime.
foreach (var status in new[] { OrderStatus.New, OrderStatus.Shipped })
{
    var order = new Order(status);
    try { order.Cancel(); }
    catch (BusinessException ex) { Console.WriteLine(ex.Message); }
    Console.WriteLine($"{status} -> {order.Status}");
}

enum OrderStatus { New, Shipped, Cancelled }
class BusinessException(string code) : Exception(code) { }

class Order(OrderStatus initial)
{
    public OrderStatus Status { get; private set; } = initial;
    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
        {
            throw new BusinessException(
                "Orders:CannotCancelShippedOrder");
        }

        Status = OrderStatus.Cancelled;
    }
}
