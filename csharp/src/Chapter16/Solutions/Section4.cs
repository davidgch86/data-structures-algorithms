namespace Dsa.Chapter16.Solutions;

/// <summary>Section 16.4: Huffman coding.</summary>
public static class Section4
{
    /// <summary>
    /// Average code length per symbol, weighted by how often
    /// each symbol appears.
    /// </summary>
    public static double AverageBits(
        string text,
        Dictionary<char, string> codes
    ) => (double)text.Sum(ch => codes[ch].Length) / text.Length;
    /// <summary>
    /// No code is the beginning of another: the condition that
    /// makes decoding unambiguous.
    /// </summary>
    public static bool IsPrefixFree(IEnumerable<string> codes)
    {
        string[] words =
        [
            .. codes.Order(StringComparer.Ordinal),
        ];
        for (int i = 0; i + 1 < words.Length; i++)
        {
            if (
                words[i + 1]
                    .StartsWith(
                        words[i],
                        StringComparison.Ordinal
                    )
            )
                return false;
        }
        return true;
    }
}
