namespace Dsa.Chapter04;

public sealed record Meeting(string Name, int Start, int End);

public sealed record Item(
    string Name,
    double Weight,
    double Value
)
{
    public double Ratio => Value / Weight;
}

/// <summary>
/// Greedy algorithms: take the best-looking option at every
/// step.
/// </summary>
public static class Greedy
{
    // Costa Rican coins, largest first
    public static readonly int[] Colones =
    [
        500,
        100,
        50,
        25,
        10,
        5,
    ];

    public static List<int> GreedyChange(
        int amount,
        IEnumerable<int> coins
    )
    {
        if (coins.Any(coin => coin <= 0))
            throw new ArgumentException(
                "Coins must be positive."
            );
        var result = new List<int>();
        foreach (int coin in coins.OrderDescending())
        {
            while (amount >= coin)
            {
                amount -= coin;
                result.Add(coin);
            }
        }
        if (amount != 0)
            throw new ArgumentException(
                "The amount cannot be paid exactly with these "
                    + "coins."
            );
        return result;
    }

    public static List<Meeting> SelectMeetings(
        IEnumerable<Meeting> meetings
    )
    {
        var chosen = new List<Meeting>();
        int lastEnd = int.MinValue;
        // earliest end first
        foreach (
            Meeting meeting in meetings.OrderBy(m => m.End)
        )
        {
            if (meeting.Start >= lastEnd)
            {
                chosen.Add(meeting);
                lastEnd = meeting.End;
            }
        }
        return chosen;
    }

    public static double FractionalKnapsack(
        IEnumerable<Item> items,
        double capacity
    )
    {
        double total = 0;
        foreach (
            Item item in items.OrderByDescending(i => i.Ratio)
        )
        {
            if (capacity <= 0)
                break;
            // the whole item, or the piece that fits
            double taken = Math.Min(item.Weight, capacity);
            total += taken * item.Ratio;
            capacity -= taken;
        }
        return total;
    }

    /// <summary>
    /// Greedy by ratio for whole items. Fast, but not always
    /// optimal.
    /// </summary>
    public static List<Item> GreedyKnapsack01(
        IEnumerable<Item> items,
        double capacity
    )
    {
        var chosen = new List<Item>();
        foreach (
            Item item in items.OrderByDescending(i => i.Ratio)
        )
        {
            if (item.Weight <= capacity)
            {
                chosen.Add(item);
                capacity -= item.Weight;
            }
        }
        return chosen;
    }
}
