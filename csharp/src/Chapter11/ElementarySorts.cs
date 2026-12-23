namespace Dsa.Chapter11;

/// <summary>How much work a sort did.</summary>
public sealed class SortStats
{
    public int Comparisons { get; set; }
    // swaps, or shifts in insertion sort
    public int Moves { get; set; }
}
/// <summary>
/// Elementary sorting: bubble, improved bubble, sinking,
/// selection and insertion.
/// </summary>
public static class ElementarySorts
{
    /// <summary>
    /// Each pass walks right to left and lifts the smallest
    /// remaining value to the front.
    /// </summary>
    public static SortStats BubbleSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        // items[..start] is already in place
        for (int start = 0; start < n - 1; start++)
        {
            for (int i = n - 1; i > start; i--)
            {
                stats.Comparisons++;
                if (items[i].CompareTo(items[i - 1]) < 0)
                {
                    (items[i], items[i - 1]) = (
                        items[i - 1],
                        items[i]
                    );
                    stats.Moves++;
                }
            }
        }
        return stats;
    }
    /// <summary>
    /// Bubble sort that stops as soon as a whole pass makes no
    /// swaps.
    /// </summary>
    public static SortStats ImprovedBubbleSort<T>(
        IList<T> items
    )
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        bool swapped = true;
        for (int start = 0; swapped && start < n - 1; start++)
        {
            swapped = false;
            for (int i = n - 1; i > start; i--)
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
        }
        return stats;
    }
    /// <summary>
    /// Each pass walks left to right and sinks the largest
    /// remaining value to the end.
    /// </summary>
    public static SortStats SinkingSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        // items[(end + 1)..] is already in place
        for (int end = items.Count - 1; end > 0; end--)
        {
            for (int i = 0; i < end; i++)
            {
                stats.Comparisons++;
                if (items[i + 1].CompareTo(items[i]) < 0)
                {
                    (items[i], items[i + 1]) = (
                        items[i + 1],
                        items[i]
                    );
                    stats.Moves++;
                }
            }
        }
        return stats;
    }
    /// <summary>
    /// Find the smallest remaining value and swap it into
    /// place: at most n - 1 swaps.
    /// </summary>
    public static SortStats SelectionSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int smallest = i;
            for (int j = i + 1; j < n; j++)
            {
                stats.Comparisons++;
                if (items[j].CompareTo(items[smallest]) < 0)
                    smallest = j;
            }
            if (smallest != i)
            {
                (items[i], items[smallest]) = (
                    items[smallest],
                    items[i]
                );
                stats.Moves++;
            }
        }
        return stats;
    }
    /// <summary>
    /// Each value's final position is the number of values that
    /// must go before it.
    /// </summary>
    public static SortStats CountingSelectionSort<T>(
        IList<T> items
    )
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        var position = new int[n];
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                stats.Comparisons++;
                if (items[j].CompareTo(items[i]) < 0)
                    // items[j] goes before items[i]
                    position[i]++;
                else
                    // ties keep their order: i before j
                    position[j]++;
            }
        }
        var result = new T[n];
        for (int i = 0; i < n; i++)
            result[position[i]] = items[i];
        for (int i = 0; i < n; i++)
            items[i] = result[i];
        return stats;
    }
    /// <summary>
    /// Take each value and slide it left until it reaches its
    /// place among the ones before it.
    /// </summary>
    public static SortStats InsertionSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        for (int i = 1; i < items.Count; i++)
        {
            T value = items[i];
            int j = i - 1;
            while (j >= 0)
            {
                stats.Comparisons++;
                if (value.CompareTo(items[j]) >= 0)
                    break;
                // shift right to make room
                items[j + 1] = items[j];
                stats.Moves++;
                j--;
            }
            items[j + 1] = value;
        }
        return stats;
    }
    /// <summary>
    /// A copy of the list after each pass of the sinking sort,
    /// to watch it work.
    /// </summary>
    public static List<T[]> SinkingPasses<T>(
        IEnumerable<T> values
    )
        where T : IComparable<T>
    {
        T[] items = [.. values];
        var passes = new List<T[]>();
        for (int end = items.Length - 1; end > 0; end--)
        {
            for (int i = 0; i < end; i++)
            {
                if (items[i + 1].CompareTo(items[i]) < 0)
                    (items[i], items[i + 1]) = (
                        items[i + 1],
                        items[i]
                    );
            }
            passes.Add([.. items]);
        }
        return passes;
    }
}
