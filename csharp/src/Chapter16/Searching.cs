namespace Dsa.Chapter16;
/// <summary>
/// Finding a pattern in a text: the naive way and Knuth-Morris-
/// Pratt.
/// </summary>
public static class Searching
{
    /// <summary>
    /// Try every starting position and compare letter by
    /// letter. O(n · m) in the worst case.
    /// </summary>
    public static List<int> NaiveSearch(
        string text,
        string pattern
    )
    {
        int n = text.Length,
            m = pattern.Length;
        var matches = new List<int>();
        for (int start = 0; start <= n - m; start++)
        {
            int k = 0;
            while (k < m && text[start + k] == pattern[k])
                k++;
            if (k == m)
                matches.Add(start);
        }
        return matches;
    }
    /// <summary>
    /// table[i] = length of the longest proper prefix of
    /// pattern[..(i + 1)] that is also its suffix.
    /// </summary>
    public static int[] PrefixTable(string pattern)
    {
        var table = new int[pattern.Length];
        // length of the current border
        int k = 0;
        for (int i = 1; i < pattern.Length; i++)
        {
            while (k > 0 && pattern[i] != pattern[k])
                // fall back to a shorter border
                k = table[k - 1];
            if (pattern[i] == pattern[k])
                k++;
            table[i] = k;
        }
        return table;
    }
    /// <summary>
    /// Knuth-Morris-Pratt: never moves backwards in the text.
    /// O(n + m).
    /// </summary>
    public static List<int> KmpSearch(
        string text,
        string pattern
    )
    {
        if (pattern.Length == 0)
            return [.. Enumerable.Range(0, text.Length + 1)];
        int[] table = PrefixTable(pattern);
        var matches = new List<int>();
        // letters of pattern matched so far
        int k = 0;
        for (int i = 0; i < text.Length; i++)
        {
            while (k > 0 && text[i] != pattern[k])
                // keep what we already know matches
                k = table[k - 1];
            if (text[i] == pattern[k])
                k++;
            if (k == pattern.Length)
            {
                matches.Add(i - k + 1);
                k = table[k - 1];
            }
        }
        return matches;
    }
}
