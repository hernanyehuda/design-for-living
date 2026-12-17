var store = new MemoryStore();
var order = new Order();
store.Add(order);
await new OrderService(store, store).CancelOrderAsync(order.Id);
Console.WriteLine($"{order.Status}, saves: {store.Saves}");

sealed class MemoryStore : IOrderRepository, IUnitOfWork
{
    private readonly Dictionary<Guid, Order> orders = new();
    public int Saves { get; private set; }
    public void Add(Order order) => orders.Add(order.Id, order);
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(orders.GetValueOrDefault(id));
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(++Saves);
}

public enum OrderStatus { New, Shipped, Cancelled }
public class Order
{
    public Guid Id { get; } = Guid.NewGuid();
    public OrderStatus Status { get; private set; }
    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
        {
            throw new InvalidOperationException(
                "A shipped order cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }
}

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    void Add(Order order);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

public sealed class OrderService
{
    private readonly IOrderRepository _orders;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IOrderRepository orders,
        IUnitOfWork unitOfWork)
    {
        _orders = orders;
        _unitOfWork = unitOfWork;
    }

    public async Task CancelOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _orders.GetByIdAsync(
            orderId,
            cancellationToken);

        if (order is null)
        {
            throw new KeyNotFoundException("Order not found.");
        }

        order.Cancel();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
