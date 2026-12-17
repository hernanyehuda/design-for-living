NotificationService notifications =
    new EmailNotificationService();

notifications.Notify(
    "reader@example.com",
    "Your account is ready.");

public interface IMessageSender
{
    void Send(string destination, string message);
}

public class EmailSender : IMessageSender
{
    public void Send(string destination, string message)
    {
        Console.WriteLine(
            $"Email to {destination}: {message}");
    }
}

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

public class SmsSender : IMessageSender
{
    public void Send(string destination, string message)
    {
        Console.WriteLine(
            $"SMS to {destination}: {message}");
    }
}
