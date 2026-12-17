var prices = new Prices();
prices.Compare();

class Prices
{
    public void Compare()
    {
        Console.WriteLine($"Before: {DirtyCode()}, after: {CleanCode()}");
        if (DirtyCode() != CleanCode()) throw new InvalidOperationException();
    }

    private decimal DirtyCode()
    {
       List<decimal> p = new List<decimal>() { 5.50m, 10.48m, 131.21m };
       decimal t = 0;
       foreach (var i in p)
       {
          t += i;
       }
       return t;
    }

    private decimal CleanCode()
    {
       List<decimal> prices = new List<decimal>() { 5.50m, 10.48m, 131.21m };
       decimal total = 0;
       foreach (var price in prices)
       {
          total += price;
       }
       return total;
    }

}
