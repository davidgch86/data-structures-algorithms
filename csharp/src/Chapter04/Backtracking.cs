namespace Dsa.Chapter04;

/// <summary>
/// Backtracking: try a choice, explore, and undo it if it leads
/// nowhere.
/// </summary>
public static class Backtracking
{
    public static List<int>? MinCoins(
        int amount,
        IReadOnlyList<int> coins
    )
    {
        List<int>? best = null;
        var chosen = new List<int>();

        void Explore(int remaining, int start)
        {
            if (best is not null && chosen.Count >= best.Count)
                // prune: cannot beat the best
                return;
            if (remaining == 0)
            {
                // a better solution
                best = [.. chosen];
                return;
            }
            for (int i = start; i < coins.Count; i++)
            {
                if (coins[i] <= remaining)
                {
                    // choose
                    chosen.Add(coins[i]);
                    // explore
                    Explore(remaining - coins[i], i);
                    // undo
                    chosen.RemoveAt(chosen.Count - 1);
                }
            }
        }

        Explore(amount, 0);
        return best;
    }

    public static (double Value, List<Item> Items) Knapsack(
        IReadOnlyList<Item> items,
        double capacity
    )
    {
        double bestValue = 0;
        var bestItems = new List<Item>();
        var chosen = new List<Item>();

        void Explore(int index, double room, double value)
        {
            if (value > bestValue)
            {
                bestValue = value;
                bestItems = [.. chosen];
            }
            if (index == items.Count)
                return;
            Item item = items[index];
            // option 1: take it
            if (item.Weight <= room)
            {
                chosen.Add(item);
                Explore(
                    index + 1,
                    room - item.Weight,
                    value + item.Value
                );
                chosen.RemoveAt(chosen.Count - 1);
            }
            // option 2: leave it
            Explore(index + 1, room, value);
        }

        Explore(0, capacity, 0);
        return (bestValue, bestItems);
    }

    /// <summary>
    /// Returns the column of the queen in each row, or null if
    /// there is no solution.
    /// </summary>
    public static List<int>? NQueens(int n)
    {
        var columns = new List<int>();

        bool IsSafe(int col)
        {
            int row = columns.Count;
            for (int r = 0; r < row; r++)
            {
                int c = columns[r];
                // same column or same diagonal
                if (c == col || Math.Abs(c - col) == row - r)
                    return false;
            }
            return true;
        }

        bool Place()
        {
            if (columns.Count == n)
                return true;
            for (int col = 0; col < n; col++)
            {
                if (IsSafe(col))
                {
                    columns.Add(col);
                    if (Place())
                        return true;
                    columns.RemoveAt(columns.Count - 1);
                }
            }
            return false;
        }

        return Place() ? columns : null;
    }
}
