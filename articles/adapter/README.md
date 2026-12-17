# תבנית Adapter

[למאמר המקורי בבלוג](https://hernan-yehuda.net/adapter/) · 2026-11-28

שלחו תזכורת דרך Adapter לספק SMS מדומה. שום הודעה לא נשלחת בפועל.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · דוגמה

```csharp
public interface ISmsSender
{
    Task SendAsync(string phoneNumber, string text);
}
```

### 02 · דוגמה

```csharp
public sealed class AppointmentReminder
{
    private readonly ISmsSender _smsSender;

    public AppointmentReminder(ISmsSender smsSender)
    {
        _smsSender = smsSender;
    }

    public Task SendAsync(
        string phoneNumber,
        DateTime appointmentTime)
    {
        string text =
            $"תזכורת לתור שלך בתאריך {appointmentTime:dd/MM/yyyy HH:mm}";

        return _smsSender.SendAsync(phoneNumber, text);
    }
}
```

### 03 · דוגמה

```csharp
public sealed class GatewayRequest
{
    public string Destination { get; init; } = "";
    public string Content { get; init; } = "";
}

public sealed class GatewayResponse
{
    public bool Accepted { get; init; }
    public string? Error { get; init; }
}

public sealed class SmsGatewayClient
{
    public Task<GatewayResponse> SubmitAsync(
        GatewayRequest request)
    {
        // הדמיה בלבד. בספרייה אמיתית תתבצע כאן פנייה לספק.
        return Task.FromResult(new GatewayResponse
        {
            Accepted = true
        });
    }
}
```

### 04 · דוגמה

```csharp
var gateway = new SmsGatewayClient();

var reminder = new AppointmentReminder(gateway);
```

### 05 · נכתוב Adapter

```csharp
public sealed class SmsGatewayAdapter : ISmsSender
{
    private readonly SmsGatewayClient _client;

    public SmsGatewayAdapter(SmsGatewayClient client)
    {
        _client = client;
    }

    public async Task SendAsync(
        string phoneNumber,
        string text)
    {
        var request = new GatewayRequest
        {
            Destination = phoneNumber,
            Content = text
        };

        GatewayResponse response =
            await _client.SubmitAsync(request);

        if (!response.Accepted)
        {
            throw new InvalidOperationException(
                $"SMS request was rejected: {response.Error}");
        }
    }
}
```

### 06 · נכתוב Adapter

```csharp
var gateway = new SmsGatewayClient();

ISmsSender sender = new SmsGatewayAdapter(gateway);

var reminder = new AppointmentReminder(sender);

await reminder.SendAsync(
    "+12025550123",
    new DateTime(2026, 12, 1, 10, 30, 0));
```

### 07 · לא מספיק שהקוד מתקמפל

```csharp
if (!response.Accepted)
{
    throw new InvalidOperationException(
        $"SMS request was rejected: {response.Error}");
}
```

### 08 · החלפת ספק ו-DI

```csharp
services.AddTransient<SmsGatewayClient>();
services.AddTransient<ISmsSender, SmsGatewayAdapter>();
services.AddTransient<AppointmentReminder>();
```
