# ההזמנה נשמרה, התשלום נתקע: איך מטפלים בתהליך שחוצה כמה מיקרוסרוויסים?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/order-saved-payment-stuck/) · 2026-09-23

דמו שלושה ניסיונות חיוב עם אותו מפתח. ההדגמה סדרתית בזיכרון, ללא ספק סליקה וללא הבטחת אטומיות בין שרתים.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · שלוש קריאות שלא חולקות טרנזקציה

```csharp
await orderService.CreateAsync(order);
await inventoryService.ReserveAsync(order);
await paymentService.ChargeAsync(order);
```

### 02 · לנסות שוב, בלי לחייב שוב

```csharp
public record ChargePaymentRequest(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string IdempotencyKey);
```

### 03 · לנסות שוב, בלי לחייב שוב

```csharp
var request = new ChargePaymentRequest(
    order.Id,
    order.Total,
    order.Currency,
    paymentOperation.Id.ToString());
```

### 04 · לנסות שוב, בלי לחייב שוב

```csharp
modelBuilder.Entity<PaymentOperation>()
    .HasIndex(x => x.IdempotencyKey)
    .IsUnique();
```

### 05 · לשמור הזמנה ולפרסם אירוע בלי לאבד אותו

```csharp
db.Orders.Add(order);
await db.SaveChangesAsync();

await messageBus.PublishAsync(
    new OrderCreated(order.Id));
```

### 06 · לשמור הזמנה ולפרסם אירוע בלי לאבד אותו

```csharp
await using var transaction =
    await db.Database.BeginTransactionAsync();

db.Orders.Add(order);

db.OutboxMessages.Add(new OutboxMessage
{
    Id = Guid.NewGuid(),
    Type = nameof(OrderCreated),
    Payload = JsonSerializer.Serialize(
        new OrderCreated(order.Id)),
    CreatedAtUtc = DateTime.UtcNow
});

await db.SaveChangesAsync();
await transaction.CommitAsync();
```
