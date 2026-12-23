namespace Dsa.Chapter06.Solutions;

/// <summary>Section 6.4: paths in a grid.</summary>
public static class Section4
{
    /// <summary>
    /// Paths moving right or down; cells with 1 are blocked.
    /// </summary>
    public static long GridPathsBlocked(int[,] grid)
    {
        int rows = grid.GetLength(0),
            cols = grid.GetLength(1);
        var paths = new long[rows, cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == 1)
                    continue;
                if (r == 0 && c == 0)
                {
                    paths[r, c] = 1;
                    continue;
                }
                long above = r > 0 ? paths[r - 1, c] : 0;
                long left = c > 0 ? paths[r, c - 1] : 0;
                paths[r, c] = above + left;
            }
        }
        return paths[rows - 1, cols - 1];
    }
    /// <summary>
    /// Smallest sum of a path from the top-left to the bottom-
    /// right moving right or down.
    /// </summary>
    public static int MinPathSum(int[,] grid)
    {
        int rows = grid.GetLength(0),
            cols = grid.GetLength(1);
        var best = new int[rows, cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (r == 0 && c == 0)
                    best[r, c] = grid[r, c];
                else if (r == 0)
                    best[r, c] = best[r, c - 1] + grid[r, c];
                else if (c == 0)
                    best[r, c] = best[r - 1, c] + grid[r, c];
                else
                    best[r, c] =
                        Math.Min(best[r - 1, c], best[r, c - 1])
                        + grid[r, c];
            }
        }
        return best[rows - 1, cols - 1];
    }
}
