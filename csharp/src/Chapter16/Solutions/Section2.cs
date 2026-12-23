namespace Dsa.Chapter16.Solutions;

/// <summary>Section 16.2: Knuth-Morris-Pratt.</summary>
public static class Section2
{
    /// <summary>
    /// Length of the shortest piece that, repeated, builds text
    /// ("abcabcabc" -> 3).
    /// </summary>
    public static int ShortestPeriod(string text)
    {
        if (text.Length == 0)
            return 0;
        int period =
            text.Length - Searching.PrefixTable(text)[^1];
        return text.Length % period == 0 ? period : text.Length;
    }
    /// <summary>
    /// Longest proper prefix that is also a suffix ("abacaba"
    /// -> "aba").
    /// </summary>
    public static string LongestBorder(string text) =>
        text.Length == 0
            ? ""
            : text[..Searching.PrefixTable(text)[^1]];
}
