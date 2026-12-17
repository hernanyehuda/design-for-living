// One bucket with a simulated monotonic clock (seconds).
const double capacity = 3, refillRate = 0.5;
double tokens = capacity;
int lastUpdated = 0;
foreach (int now in new[] { 0, 0, 0, 0, 1, 2, 20 })
{
    tokens = Math.Min(capacity, tokens + (now - lastUpdated) * refillRate);
    lastUpdated = now;
    bool allowed = tokens >= 1;
    if (allowed) tokens--;
    Console.WriteLine($"t={now}s  allowed={allowed}  remaining={tokens}");
}
