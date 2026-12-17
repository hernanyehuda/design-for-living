# Hangfire או Durable Task Scheduler? על כמה דברים שפיתחתי ומיקרוסופט כבר פיתחה לפניי

[למאמר המקורי בבלוג](https://hernan-yehuda.net/hangfire-vs-durable-task-scheduler/) · 2026-12-17

מה קורה אם החיוב כבר נרשם והשרת נופל לפני שהתקבל אישור? בדוגמה המקומית מתחילים עם קרדיט אחד, מאבדים את התשובה לאחר החיוב הראשון ומנסים שוב עם אותו מזהה פעולה.

### הרצה מקומית

מתוך תיקיית המאמר עם ‎.NET 11 SDK‎. בהרצה הראשונה נדרשת גישה ל-NuGet לשחזור התלות ב-Microsoft.DurableTask.Abstractions.

```sh
dotnet run --project demo
```

[קוד ההדגמה והבדיקות](demo/Program.cs) · [ה-Orchestrator מהמאמר](demo/RunCalculation.cs) · [אינדקס המאמרים](../../README.md)

| תרחיש | קריאות לשריון | קריאות לחישוב | ניסיונות חיוב | חיובים בפועל |
|---|---:|---:|---:|---:|
| הרצה חוזרת של המתודה כולה | 2 | 2 | 2 | 1 |
| שימוש בתוצאות שכבר נרשמו | 1 | 1 | 2 | 1 |

בשני התרחישים אבד האישור על החיוב. זיהוי הפעולה שכבר בוצעה הוא שמונע את החיוב הנוסף. הבדיקות מדגימות גם שחרור חוזר של שריון, ניסיון לשחרר חיוב שכבר הושלם ותחרות בין 100 בקשות על קרדיט אחד.

הפרויקט מקמפל את ה-Orchestrator מול ה-SDK. ההרצה מדמה את שני התרחישים בזיכרון בתוך תהליך אחד. אין צורך בחשבון Azure, בשרת Hangfire או ב-SQL Server. להפעלת ה-Orchestrator עצמו נדרשים Worker, רישום ומימוש של ה-Activities וחיבור ל-Scheduler. במערכת מבוזרת יש לשמור את מצב הפעולה באופן עמיד ולבצע את השינויים באופן אטומי. ה-lock המקומי בדוגמה מגן רק בתוך התהליך.

## הקטעים לפי סדר הופעתם במאמר

הקטעים כוללים חלופות, שלבי ביניים ותרשים. את הדוגמה האחרונה, שמשחררת שריון אחרי כשל לא ודאי, הבאתי כדי להדגים טעות.

### 1. המחשבון

```csharp
public async Task<decimal> CalculateAsync(
    Guid tenantId,
    decimal amount,
    DateOnly from,
    DateOnly to)
{
    if (await GetBalanceAsync(tenantId) < 1)
        throw new InsufficientCreditsException();

    var result = CalculateIndexation(amount, from, to);

    await ConsumeCreditsAsync(tenantId, 1);

    return result;
}
```

### 2. המחשבון

```csharp
await ConsumeCreditsAsync(tenantId, 1);
```

### 3. קצת סדר בפעולות

```csharp
public async Task ProcessCalculationAsync(
    CalculationRequest request)
{
    await ReserveCreditAsync(request);

    await CalculateAndSaveAsync(request);

    await CommitChargeAsync(request);
}
```

### 4. בשביל זה יש לנו Hangfire

```csharp
BackgroundJob.Enqueue<CalculationService>(
    x => x.ProcessCalculationAsync(request));
```

### 5. בשביל זה יש לנו Hangfire

```csharp
[AutomaticRetry(Attempts = 3)]
public async Task ProcessCalculationAsync(
    CalculationRequest request)
{
    await ReserveCreditAsync(request);

    await CalculateAndSaveAsync(request);

    await CommitChargeAsync(request);
}
```

### 6. בשביל זה יש לנו Hangfire

```csharp
public enum CalculationStatus
{
    Pending,
    CreditReserved,
    Calculated,
    Completed,
    RecoveryRequired,
    Cancelled
}
```

### 7. בשביל זה יש לנו Hangfire

```csharp
if (request.Status == CalculationStatus.Pending)
{
    await ReserveCreditAsync(request);

    await UpdateStatusAsync(
        request, CalculationStatus.CreditReserved);
}

if (request.Status == CalculationStatus.CreditReserved)
{
    await CalculateAndSaveAsync(request);

    await UpdateStatusAsync(
        request, CalculationStatus.Calculated);
}

if (request.Status == CalculationStatus.Calculated)
{
    await CommitChargeAsync(request);

    await UpdateStatusAsync(
        request, CalculationStatus.Completed);
}
```

### 8. Durable Task

```csharp
public record CalculationKey(
    Guid TenantId,
    Guid OperationId);
```

### 9. Durable Task

```csharp
public enum Outcome
{
    Completed,
    InsufficientCredit,
    IndexUnavailable
}
```

### 10. Durable Task

```csharp
public class RunCalculation :
    TaskOrchestrator<CalculationKey, Outcome>
{
    public override async Task<Outcome> RunAsync(
        TaskOrchestrationContext context,
        CalculationKey key)
    {
        var retry = TaskOptions.FromRetryPolicy(
            new RetryPolicy(
                maxNumberOfAttempts: 3,
                firstRetryInterval: TimeSpan.FromSeconds(5)));

        bool reserved = await context.CallActivityAsync<bool>(
            "ReserveCredit", key, retry);

        if (!reserved)
            return Outcome.InsufficientCredit;

        bool calculated = await context.CallActivityAsync<bool>(
            "CalculateAndSave", key, retry);

        if (!calculated)
        {
            await context.CallActivityAsync(
                "ReleaseCredit", key, retry);

            return Outcome.IndexUnavailable;
        }

        await context.CallActivityAsync(
            "CommitCharge", key, retry);

        return Outcome.Completed;
    }
}
```

### 11. מה קורה אחרי ה-await?

```csharp
bool reserved = await context.CallActivityAsync<bool>(
    "ReserveCredit", key, retry);
```

### 12. מה קורה אחרי ה-await?

```csharp
bool calculated = await context.CallActivityAsync<bool>(
    "CalculateAndSave", key, retry);
```

### 13. ואיפה נכנס לתמונה ה-Durable Task Scheduler?

```text
               Azure
      ┌───────────────────────┐
      │ Durable Task Scheduler│
      │                       │
      │  State & History      │
      │  Queues & Timers      │
      └───────────┬───────────┘
                  │
                 gRPC
                  │
         ┌────────┴────────┐
         │                 │
    ┌────┴────┐       ┌────┴────┐
    │ Worker 1│       │ Worker 2│
    └────┬────┘       └────┬────┘
         │                 │
         └────────┬────────┘
                  │
             SQL Server
```

### 14. מה בכל זאת מגיע ל-Azure?

```csharp
public record CalculationRequest(
    decimal Amount,
    DateOnly From,
    DateOnly To);
```

### 15. מה בכל זאת מגיע ל-Azure?

```csharp
decimal result = await context.CallActivityAsync<decimal>(
    "Calculate", request);
```

### 16. ומה אם המשתמש לחץ פעמיים?

```csharp
string instanceId =
    $"calculation-{tenantId}-{operationId}";
```

### 17. על חיובים כפולים ו-Idempotency

```sql
CREATE UNIQUE INDEX UX_CreditConsumption_Operation
ON CreditConsumption (TenantId, OperationId);
```

### 18. ומה יהיה עם הקרדיט ששוריין?

```csharp
if (!calculated)
{
    await context.CallActivityAsync(
        "ReleaseCredit", key, retry);

    return Outcome.IndexUnavailable;
}
```

### 19. ומה יהיה עם הקרדיט ששוריין? (דוגמה שגויה בכוונה)

```csharp
try
{
    await context.CallActivityAsync(
        "CommitCharge", key, retry);
}
catch (TaskFailedException)
{
    await context.CallActivityAsync(
        "ReleaseCredit", key, retry);
}
```
