namespace Dsa.Chapter12;
/// <summary>
/// Radix sort: sort non-negative integers digit by digit,
/// without comparing them.
/// </summary>
public static class Radix
{
    /// <summary>
    /// Least significant digit first, with ten queues. Returns
    /// the number of passes.
    /// </summary>
    public static int RadixSort(int[] items)
    {
        if (items.Any(value => value < 0))
            throw new ArgumentException(
                "RadixSort only sorts non-negative integers."
            );
        int largest = items.DefaultIfEmpty(0).Max();
        int passes = 0;
        for (long place = 1; largest / place > 0; place *= 10)
        {
            var buckets = Enumerable
                .Range(0, 10)
                .Select(_ => new Queue<int>())
                .ToArray();
            foreach (int value in items)
                // queues keep the previous order
                buckets[value / place % 10].Enqueue(value);
            int k = 0;
            foreach (var bucket in buckets)
            {
                while (bucket.Count > 0)
                    items[k++] = bucket.Dequeue();
            }
            passes++;
        }
        return passes;
    }
}
