namespace Dsa.Chapter11.Solutions;

/// <summary>Chapter 11 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// A garden gnome sorting pots: step forward if in order,
    /// else swap and step back.
    /// </summary>
    public static void GnomeSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        int i = 1;
        while (i < items.Count)
        {
            if (i == 0 || items[i].CompareTo(items[i - 1]) >= 0)
                i++;
            else
            {
                (items[i], items[i - 1]) = (
                    items[i - 1],
                    items[i]
                );
                i--;
            }
        }
    }
    /// <summary>
    /// Compare pairs (1,2), (3,4)... then (0,1), (2,3)... until
    /// a round changes nothing.
    /// </summary>
    public static void OddEvenSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (int first in new[] { 1, 0 })
            {
                for (int i = first; i < items.Count - 1; i += 2)
                {
                    if (items[i + 1].CompareTo(items[i]) < 0)
                    {
                        (items[i], items[i + 1]) = (
                            items[i + 1],
                            items[i]
                        );
                        changed = true;
                    }
                }
            }
        }
    }
    /// <summary>
    /// Fewest swaps (of any two positions) that sort a list of
    /// distinct values.
    /// </summary>
    public static int MinSwapsToSort(int[] items)
    {
        var target = items
            .Order()
            .Select((value, i) => (value, i))
            .ToDictionary(p => p.value, p => p.i);
        var seen = new bool[items.Length];
        int swaps = 0;
        for (int i = 0; i < items.Length; i++)
        {
            int length = 0;
            // walk one cycle of the permutation
            for (int j = i; !seen[j]; j = target[items[j]])
            {
                seen[j] = true;
                length++;
            }
            if (length > 0)
                // a cycle of k values needs k - 1 swaps
                swaps += length - 1;
        }
        return swaps;
    }
}
