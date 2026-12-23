namespace Dsa.Chapter06.Solutions;
/// <summary>
/// Section 6.6: the longest common subsequence.
/// </summary>
public static class Section6
{
    /// <summary>
    /// Length of the LCS keeping only two rows of the table.
    /// </summary>
    public static int LcsLength(string a, string b)
    {
        var previous = new int[b.Length + 1];
        for (int i = 1; i <= a.Length; i++)
        {
            var current = new int[b.Length + 1];
            for (int j = 1; j <= b.Length; j++)
            {
                if (a[i - 1] == b[j - 1])
                    current[j] = previous[j - 1] + 1;
                else
                    current[j] = Math.Max(
                        previous[j],
                        current[j - 1]
                    );
            }
            previous = current;
        }
        return previous[b.Length];
    }
    /// <summary>
    /// Longest run of CONSECUTIVE letters that appears in both
    /// texts.
    /// </summary>
    public static string LongestCommonSubstring(
        string a,
        string b
    )
    {
        int bestLength = 0,
            bestEnd = 0;
        var length = new int[a.Length + 1, b.Length + 1];
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                if (a[i - 1] == b[j - 1])
                {
                    length[i, j] = length[i - 1, j - 1] + 1;
                    if (length[i, j] > bestLength)
                        (bestLength, bestEnd) = (
                            length[i, j],
                            i
                        );
                }
            }
        }
        return a[(bestEnd - bestLength)..bestEnd];
    }
}
