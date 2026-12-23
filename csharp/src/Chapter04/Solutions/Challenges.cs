namespace Dsa.Chapter04.Solutions;

/// <summary>Chapter 4 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Fills a 9x9 grid in place (0 means empty). Returns false
    /// if there is no solution.
    /// </summary>
    public static bool SolveSudoku(int[,] grid)
    {
        // a given digit that breaks the rules: no solution
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                int digit = grid[row, col];
                grid[row, col] = 0;
                bool ok =
                    digit == 0
                    || CanPlace(grid, row, col, digit);
                grid[row, col] = digit;
                if (!ok)
                    return false;
            }
        }
        return Fill(grid);
    }

    private static bool Fill(int[,] grid)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (grid[row, col] != 0)
                    continue;
                for (int digit = 1; digit <= 9; digit++)
                {
                    if (CanPlace(grid, row, col, digit))
                    {
                        grid[row, col] = digit;
                        if (Fill(grid))
                            return true;
                        grid[row, col] = 0;
                    }
                }
                return false;
            }
        }
        return true;
    }

    private static bool CanPlace(
        int[,] grid,
        int row,
        int col,
        int digit
    )
    {
        for (int i = 0; i < 9; i++)
        {
            if (grid[row, i] == digit || grid[i, col] == digit)
                return false;
        }
        int top = 3 * (row / 3),
            left = 3 * (col / 3);
        for (int r = top; r < top + 3; r++)
        {
            for (int c = left; c < left + 3; c++)
            {
                if (grid[r, c] == digit)
                    return false;
            }
        }
        return true;
    }
    /// <summary>
    /// Path from 'S' to 'E' moving up, down, left or right; '#'
    /// is a wall.
    /// </summary>
    public static List<(int Row, int Col)>? SolveMaze(
        IReadOnlyList<string> maze
    )
    {
        int rows = maze.Count,
            cols = maze[0].Length;
        var path = new List<(int, int)>();
        var visited = new HashSet<(int, int)>();

        bool Walk(int r, int c)
        {
            if (
                r < 0
                || r >= rows
                || c < 0
                || c >= cols
                || maze[r][c] == '#'
                || !visited.Add((r, c))
            )
                return false;
            path.Add((r, c));
            if (maze[r][c] == 'E')
                return true;
            if (
                Walk(r, c + 1)
                || Walk(r + 1, c)
                || Walk(r, c - 1)
                || Walk(r - 1, c)
            )
                return true;
            path.RemoveAt(path.Count - 1);
            return false;
        }

        for (int r = 0; r < rows; r++)
        {
            int c = maze[r].IndexOf('S');
            if (c >= 0)
                return Walk(r, c) ? path : null;
        }
        return null;
    }
}
