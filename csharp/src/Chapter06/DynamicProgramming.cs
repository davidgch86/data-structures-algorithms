using Dsa.Chapter04;

namespace Dsa.Chapter06;

/// <summary>
/// Dynamic programming: solve each subproblem once and remember
/// the answer.
/// </summary>
public static class DynamicProgramming
{
    public static long FibonacciMemo(int n) =>
        FibonacciMemo(n, []);

    private static long FibonacciMemo(
        int n,
        Dictionary<int, long> memo
    )
    {
        if (n < 2)
            return n;
        // first time: compute and remember
        if (!memo.TryGetValue(n, out long value))
        {
            value =
                FibonacciMemo(n - 1, memo)
                + FibonacciMemo(n - 2, memo);
            memo[n] = value;
        }
        // every other time: just look it up
        return value;
    }

    public static long FibonacciTable(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        if (n < 2)
            return n;
        var table = new long[n + 1];
        table[1] = 1;
        // smallest subproblems first
        for (int i = 2; i <= n; i++)
            table[i] = table[i - 1] + table[i - 2];
        return table[n];
    }

    public static long FibonacciTwoValues(int n)
    {
        long previous = 0,
            current = 1;
        for (int i = 0; i < n; i++)
            (previous, current) = (current, previous + current);
        return previous;
    }

    /// <summary>
    /// Fewest coins that add up to amount, or null if it cannot
    /// be paid.
    /// </summary>
    public static int? MinCoins(
        int amount,
        IReadOnlyList<int> coins
    )
    {
        // more coins than any real answer
        int impossible = amount + 1;
        // best[v]: fewest coins for value v
        var best = new int[amount + 1];
        Array.Fill(best, impossible);
        best[0] = 0;
        for (int value = 1; value <= amount; value++)
        {
            foreach (int coin in coins)
            {
                if (
                    coin <= value
                    && best[value - coin] + 1 < best[value]
                )
                    best[value] = best[value - coin] + 1;
            }
        }
        return best[amount] != impossible ? best[amount] : null;
    }

    /// <summary>
    /// Paths from the top-left to the bottom-right corner
    /// moving only right or down.
    /// </summary>
    public static long GridPaths(int rows, int cols)
    {
        var paths = new long[rows, cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (r == 0 || c == 0)
                    // first row and column: one path
                    paths[r, c] = 1;
                else
                    // from above + from the left
                    paths[r, c] =
                        paths[r - 1, c] + paths[r, c - 1];
            }
        }
        return paths[rows - 1, cols - 1];
    }

    /// <summary>
    /// 0/1 knapsack for whole-number weights: best value and
    /// the items that give it.
    /// </summary>
    public static (double Value, List<Item> Items) Knapsack(
        IReadOnlyList<Item> items,
        int capacity
    )
    {
        if (items.Any(item => item.Weight % 1 != 0))
            throw new ArgumentException(
                "The weights must be whole numbers."
            );
        int n = items.Count;
        // best[i, c]: first i items, room c
        var best = new double[n + 1, capacity + 1];
        for (int i = 1; i <= n; i++)
        {
            Item item = items[i - 1];
            int weight = (int)item.Weight;
            for (int c = 0; c <= capacity; c++)
            {
                // option 1: leave it
                best[i, c] = best[i - 1, c];
                // option 2: take it
                if (weight <= c)
                    best[i, c] = Math.Max(
                        best[i, c],
                        best[i - 1, c - weight] + item.Value
                    );
            }
        }
        var chosen = new List<Item>();
        int room = capacity;
        // walk back through the table
        for (int i = n; i > 0; i--)
        {
            // the value changed: item i was taken
            if (best[i, room] != best[i - 1, room])
            {
                chosen.Add(items[i - 1]);
                room -= (int)items[i - 1].Weight;
            }
        }
        chosen.Reverse();
        return (best[n, capacity], chosen);
    }

    /// <summary>
    /// Longest common subsequence of two texts.
    /// </summary>
    public static string Lcs(string a, string b)
    {
        var length = new int[a.Length + 1, b.Length + 1];
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                if (a[i - 1] == b[j - 1])
                    // same letter: extend
                    length[i, j] = length[i - 1, j - 1] + 1;
                else
                    length[i, j] = Math.Max(
                        length[i - 1, j],
                        length[i, j - 1]
                    );
            }
        }
        var letters = new List<char>();
        int x = a.Length,
            y = b.Length;
        // walk back to rebuild the answer
        while (x > 0 && y > 0)
        {
            if (a[x - 1] == b[y - 1])
            {
                letters.Add(a[x - 1]);
                x--;
                y--;
            }
            else if (length[x - 1, y] >= length[x, y - 1])
                x--;
            else
                y--;
        }
        letters.Reverse();
        return new string([.. letters]);
    }

    /// <summary>
    /// Longest snake: each step goes right or down to a value
    /// that differs by exactly 1.
    /// </summary>
    public static List<int> LongestSnake(int[,] grid)
    {
        int rows = grid.GetLength(0),
            cols = grid.GetLength(1);
        var length = new int[rows, cols];
        (int R, int C) end = (0, 0);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // every cell is a snake of length 1
                length[r, c] = 1;
                // it came from above
                if (
                    r > 0
                    && Math.Abs(grid[r, c] - grid[r - 1, c])
                        == 1
                )
                    length[r, c] = Math.Max(
                        length[r, c],
                        length[r - 1, c] + 1
                    );
                // or from the left
                if (
                    c > 0
                    && Math.Abs(grid[r, c] - grid[r, c - 1])
                        == 1
                )
                    length[r, c] = Math.Max(
                        length[r, c],
                        length[r, c - 1] + 1
                    );
                if (length[r, c] > length[end.R, end.C])
                    end = (r, c);
            }
        }
        var snake = new List<int> { grid[end.R, end.C] };
        var (row, col) = end;
        // walk back to the start
        while (length[row, col] > 1)
        {
            if (
                row > 0
                && Math.Abs(grid[row, col] - grid[row - 1, col])
                    == 1
                && length[row - 1, col] == length[row, col] - 1
            )
                row--;
            else
                col--;
            snake.Add(grid[row, col]);
        }
        snake.Reverse();
        return snake;
    }
}
