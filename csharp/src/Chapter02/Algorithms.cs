namespace Dsa.Chapter02;

/// <summary>The algorithms we analyze in chapter 2.</summary>
public static class Algorithms
{
    public static int FindMax(IReadOnlyList<int> values)
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "values must not be empty",
                nameof(values)
            );
        int best = values[0];
        for (int i = 1; i < values.Count; i++)
        {
            if (values[i] > best)
                best = values[i];
        }
        return best;
    }

    public static int LinearSearch(
        IReadOnlyList<int> items,
        int target
    )
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == target)
                return i;
        }
        return -1;
    }

    public static int BinarySearch(
        IReadOnlyList<int> sortedItems,
        int target
    )
    {
        int low = 0,
            high = sortedItems.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (sortedItems[mid] == target)
                return mid;
            if (sortedItems[mid] < target)
                low = mid + 1; // discard the left half
            else
                high = mid - 1; // discard the right half
        }
        return -1;
    }

    public static bool HasDuplicates(IReadOnlyList<int> items)
    {
        int n = items.Count;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (items[i] == items[j])
                    return true;
            }
        }
        return false;
    }

    public static bool HasDuplicatesFast(
        IReadOnlyList<int> items
    )
    {
        var seen = new HashSet<int>();
        foreach (int item in items)
        {
            // Add returns false if it was already there
            if (!seen.Add(item))
                return true;
        }
        return false;
    }
}
