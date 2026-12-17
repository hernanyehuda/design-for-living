# תבנית Repository: מה אנחנו באמת מפרידים מהקוד?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/repository-pattern/) · 2026-10-21

בטלו הזמנה דרך Repository בזיכרון ועקבו אחרי מספר השמירות. אין חיבור ל-EF Core.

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
GetByIdAsync(...)
GetAllAsync(...)
Add(...)
Update(...)
Delete(...)
```

### 02 · נתחיל בלי Repository

```csharp
public void Cancel()
{
    if (Status == OrderStatus.Shipped)
    {
        throw new InvalidOperationException(
            "A shipped order cannot be cancelled.");
    }

    Status = OrderStatus.Cancelled;
}
```

### 03 · נתחיל בלי Repository

```csharp
public async Task CancelOrderAsync(
    Guid orderId,
    CancellationToken cancellationToken = default)
{
    var order = await _db.Orders.SingleOrDefaultAsync(
        order => order.Id == orderId,
        cancellationToken);

    if (order is null)
    {
        throw new KeyNotFoundException("Order not found.");
    }

    order.Cancel();

    await _db.SaveChangesAsync(cancellationToken);
}
```

### 04 · אוסף של אובייקטים, לא אוסף של פקודות SQL

```csharp
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    void Add(Order order);
}
```

### 05 · אוסף של אובייקטים, לא אוסף של פקודות SQL

```csharp
public sealed class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public EfOrderRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Order?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _db.Orders.SingleOrDefaultAsync(
            order => order.Id == id,
            cancellationToken);
    }

    public void Add(Order order)
    {
        _db.Orders.Add(order);
    }
}
```

### 06 · ומי שומר?

```csharp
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
```

### 07 · המקום שבו ההפרדה מתחילה להיות שימושית

```csharp
public Task<Order?> GetWithItemsAsync(
    Guid id,
    CancellationToken cancellationToken = default)
{
    return _db.Orders
        .Include(order => order.Items)
        .SingleOrDefaultAsync(
            order => order.Id == id,
            cancellationToken);
}
```

### 08 · הפיתוי של Repository גנרי

```csharp
public interface IRepository<T>
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<T>> GetAllAsync();
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
```

### 09 · הגבול יוצא החוצה עם IQueryable

```csharp
public IQueryable<Order> Query()
{
    return _db.Orders;
}
```

### 10 · הגבול יוצא החוצה עם IQueryable

```csharp
var orders = await _orders.Query()
    .Where(order => order.CustomerId == customerId)
    .OrderByDescending(order => order.CreatedAt)
    .Take(20)
    .ToListAsync(cancellationToken);
```

### 11 · הגבול יוצא החוצה עם IQueryable

```csharp
Task<IReadOnlyList<Order>> GetRecentForCustomerAsync(
    Guid customerId,
    int limit,
    CancellationToken cancellationToken = default);
```
