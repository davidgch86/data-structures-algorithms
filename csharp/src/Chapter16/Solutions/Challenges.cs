namespace Dsa.Chapter16.Solutions;

/// <summary>Chapter 16 challenges.</summary>
public static class Challenges
{
    // letters from most to least common
    private const string Spanish =
        "EAOSRNIDLCTUMPBGVYQHFZJÑXKW";

    /// <summary>
    /// Guess the shift: try all 26 and keep the one whose
    /// letters look most like Spanish.
    /// </summary>
    public static int BreakCaesar(string secret)
    {
        double Score(int shift)
        {
            var freqs = Section5.LetterFrequencies(
                Ciphers.Caesar(secret, -shift)
            );
            // E, A, O, S, R, N
            return Spanish[..6]
                .Sum(letter => freqs.GetValueOrDefault(letter));
        }

        return Enumerable.Range(0, 26).MaxBy(Score);
    }

    /// <summary>
    /// b is a rotation of a ("lavida" / "idalav") if it appears
    /// inside a + a.
    /// </summary>
    public static bool IsRotation(string a, string b) =>
        a.Length == b.Length
        && Searching.KmpSearch(a + a, b).Count > 0;

    /// <summary>
    /// Compare hashes of windows; the window's hash is updated
    /// in O(1) as it slides.
    /// </summary>
    public static List<int> RabinKarp(
        string text,
        string pattern,
        long @base = 256,
        long mod = 1_000_000_007
    )
    {
        int n = text.Length,
            m = pattern.Length;
        if (m > n)
            return [];
        // an empty pattern matches at every position
        if (m == 0)
            return [.. Enumerable.Range(0, n + 1)];
        // weight of the letter that leaves
        long high = 1;
        for (int i = 1; i < m; i++)
            high = high * @base % mod;
        long target = 0,
            window = 0;
        for (int i = 0; i < m; i++)
        {
            target = (target * @base + pattern[i]) % mod;
            window = (window * @base + text[i]) % mod;
        }
        var matches = new List<int>();
        for (int start = 0; start + m <= n; start++)
        {
            // confirm: hashes can collide
            if (
                window == target
                && string.CompareOrdinal(
                    text,
                    start,
                    pattern,
                    0,
                    m
                ) == 0
            )
                matches.Add(start);
            if (start + m < n)
                window =
                    (
                        (
                            (
                                window
                                - text[start] * high % mod
                                + mod
                            ) % mod
                        ) * @base
                        + text[start + m]
                    ) % mod;
        }
        return matches;
    }
}
