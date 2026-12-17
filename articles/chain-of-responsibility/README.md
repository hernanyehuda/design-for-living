# תבנית Chain of Responsibility

[למאמר המקורי בבלוג](https://hernan-yehuda.net/chain-of-responsibility/) · 2026-12-11

העבירו ארבע בקשות הוצאה בשרשרת המאשרים ובדקו מה קורה כשאין מי שמוסמך לאשר.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · הבקשה והמטפלים

```csharp
public record ExpenseRequest(int Id, decimal Amount);
```

### 02 · הבקשה והמטפלים

```csharp
public enum ApprovalStatus
{
    Approved,
    Unhandled
}

public record ApprovalResult(
    ApprovalStatus Status,
    string? ApprovedBy = null);
```

### 03 · הבקשה והמטפלים

```csharp
public interface IExpenseHandler
{
    ApprovalResult Handle(ExpenseRequest request);
}
```

### 04 · החוליה בשרשרת

```csharp
public sealed class ExpenseApprover : IExpenseHandler
{
    private readonly string _name;
    private readonly decimal _limit;
    private readonly IExpenseHandler? _next;

    public ExpenseApprover(
        string name,
        decimal limit,
        IExpenseHandler? next = null)
    {
        _name = name;
        _limit = limit;
        _next = next;
    }

    public ApprovalResult Handle(ExpenseRequest request)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Amount),
                "Amount must be positive.");
        }

        if (request.Amount <= _limit)
        {
            return new ApprovalResult(
                ApprovalStatus.Approved,
                _name);
        }

        if (_next is not null)
        {
            return _next.Handle(request);
        }

        return new ApprovalResult(ApprovalStatus.Unhandled);
    }
}
```

### 05 · נחבר את השרשרת

```csharp
IExpenseHandler director =
    new ExpenseApprover("Director", 20_000m);

IExpenseHandler departmentManager =
    new ExpenseApprover("Department Manager", 5_000m, director);

IExpenseHandler approvalChain =
    new ExpenseApprover("Team Lead", 1_000m, departmentManager);
```

### 06 · נחבר את השרשרת

```csharp
var requests = new[]
{
    new ExpenseRequest(1, 800m),
    new ExpenseRequest(2, 3_200m),
    new ExpenseRequest(3, 12_000m),
    new ExpenseRequest(4, 25_000m)
};

foreach (var request in requests)
{
    ApprovalResult result = approvalChain.Handle(request);

    Console.WriteLine(
        $"{request.Id}: {result.Status}, " +
        $"{result.ApprovedBy ?? "No approver"}");
}
```

### 07 · נחבר את השרשרת

```text
1: Approved, Team Lead
2: Approved, Department Manager
3: Approved, Director
4: Unhandled, No approver
```

### 08 · הקשר ל-Middleware

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("Before");

    await next(context);

    Console.WriteLine("After");
});
```
