using System.Globalization;
using System.Text;

namespace Dsa.Chapter16.Solutions;
/// <summary>
/// Section 16.1: strings and the naive search.
/// </summary>
public static class Section1
{
    /// <summary>
    /// Occurrences of pattern, overlaps included: "aaa" has two
    /// "aa".
    /// </summary>
    public static int CountOverlapping(
        string text,
        string pattern
    ) =>
        Enumerable
            .Range(
                0,
                Math.Max(0, text.Length - pattern.Length + 1)
            )
            .Count(i =>
                text.AsSpan(i)
                    .StartsWith(
                        pattern,
                        StringComparison.Ordinal
                    )
            );
    /// <summary>
    /// Ignoring case, spaces, punctuation and accents: "Anita
    /// lava la tina" is one.
    /// </summary>
    public static bool IsPalindrome(string phrase)
    {
        // 'á' becomes 'a' + a separate accent mark
        string plain = phrase.Normalize(
            NormalizationForm.FormD
        );
        char[] letters =
        [
            .. plain
                .Where(char.IsLetterOrDigit)
                .Select(ch =>
                    char.ToLower(
                        ch,
                        CultureInfo.InvariantCulture
                    )
                ),
        ];
        return letters.SequenceEqual(letters.Reverse());
    }
}
