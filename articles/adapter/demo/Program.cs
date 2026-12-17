var gateway = new SmsGatewayClient();

ISmsSender sender = new SmsGatewayAdapter(gateway);

var reminder = new AppointmentReminder(sender);

await reminder.SendAsync(
    "+12025550123",
    new DateTime(2026, 12, 1, 10, 30, 0));

Console.WriteLine("Simulated SMS accepted.");

public interface ISmsSender
{
    Task SendAsync(string phoneNumber, string text);
}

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
