# הכסף ירד מחשבון אחד. מה עם החשבון השני? להכיר את Unit of Work

[למאמר המקורי בבלוג](https://hernan-yehuda.net/unit-of-work-two-accounts/) · 2026-10-18

נסו העברה תקינה והעברה שנכשלת. ההדגמה מחליפה תמונת מצב בזיכרון להמחשת הכלל העסקי. היא אינה מדמה את הבידוד של מסד הנתונים.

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
sourceAccount.Withdraw(amount);
targetAccount.Deposit(amount);
```

### 02

```csharp
sourceAccount.Withdraw(amount);
await accountRepository.SaveAsync(sourceAccount);

targetAccount.Deposit(amount);
await accountRepository.SaveAsync(targetAccount);
```

### 03 · מי מחליט מתי שומרים?

```csharp
var transfer = new Transfer(
    sourceAccount.Id,
    targetAccount.Id,
    amount);

await transferRepository.SaveAsync(transfer);
```

### 04 · יחידת עבודה משותפת

```csharp
var sourceAccount = await accountRepository.GetAsync(sourceId);
var targetAccount = await accountRepository.GetAsync(targetId);

sourceAccount.Withdraw(amount);
targetAccount.Deposit(amount);

transferRepository.Add(
    new Transfer(sourceId, targetId, amount));

await unitOfWork.SaveChangesAsync();
```

### 05 · יכול להיות שאתם כבר משתמשים בתבנית

```csharp
var account = await db.Accounts.SingleAsync(
    account => account.Id == accountId);

account.ChangeDisplayName(newName);

await db.SaveChangesAsync();
```

### 06 · יכול להיות שאתם כבר משתמשים בתבנית

```csharp
public async Task TransferAsync(
    Guid sourceId,
    Guid targetId,
    decimal amount,
    CancellationToken cancellationToken = default)
{
    if (amount <= 0)
        throw new ArgumentOutOfRangeException(nameof(amount));

    if (sourceId == targetId)
        throw new ArgumentException(
            "Source and target accounts must be different.");

    var sourceAccount = await _db.Accounts.SingleAsync(
        account => account.Id == sourceId,
        cancellationToken);

    var targetAccount = await _db.Accounts.SingleAsync(
        account => account.Id == targetId,
        cancellationToken);

    sourceAccount.Withdraw(amount);
    targetAccount.Deposit(amount);

    _db.Transfers.Add(
        new Transfer(sourceId, targetId, amount));

    await _db.SaveChangesAsync(cancellationToken);
}
```

### 07 · האם צריך לכתוב ממשק משלנו?

```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
```

### 08 · הגבול של יחידת העבודה

```csharp
await _db.SaveChangesAsync();

// More changes...

await _db.SaveChangesAsync();
```
