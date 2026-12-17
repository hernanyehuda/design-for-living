using System.Text.Json;

var sample = """
{
  "specversion": "1.0",
  "id": "request-123:input",
  "source": "chat-service",
  "type": "app.usage",
  "subject": "customer-42",
  "time": "2026-11-08T10:15:00Z",
  "data": {
    "addon": "chat",
    "credit_type": "input_tokens",
    "amount": "2000"
  }
}
""";
using var doc = JsonDocument.Parse(sample);
var usage = doc.RootElement;
var amount = int.Parse(usage.GetProperty("data").GetProperty("amount").GetString()!);
int balance = 10_000;
var processed = new HashSet<(string Source, string Id)>();
for (int delivery = 1; delivery <= 2; delivery++)
{
    var key = (usage.GetProperty("source").GetString()!, usage.GetProperty("id").GetString()!);
    if (processed.Add(key)) balance -= amount;
    Console.WriteLine($"Delivery {delivery}: {balance} tokens remaining");
}
