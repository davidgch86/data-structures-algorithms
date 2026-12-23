namespace Dsa.Chapter06.Solutions;

/// <summary>Section 6.7: the snake sequence.</summary>
public static class Section7
{
    /// <summary>
    /// Top-down version: the longest snake that STARTS at each
    /// cell, with memoization.
    /// </summary>
    public static int LongestSnakeLength(int[,] grid)
    {
        int rows = grid.GetLength(0),
            cols = grid.GetLength(1);
        var memo = new Dictionary<(int, int), int>();
        int best = 0;
        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            best = Math.Max(best, FromCell(r, c));
        return best;

        int FromCell(int r, int c)
        {
            if (memo.TryGetValue((r, c), out int known))
                return known;
            int length = 1;
            // it goes down
            if (
                r + 1 < rows
                && Math.Abs(grid[r, c] - grid[r + 1, c]) == 1
            )
                length = Math.Max(
                    length,
                    1 + FromCell(r + 1, c)
                );
            // or to the right
            if (
                c + 1 < cols
                && Math.Abs(grid[r, c] - grid[r, c + 1]) == 1
            )
                length = Math.Max(
                    length,
                    1 + FromCell(r, c + 1)
                );
            memo[(r, c)] = length;
            return length;
        }
    }
}
