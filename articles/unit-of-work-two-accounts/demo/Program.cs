// Stage both changes before publishing a single immutable snapshot.
var accounts = new Ledger(100m, 20m);
foreach (decimal amount in new[] { 25m, 90m })
{
    try { accounts = accounts.Transfer(amount); }
    catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
    Console.WriteLine(accounts);
}

record Ledger(decimal Source, decimal Target)
{
    public Ledger Transfer(decimal amount)
    {
        if (amount <= 0 || amount > Source)
            throw new InvalidOperationException("Transfer rejected. Balances unchanged.");
        return new Ledger(Source - amount, Target + amount);
    }
}
