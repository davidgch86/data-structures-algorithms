namespace Dsa.Chapter16.Solutions;

/// <summary>Section 16.3: run-length encoding.</summary>
public static class Section3
{
    /// <summary>
    /// Lengths of alternating runs of a bitmap row, always
    /// starting with a run of 0s.
    /// </summary>
    public static List<int> RleBits(string row)
    {
        var runs = new List<int>();
        if (row.StartsWith('1'))
            runs.Add(0);
        for (int i = 0; i < row.Length; )
        {
            int run = 1;
            while (
                i + run < row.Length && row[i + run] == row[i]
            )
                run++;
            runs.Add(run);
            i += run;
        }
        return runs;
    }
    /// <summary>
    /// Encoded size divided by original size: below 1 means it
    /// got smaller.
    /// </summary>
    public static double RleRatio(
        string text,
        string encoded
    ) => (double)encoded.Length / text.Length;
}
