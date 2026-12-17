// A local failure simulation. No storage, network calls or scheduler.
var tenant = Guid.NewGuid();
var key = new CalculationKey(tenant, Guid.NewGuid());

void Check(bool condition, string scenario)
{
    if (!condition) throw new InvalidOperationException(scenario);
    Console.WriteLine($"PASS  {scenario}");
}

foreach (bool replay in new[] { false, true })
{
    var ledger = new Ledger(1);
    int reserves = 0, calculations = 0, commits = 0;
    bool reservationRecorded = false, calculationRecorded = false;

    void Run()
    {
        if (!replay || !reservationRecorded)
        {
            reserves++;
            if (!ledger.Reserve(key)) throw new InvalidOperationException();
            reservationRecorded = true;
        }
        if (!replay || !calculationRecorded)
        {
            calculations++;
            // Sample index values, unrelated to any actual financial data.
            ledger.SaveResult(key, 100m * 105m / 100m);
            calculationRecorded = true;
        }
        commits++;
        ledger.Commit(key);
        if (commits == 1)
            throw new TimeoutException("Lost acknowledgement after commit");
    }

    try { Run(); }
    catch (TimeoutException) { Run(); }
    var mode = replay ? "Reuse recorded results" : "Retry entire method";
    Check(reserves == (replay ? 1 : 2) && calculations == reserves &&
          commits == 2 && ledger.Charges == 1 && ledger.Available == 0 &&
          ledger.Result(key) == 105m,
          $"{mode}: reserve={reserves}, calculate={calculations}, commit={commits}, charges={ledger.Charges}");
    Check(!ledger.Release(key), "A committed charge cannot be released as a reservation");
}

var cancelled = new Ledger(1);
Check(cancelled.Reserve(key) && cancelled.Release(key) && cancelled.Release(key)
      && cancelled.Available == 1 && cancelled.Charges == 0,
      "A missing index releases one credit even on repeated compensation");

var shared = new Ledger(1);
int winners = 0;
Parallel.For(0, 100, _ =>
{
    if (shared.Reserve(new CalculationKey(tenant, Guid.NewGuid())))
        Interlocked.Increment(ref winners);
});
Check(winners == 1 && shared.Available == 0, "100 requests competing for the last credit");

// Each Ledger models one tenant. The lock protects this process only.
// Production needs durable storage, atomic transitions and a unique operation key.
sealed class Ledger(int credits)
{
    enum State { Reserved, Committed, Released }
    readonly object gate = new();
    readonly Dictionary<CalculationKey, State> states = new();
    readonly Dictionary<CalculationKey, decimal> results = new();
    public int Available { get; private set; } = credits;
    public int Charges { get; private set; }

    public bool Reserve(CalculationKey key)
    {
        lock (gate)
        {
            if (states.TryGetValue(key, out var state)) return state != State.Released;
            if (Available == 0) return false;
            Available--;
            states.Add(key, State.Reserved);
            return true;
        }
    }

    public void SaveResult(CalculationKey key, decimal value)
    {
        lock (gate)
        {
            if (states[key] == State.Released) throw new InvalidOperationException();
            results.TryAdd(key, value);
        }
    }

    public decimal Result(CalculationKey key)
    {
        lock (gate) return results[key];
    }

    public void Commit(CalculationKey key)
    {
        lock (gate)
        {
            if (states[key] == State.Committed) return;
            if (states[key] != State.Reserved || !results.ContainsKey(key))
                throw new InvalidOperationException();
            states[key] = State.Committed;
            Charges++;
        }
    }

    public bool Release(CalculationKey key)
    {
        lock (gate)
        {
            if (states[key] == State.Committed) return false;
            if (states[key] == State.Released) return true;
            states[key] = State.Released;
            Available++;
            return true;
        }
    }
}
