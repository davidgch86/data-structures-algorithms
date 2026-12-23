namespace Dsa.Chapter16.Solutions;

/// <summary>Section 16.5: classical ciphers.</summary>
public static class Section5
{
    /// <summary>
    /// Caesar with shift 13: applying it twice gives the
    /// original back.
    /// </summary>
    public static string Rot13(string text) =>
        Ciphers.Caesar(text, 13);
    /// <summary>
    /// Share of each letter A-Z among the letters of text.
    /// </summary>
    public static Dictionary<char, double> LetterFrequencies(
        string text
    )
    {
        char[] letters =
        [
            .. text.ToUpperInvariant()
                .Where(ch => Ciphers.Alphabet.Contains(ch)),
        ];
        if (letters.Length == 0)
            return [];
        return Ciphers.Alphabet.ToDictionary(
            letter => letter,
            letter =>
                (double)letters.Count(ch => ch == letter)
                / letters.Length
        );
    }
}
