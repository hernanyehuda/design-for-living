// Sequential retries only. A real service needs atomic, durable storage.
var request = new ChargePaymentRequest(Guid.NewGuid(), 100m, "ILS", Guid.NewGuid().ToString());
var charges = new Dictionary<string, ChargePaymentRequest>();
foreach (var retry in new[] { request, request with { }, request with { Amount = 101m } })
{
    if (charges.TryAdd(retry.IdempotencyKey, retry))
        Console.WriteLine("Charge recorded");
    else if (charges[retry.IdempotencyKey] == retry)
        Console.WriteLine("Same request, returning previous result");
    else
        Console.WriteLine("Different amount with the same key, rejected");
}

public record ChargePaymentRequest(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string IdempotencyKey);
