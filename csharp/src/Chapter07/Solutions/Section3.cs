using System.Numerics;

namespace Dsa.Chapter07.Solutions;

/// <summary>Section 7.3: Monte Carlo algorithms.</summary>
public static class Section3
{
    /// <summary>
    /// Probably prime if a^(n-1) % n == 1 for random a.
    /// Carmichael numbers fool it.
    /// </summary>
    public static bool FermatTest(
        long n,
        int rounds,
        Random rng
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rounds, 1);
        if (n < 4)
            return n is 2 or 3;
        for (int i = 0; i < rounds; i++)
        {
            long a = rng.NextInt64(2, n - 1);
            if (BigInteger.ModPow(a, n - 1, n) != 1)
                return false;
        }
        return true;
    }
    /// <summary>
    /// Monte Carlo check of a * b == c in O(n^2) per round
    /// instead of O(n^3).
    /// </summary>
    public static bool Freivalds(
        long[,] a,
        long[,] b,
        long[,] c,
        int rounds,
        Random rng
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rounds, 1);
        int n = a.GetLength(0);
        for (int round = 0; round < rounds; round++)
        {
            var r = new long[n];
            for (int i = 0; i < n; i++)
                r[i] = rng.Next(2);
            if (
                !Times(a, Times(b, r))
                    .SequenceEqual(Times(c, r))
            )
                // surely different
                return false;
        }
        // probably equal
        return true;

        long[] Times(long[,] m, long[] v)
        {
            var result = new long[n];
            for (int i = 0; i < n; i++)
            for (int k = 0; k < n; k++)
                result[i] += m[i, k] * v[k];
            return result;
        }
    }
}
