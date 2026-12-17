var range = new NumberRange(20, 5);

Console.WriteLine(range[0]); // 20
Console.WriteLine(range[1]); // 21
Console.WriteLine(range[2]); // 22

public sealed record NumberRange(int Start, int Count);

public static class NumberRangeExtensions
{
    extension(NumberRange range)
    {
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= range.Count)
                    throw new ArgumentOutOfRangeException(
                        nameof(index));

                return range.Start + index;
            }
        }
    }
}
