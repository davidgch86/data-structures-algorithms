using System.Text;

namespace Dsa.Chapter16;

/// <summary>
/// Classical ciphers: Caesar and Vigenère. Fun to learn from,
/// never safe to use.
/// </summary>
public static class Ciphers
{
    public const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    /// <summary>
    /// Move a letter shift places around the alphabet; anything
    /// else stays the same.
    /// </summary>
    private static char ShiftLetter(char ch, int shift)
    {
        int index = Alphabet.IndexOf(char.ToUpperInvariant(ch));
        if (index < 0)
            return ch;
        // C#'s % can be negative
        char moved = Alphabet[((index + shift) % 26 + 26) % 26];
        return char.IsUpper(ch)
            ? moved
            : char.ToLowerInvariant(moved);
    }

    /// <summary>
    /// Every letter moves the same number of places. Decrypt
    /// with -shift.
    /// </summary>
    public static string Caesar(string text, int shift) =>
        string.Concat(
            text.Select(ch => ShiftLetter(ch, shift))
        );

    /// <summary>
    /// Each letter moves by the next letter of the key (A = 0,
    /// B = 1, ...), repeating the key.
    /// </summary>
    public static string Vigenere(
        string text,
        string key,
        bool decrypt = false
    )
    {
        key = key.ToUpperInvariant();
        if (key == "" || !key.All(k => Alphabet.Contains(k)))
            throw new ArgumentException(
                "The key must use only A to Z."
            );
        int[] shifts =
        [
            .. key.Select(k => Alphabet.IndexOf(k)),
        ];
        int sign = decrypt ? -1 : 1;
        var result = new StringBuilder();
        // only letters use up the key
        int i = 0;
        foreach (char ch in text)
        {
            if (Alphabet.Contains(char.ToUpperInvariant(ch)))
                result.Append(
                    ShiftLetter(
                        ch,
                        sign * shifts[i++ % shifts.Length]
                    )
                );
            else
                result.Append(ch);
        }
        return result.ToString();
    }
}
