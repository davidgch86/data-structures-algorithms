namespace Dsa.Chapter04.Solutions;
/// <summary>Section 4.4: backtracking.</summary>
public static class Section4
{
    /// <summary>
    /// Smallest amount up to limit where greedy uses more coins
    /// than the optimum.
    /// </summary>
    public static int? FirstGreedyFailure(
        IReadOnlyList<int> coins,
        int limit
    )
    {
        for (int amount = 1; amount <= limit; amount++)
        {
            List<int>? best = Backtracking.MinCoins(
                amount,
                coins
            );
            if (best is null)
                continue;
            try
            {
                if (
                    Greedy.GreedyChange(amount, coins).Count
                    > best.Count
                )
                    return amount;
            }
            catch (ArgumentException)
            {
                return amount;
            }
        }
        return null;
    }

    public static List<int>? SubsetSum(
        IReadOnlyList<int> numbers,
        int target
    )
    {
        var chosen = new List<int>();

        bool Explore(int index, int remaining)
        {
            if (remaining == 0)
                return true;
            if (index == numbers.Count || remaining < 0)
                return false;
            chosen.Add(numbers[index]);
            if (Explore(index + 1, remaining - numbers[index]))
                return true;
            chosen.RemoveAt(chosen.Count - 1);
            return Explore(index + 1, remaining);
        }

        return Explore(0, target) ? chosen : null;
    }
}
