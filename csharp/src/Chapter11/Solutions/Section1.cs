namespace Dsa.Chapter11.Solutions;
/// <summary>
/// Section 11.1: what sorting means and how to measure it.
/// </summary>
public static class Section1
{
    /// <summary>
    /// True if no value is smaller than the one before it: n -
    /// 1 comparisons.
    /// </summary>
    public static bool IsSorted<T>(IList<T> items)
        where T : IComparable<T>
    {
        for (int i = 1; i < items.Count; i++)
        {
            if (items[i].CompareTo(items[i - 1]) < 0)
                return false;
        }
        return true;
    }
    /// <summary>
    /// Pairs i &lt; j with items[j] &lt; items[i]: 0 when
    /// sorted, n(n - 1)/2 when reversed.
    /// </summary>
    public static int CountInversions<T>(IList<T> items)
        where T : IComparable<T>
    {
        int count = 0;
        for (int i = 0; i < items.Count; i++)
        {
            for (int j = i + 1; j < items.Count; j++)
            {
                if (items[j].CompareTo(items[i]) < 0)
                    count++;
            }
        }
        return count;
    }
}
