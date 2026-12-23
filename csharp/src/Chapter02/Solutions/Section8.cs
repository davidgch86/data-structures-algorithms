namespace Dsa.Chapter02.Solutions;

/// <summary>Section 2.8: analyzing code step by step.</summary>
public static class Section8
{
    public static List<int> CommonElementsSlow(
        IEnumerable<int> a,
        List<int> b
    ) =>
        // Contains on a list is O(m): O(n * m) in total
        a.Where(x => b.Contains(x)).ToList();

    public static List<int> CommonElements(
        IEnumerable<int> a,
        IEnumerable<int> b
    )
    {
        var inB = new HashSet<int>(b); // O(m)
        // O(n): Contains on a set is O(1) on average
        return a.Where(x => inB.Contains(x)).ToList();
    }

    public static bool HasPairWithSum(
        IReadOnlyList<int> sortedItems,
        int target
    )
    {
        int left = 0,
            right = sortedItems.Count - 1;
        while (left < right)
        {
            // long: the sum may not fit in an int
            long total =
                (long)sortedItems[left] + sortedItems[right];
            if (total == target)
                return true;
            if (total < target)
                left++;
            else
                right--;
        }
        return false;
    }
}
