namespace Dsa.Chapter11.Solutions;
/// <summary>
/// Section 11.2: bubble, improved bubble and sinking sort.
/// </summary>
public static class Section2
{
    /// <summary>
    /// Same passes as the sinking sort, with the comparison
    /// turned around.
    /// </summary>
    public static void SinkingSortDescending<T>(IList<T> items)
        where T : IComparable<T>
    {
        for (int end = items.Count - 1; end > 0; end--)
        {
            for (int i = 0; i < end; i++)
            {
                if (items[i].CompareTo(items[i + 1]) < 0)
                    (items[i], items[i + 1]) = (
                        items[i + 1],
                        items[i]
                    );
            }
        }
    }
    /// <summary>
    /// Alternate a sinking pass (left to right) and a bubble
    /// pass (right to left).
    /// </summary>
    public static SortStats CocktailSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int start = 0,
            end = items.Count - 1;
        bool swapped = true;
        while (swapped && start < end)
        {
            swapped = false;
            // sink the largest to the end
            for (int i = start; i < end; i++)
            {
                stats.Comparisons++;
                if (items[i + 1].CompareTo(items[i]) < 0)
                {
                    (items[i], items[i + 1]) = (
                        items[i + 1],
                        items[i]
                    );
                    stats.Moves++;
                    swapped = true;
                }
            }
            end--;
            // lift the smallest to the front
            for (int i = end; i > start; i--)
            {
                stats.Comparisons++;
                if (items[i].CompareTo(items[i - 1]) < 0)
                {
                    (items[i], items[i - 1]) = (
                        items[i - 1],
                        items[i]
                    );
                    stats.Moves++;
                    swapped = true;
                }
            }
            start++;
        }
        return stats;
    }
}
