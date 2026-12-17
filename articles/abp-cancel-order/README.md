# להכיר את ABP דרך פעולה אחת: ביטול הזמנה

[למאמר המקורי בבלוג](https://hernan-yehuda.net/abp-cancel-order/) · 2026-10-14

נסו לבטל הזמנה חדשה והזמנה שנשלחה. זהו תרגיל בחוק העסקי עם חריגה מקומית, ללא התקנה של ABP.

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
order.Status = OrderStatus.Cancelled;
```

### 02 · איך נראה פרויקט כזה בפועל?

```bash
dotnet tool install -g Volo.Abp.Studio.Cli
```

### 03 · איך נראה פרויקט כזה בפועל?

```bash
abp new Acme.Orders -t app -u mvc -d ef --theme leptonx-lite
```

### 04 · איך נראה פרויקט כזה בפועל?

```text
Acme.Orders
├── src
│   ├── Acme.Orders.Domain.Shared
│   ├── Acme.Orders.Domain
│   ├── Acme.Orders.Application.Contracts
│   ├── Acme.Orders.Application
│   ├── Acme.Orders.EntityFrameworkCore
│   ├── Acme.Orders.HttpApi
│   ├── Acme.Orders.Web
│   └── Acme.Orders.DbMigrator
└── test
    └── ...
```

### 05 · המשתמש לחץ על ביטול. לאן הבקשה נשלחת?

```csharp
[HttpPost("{id}/cancel")]
public async Task CancelAsync(Guid id)
{
    await _orderAppService.CancelAsync(id);
}
```

### 06 · המשתמש לחץ על ביטול. לאן הבקשה נשלחת?

```text
POST /api/app/order/{id}/cancel
```

### 07 · עכשיו צריך מישהו שינהל את הפעולה

```csharp
public class OrderAppService : ApplicationService
{
    private readonly IRepository<Order, Guid> _orders;

    public OrderAppService(
        IRepository<Order, Guid> orders)
    {
        _orders = orders;
    }

    [Authorize(OrdersPermissions.Cancel)]
    public virtual async Task CancelAsync(Guid id)
    {
        var order = await _orders.GetAsync(id);

        order.Cancel();

        await _orders.UpdateAsync(order);
    }
}
```

### 08 · לפני הביטול: האם מותר למשתמש לבצע אותו?

```csharp
[Authorize(OrdersPermissions.Cancel)]
```

### 09 · הוא מנהל. אבל מנהל של איזה ארגון?

```csharp
var order = await _orders.GetAsync(id);
```

### 10 · הגענו להזמנה. האם בכלל אפשר לבטל אותה?

```csharp
public void Cancel()
{
    if (Status == OrderStatus.Shipped)
    {
        throw new BusinessException(
            "Orders:CannotCancelShippedOrder");
    }

    Status = OrderStatus.Cancelled;
}
```

### 11 · הביטול מותר. עכשיו צריך לשמור אותו

```csharp
await _orders.UpdateAsync(order);
```

### 12 · נחזור לשלוש השורות שלנו

```csharp
var order = await _orders.GetAsync(id);

order.Cancel();

await _orders.UpdateAsync(order);
```
