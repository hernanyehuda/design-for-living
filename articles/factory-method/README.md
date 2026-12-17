# תבנית Factory Method

[למאמר המקורי בבלוג](https://hernan-yehuda.net/factory-method/) · 2026-11-16

עקבו אחר בחירת השולח ב-Factory Method. הודעת הדוא״ל מודפסת למסך בלבד.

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
var sender = new EmailSender();
```

### 02 · מערכת לשליחת הודעות

```csharp
public interface IMessageSender
{
    void Send(string destination, string message);
}
```

### 03 · מערכת לשליחת הודעות

```csharp
public class EmailSender : IMessageSender
{
    public void Send(string destination, string message)
    {
        Console.WriteLine(
            $"Email to {destination}: {message}");
    }
}
```

### 04 · מערכת לשליחת הודעות

```csharp
public class NotificationService
{
    public void Notify(string destination, string message)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException(
                "Destination is required.",
                nameof(destination));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException(
                "Message is required.",
                nameof(message));
        }

        IMessageSender sender = new EmailSender();

        sender.Send(destination, message.Trim());
    }
}
```

### 05 · מוסיפים SMS

```csharp
public class SmsSender : IMessageSender
{
    public void Send(string destination, string message)
    {
        Console.WriteLine(
            $"SMS to {destination}: {message}");
    }
}
```

### 06 · מוסיפים SMS

```csharp
public enum NotificationChannel
{
    Email,
    Sms
}

public static class MessageSenderFactory
{
    public static IMessageSender Create(
        NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Email => new EmailSender(),
            NotificationChannel.Sms => new SmsSender(),

            _ => throw new ArgumentOutOfRangeException(
                nameof(channel))
        };
    }
}
```

### 07 · מוסיפים SMS

```csharp
IMessageSender sender =
    MessageSenderFactory.Create(channel);

sender.Send(destination, message.Trim());
```

### 08 · נקודת הרחבה בתוך תהליך קיים

```csharp
public abstract class NotificationService
{
    public void Notify(string destination, string message)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException(
                "Destination is required.",
                nameof(destination));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException(
                "Message is required.",
                nameof(message));
        }

        IMessageSender sender = CreateSender();

        sender.Send(destination, message.Trim());
    }

    protected abstract IMessageSender CreateSender();
}
```

### 09 · נקודת הרחבה בתוך תהליך קיים

```csharp
public class EmailNotificationService : NotificationService
{
    protected override IMessageSender CreateSender()
    {
        return new EmailSender();
    }
}

public class SmsNotificationService : NotificationService
{
    protected override IMessageSender CreateSender()
    {
        return new SmsSender();
    }
}
```

### 10 · נקודת הרחבה בתוך תהליך קיים

```csharp
NotificationService notifications =
    new EmailNotificationService();

notifications.Notify(
    "reader@example.com",
    "Your account is ready.");
```

### 11 · נקודת הרחבה בתוך תהליך קיים

```csharp
NotificationService notifications =
    new SmsNotificationService();

notifications.Notify(
    "+12025550123",
    "Your account is ready.");
```

### 12 · מוסיפים ערוץ נוסף

```csharp
public class PushSender : IMessageSender
{
    public void Send(string destination, string message)
    {
        Console.WriteLine(
            $"Push to {destination}: {message}");
    }
}
```

### 13 · מוסיפים ערוץ נוסף

```csharp
public class PushNotificationService : NotificationService
{
    protected override IMessageSender CreateSender()
    {
        return new PushSender();
    }
}
```

### 14 · ואפשר גם בלי הירושה הזו

```csharp
public class NotificationService
{
    private readonly IMessageSender _sender;

    public NotificationService(IMessageSender sender)
    {
        _sender = sender;
    }

    public void Notify(string destination, string message)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException(
                "Destination is required.",
                nameof(destination));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException(
                "Message is required.",
                nameof(message));
        }

        _sender.Send(destination, message.Trim());
    }
}
```

### 15 · ואפשר גם בלי הירושה הזו

```csharp
var notifications =
    new NotificationService(new EmailSender());

notifications.Notify(
    "reader@example.com",
    "Your account is ready.");
```
