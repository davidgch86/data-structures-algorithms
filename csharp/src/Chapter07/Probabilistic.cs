using System.Numerics;

namespace Dsa.Chapter07;
/// <summary>
/// Probabilistic algorithms: let chance make some of the
/// decisions.
/// </summary>
public static class Probabilistic
{
    /// <summary>
    /// Numerical: throw random points at a square and count
    /// those inside the circle.
    /// </summary>
    public static double EstimatePi(int samples, Random rng)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(samples, 1);
        int inside = 0;
        for (int i = 0; i < samples; i++)
        {
            // a random point in the unit square
            double x = rng.NextDouble(),
                y = rng.NextDouble();
            // inside the quarter circle
            if (x * x + y * y <= 1)
                inside++;
        }
        return 4.0 * inside / samples;
    }
    /// <summary>
    /// Monte Carlo (Miller-Rabin): false is always right; true
    /// is wrong with tiny probability.
    /// </summary>
    public static bool IsProbablyPrime(
        long n,
        int rounds,
        Random rng
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rounds, 1);
        if (n < 2)
            return false;
        foreach (long p in new long[] { 2, 3, 5, 7 })
        {
            if (n % p == 0)
                return n == p;
        }
        long d = n - 1;
        int s = 0;
        // write n - 1 as d * 2^s with d odd
        while (d % 2 == 0)
        {
            d /= 2;
            s++;
        }
        for (int round = 0; round < rounds; round++)
        {
            long a = rng.NextInt64(2, n - 1);
            var x = BigInteger.ModPow(a, d, n);
            if (x == 1 || x == n - 1)
                continue;
            bool witness = true;
            for (int i = 0; i < s - 1; i++)
            {
                x = x * x % n;
                if (x == n - 1)
                {
                    witness = false;
                    break;
                }
            }
            if (witness)
                // a is a witness: n is surely composite
                return false;
        }
        // no witness found: n is probably prime
        return true;
    }
    /// <summary>
    /// Las Vegas: place each queen in a random safe column;
    /// report failure if stuck.
    /// </summary>
    public static List<int>? QueensLasVegas(int n, Random rng)
    {
        var columns = new List<int>();
        for (int row = 0; row < n; row++)
        {
            var safe = Enumerable
                .Range(0, n)
                .Where(col =>
                    columns
                        .Select(
                            (c, r) =>
                                col != c
                                && Math.Abs(col - c) != row - r
                        )
                        .All(ok => ok)
                )
                .ToList();
            if (safe.Count == 0)
                // stuck: admit failure, never a wrong answer
                return null;
            columns.Add(safe[rng.Next(safe.Count)]);
        }
        return columns;
    }
    /// <summary>
    /// Repeat the Las Vegas attempt until it succeeds; also
    /// return how many attempts it took.
    /// </summary>
    public static (
        List<int> Solution,
        int Attempts
    ) SolveQueens(int n, Random rng)
    {
        if (n < 1 || n is 2 or 3)
            throw new ArgumentException(
                $"No solution for {n} queens."
            );
        int attempts = 0;
        while (true)
        {
            attempts++;
            List<int>? solution = QueensLasVegas(n, rng);
            if (solution is not null)
                return (solution, attempts);
        }
    }
    /// <summary>
    /// The k-th smallest value (k = 0 is the minimum), in
    /// expected O(n) time.
    /// </summary>
    public static int QuickSelect(
        IReadOnlyList<int> values,
        int k,
        Random rng
    )
    {
        // a random pivot: no input is always bad
        int pivot = values[rng.Next(values.Count)];
        var smaller = values.Where(v => v < pivot).ToList();
        int equal = values.Count(v => v == pivot);
        if (k < smaller.Count)
            return QuickSelect(smaller, k, rng);
        if (k < smaller.Count + equal)
            return pivot;
        var larger = values.Where(v => v > pivot).ToList();
        return QuickSelect(
            larger,
            k - smaller.Count - equal,
            rng
        );
    }

    public static bool IsValidQueens(IReadOnlyList<int> columns)
    {
        for (int a = 0; a < columns.Count; a++)
        for (int b = a + 1; b < columns.Count; b++)
            if (
                columns[a] == columns[b]
                || Math.Abs(columns[a] - columns[b]) == b - a
            )
                return false;
        return true;
    }
}
