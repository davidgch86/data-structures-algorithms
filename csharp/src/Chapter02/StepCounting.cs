namespace Dsa.Chapter02;

/// <summary>
/// Instrumented versions that count steps instead of measuring
/// time.
/// </summary>
public static class StepCounting
{
    public static int LinearSearchComparisons(
        IReadOnlyList<int> items,
        int target
    )
    {
        int comparisons = 0;
        foreach (int item in items)
        {
            comparisons++;
            if (item == target)
                break;
        }
        return comparisons;
    }

    public static int BinarySearchComparisons(
        IReadOnlyList<int> sortedItems,
        int target
    )
    {
        int comparisons = 0;
        int low = 0,
            high = sortedItems.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            comparisons++;
            if (sortedItems[mid] == target)
                break;
            if (sortedItems[mid] < target)
                low = mid + 1;
            else
                high = mid - 1;
        }
        return comparisons;
    }

    public static long HasDuplicatesComparisons(
        IReadOnlyList<int> items
    )
    {
        long comparisons = 0;
        int n = items.Count;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                comparisons++;
                if (items[i] == items[j])
                    return comparisons;
            }
        }
        return comparisons;
    }

    public static int HalvingSteps(long n)
    {
        int steps = 0;
        while (n > 1)
        {
            n /= 2;
            steps++;
        }
        return steps;
    }
}
