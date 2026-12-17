# ניהול משימות ותזמון עם Hangfire

[למאמר המקורי בבלוג](https://hernan-yehuda.net/hangfire-background-jobs/) · 2026-11-15

הריצו את גוף משימת הדוח עם מחולל מדומה. התזמון, השרת ומסד הנתונים של Hangfire מופיעים בקטעי המאמר בלבד.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · נתחיל מקריאה למתודה

```csharp
await reportGenerator.GenerateAndStoreAsync(reportId);
```

### 02 · נתחיל מקריאה למתודה

```csharp
_ = Task.Run(
    () => reportGenerator.GenerateAndStoreAsync(reportId));
```

### 03 · לשמור את הבקשה לבצע

```csharp
var jobId = backgroundJobs.Enqueue<ReportJob>(
    job => job.RunAsync(reportId));
```

### 04 · קצת קוד

```bash
dotnet add package Hangfire.AspNetCore
dotnet add package Hangfire.SqlServer
dotnet add package Microsoft.Data.SqlClient
```

### 05 · קצת קוד

```csharp
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("Hangfire")
    ?? throw new InvalidOperationException(
        "Missing Hangfire connection string.");

builder.Services.AddHangfire(configuration => configuration
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<ReportJob>();

// Register the application's IReportGenerator implementation.

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard();
}

app.Run();
```

### 06 · קצת קוד

```csharp
public class ReportJob
{
    private readonly IReportGenerator _reportGenerator;

    public ReportJob(IReportGenerator reportGenerator)
    {
        _reportGenerator = reportGenerator;
    }

    public async Task RunAsync(Guid reportId)
    {
        await _reportGenerator.GenerateAndStoreAsync(reportId);
    }
}
```

### 07 · ניסיון נוסף

```csharp
[AutomaticRetry(Attempts = 3)]
public async Task RunAsync(Guid reportId)
{
    await _reportGenerator.GenerateAndStoreAsync(reportId);
}
```

### 08 · תזמון למועד עתידי ומשימות מחזוריות

```csharp
backgroundJobs.Schedule<ReportJob>(
    job => job.RunAsync(reportId),
    TimeSpan.FromHours(1));
```

### 09 · תזמון למועד עתידי ומשימות מחזוריות

```csharp
var scheduledAt = new DateTimeOffset(
    2026, 12, 1, 9, 0, 0,
    TimeSpan.FromHours(2));

backgroundJobs.Schedule<ReportJob>(
    job => job.RunAsync(reportId),
    scheduledAt);
```

### 10 · תזמון למועד עתידי ומשימות מחזוריות

```csharp
var israelTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById("Asia/Jerusalem");

RecurringJob.AddOrUpdate<ReportCleanupJob>(
    "weekly-report-cleanup",
    job => job.RunAsync(),
    "0 8 * * 1",
    new RecurringJobOptions
    {
        TimeZone = israelTimeZone
    });
```
