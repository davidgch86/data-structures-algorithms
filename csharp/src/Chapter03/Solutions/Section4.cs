namespace Dsa.Chapter03.Solutions;

/// <summary>
/// Section 3.4: multiple and indirect recursion.
/// </summary>
public static class Section4
{
    public static List<string> BinaryStrings(int length)
    {
        if (length == 0)
            return [""];
        List<string> shorter = BinaryStrings(length - 1);
        return
        [
            .. shorter.Select(s => s + "0"),
            .. shorter.Select(s => s + "1"),
        ];
    }

    /// <summary>
    /// Paths from the top-left to the bottom-right corner
    /// moving only right or down.
    /// </summary>
    public static long CountPaths(int rows, int cols)
    {
        if (rows == 1 || cols == 1)
            return 1;
        return CountPaths(rows - 1, cols)
            + CountPaths(rows, cols - 1);
    }
}
