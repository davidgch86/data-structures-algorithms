namespace Dsa.Chapter11.Solutions;

/// <summary>Section 11.4: insertion sort.</summary>
public static class Section4
{
    /// <summary>
    /// Add value to an already sorted list, keeping it sorted:
    /// one step of insertion sort.
    /// </summary>
    public static void InsertSorted<T>(List<T> items, T value)
        where T : IComparable<T>
    {
        items.Add(value);
        int j = items.Count - 2;
        while (j >= 0 && value.CompareTo(items[j]) < 0)
        {
            items[j + 1] = items[j];
            j--;
        }
        items[j + 1] = value;
    }
    /// <summary>
    /// Insertion sort that finds each place with binary search;
    /// returns the comparisons.
    /// </summary>
    public static int BinaryInsertionSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        int comparisons = 0;
        for (int i = 1; i < items.Count; i++)
        {
            T value = items[i];
            // the place is somewhere in [low, high]
            int low = 0,
                high = i;
            while (low < high)
            {
                int mid = low + (high - low) / 2;
                comparisons++;
                if (value.CompareTo(items[mid]) < 0)
                    high = mid;
                else
                    // equal values go after: stable
                    low = mid + 1;
            }
            // the shifts are still O(n)
            for (int j = i; j > low; j--)
                items[j] = items[j - 1];
            items[low] = value;
        }
        return comparisons;
    }
}
