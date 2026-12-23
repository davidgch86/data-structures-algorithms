namespace Dsa.Chapter13.Solutions;

/// <summary>Section 13.1: sequential search.</summary>
public static class Section1
{
    /// <summary>Every index where target appears.</summary>
    public static List<int> FindAll<T>(
        IList<T> items,
        T target
    ) =>
        [
            .. Enumerable
                .Range(0, items.Count)
                .Where(i =>
                    EqualityComparer<T>.Default.Equals(
                        items[i],
                        target
                    )
                ),
        ];
    /// <summary>
    /// Put target at the end as a sentinel, so the loop needs
    /// only one test per step.
    /// </summary>
    public static int SentinelSearch<T>(List<T> items, T target)
    {
        items.Add(target);
        int i = 0;
        // no 'i < n' check: the sentinel stops us
        while (
            !EqualityComparer<T>.Default.Equals(
                items[i],
                target
            )
        )
            i++;
        items.RemoveAt(items.Count - 1);
        return i < items.Count ? i : -1;
    }
}
