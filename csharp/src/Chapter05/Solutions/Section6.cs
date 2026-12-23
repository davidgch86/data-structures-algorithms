namespace Dsa.Chapter05.Solutions;

/// <summary>Section 5.6: when the subproblems repeat.</summary>
public static class Section6
{
    /// <summary>
    /// Fibonacci that remembers every answer it has already
    /// computed.
    /// </summary>
    public static long FibonacciMemo(int n) =>
        FibonacciMemo(n, []);

    private static long FibonacciMemo(
        int n,
        Dictionary<int, long> memo
    )
    {
        if (n < 2)
            return n;
        if (!memo.TryGetValue(n, out long value))
        {
            value =
                FibonacciMemo(n - 1, memo)
                + FibonacciMemo(n - 2, memo);
            memo[n] = value;
        }
        return value;
    }
    /// <summary>
    /// How many times the plain recursive Fibonacci is called
    /// with each argument.
    /// </summary>
    public static Dictionary<int, int> RepeatedSubproblems(
        int n
    )
    {
        var counts = new Dictionary<int, int>();
        Fib(n);
        return counts;

        long Fib(int k)
        {
            counts[k] = counts.GetValueOrDefault(k) + 1;
            return k < 2 ? k : Fib(k - 1) + Fib(k - 2);
        }
    }
}
