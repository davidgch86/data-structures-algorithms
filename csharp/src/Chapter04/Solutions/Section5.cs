namespace Dsa.Chapter04.Solutions;
/// <summary>
/// Section 4.5: the 0/1 knapsack with backtracking.
/// </summary>
public static class Section5
{
    /// <summary>
    /// Counts the calls the search makes, with or without the
    /// optimistic-bound pruning.
    /// </summary>
    public static int KnapsackNodes(
        IEnumerable<Item> items,
        double capacity,
        bool prune
    )
    {
        Item[] ordered = items
            .OrderByDescending(i => i.Ratio)
            .ToArray();
        double best = 0;
        int nodes = 0;

        double Bound(int index, double room, double value)
        {
            // fractional knapsack of what is left
            for (
                int i = index;
                i < ordered.Length && room > 0;
                i++
            )
            {
                double taken = Math.Min(
                    ordered[i].Weight,
                    room
                );
                value += taken * ordered[i].Ratio;
                room -= taken;
            }
            return value;
        }

        void Explore(int index, double room, double value)
        {
            nodes++;
            best = Math.Max(best, value);
            if (index == ordered.Length)
                return;
            if (prune && Bound(index, room, value) <= best)
                // even the optimistic guess cannot win
                return;
            Item item = ordered[index];
            if (item.Weight <= room)
                Explore(
                    index + 1,
                    room - item.Weight,
                    value + item.Value
                );
            Explore(index + 1, room, value);
        }

        Explore(0, capacity, 0);
        return nodes;
    }
}
