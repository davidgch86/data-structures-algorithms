namespace Dsa.Chapter05;

/// <summary>
/// Divide and conquer: split the problem, solve the halves,
/// combine the answers.
/// </summary>
public static class DivideAndConquer
{
    public static int MaxValue(IReadOnlyList<int> values)
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "MaxValue needs at least one value."
            );
        return MaxValue(values, 0, values.Count);
    }

    private static int MaxValue(
        IReadOnlyList<int> values,
        int low,
        int high
    )
    {
        // base case: one value
        if (high - low == 1)
            return values[low];
        int middle = low + (high - low) / 2; // divide
        // conquer
        int left = MaxValue(values, low, middle);
        // conquer
        int right = MaxValue(values, middle, high);
        // combine
        return Math.Max(left, right);
    }

    public static int BinarySearch(
        IReadOnlyList<int> values,
        int target
    ) => BinarySearch(values, target, 0, values.Count);

    private static int BinarySearch(
        IReadOnlyList<int> values,
        int target,
        int low,
        int high
    )
    {
        if (low >= high)
            // empty range: not found
            return -1;
        int middle = low + (high - low) / 2;
        if (values[middle] == target)
            return middle;
        if (values[middle] < target)
            return BinarySearch(
                values,
                target,
                middle + 1,
                high
            );
        return BinarySearch(values, target, low, middle);
    }

    public static long FastPower(long baseValue, int exponent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(exponent);
        if (exponent == 0)
            return 1;
        // solve ONE half...
        long half = FastPower(baseValue, exponent / 2);
        if (exponent % 2 == 0)
            // ...and reuse it
            return half * half;
        return half * half * baseValue;
    }

    public static List<(string From, string To)> Hanoi(
        int n,
        string source,
        string target,
        string spare
    )
    {
        if (n == 0)
            return [];
        return
        [
            // move n - 1 disks out of the way
            .. Hanoi(n - 1, source, spare, target),
            // move the largest disk
            (source, target),
            // put the n - 1 disks back on top
            .. Hanoi(n - 1, spare, target, source),
        ];
    }

    public static List<int> Merge(
        IReadOnlyList<int> left,
        IReadOnlyList<int> right
    )
    {
        var result = new List<int>(left.Count + right.Count);
        int i = 0,
            j = 0;
        while (i < left.Count && j < right.Count)
        {
            if (left[i] <= right[j])
                result.Add(left[i++]);
            else
                result.Add(right[j++]);
        }
        // one of these two is empty
        result.AddRange(left.Skip(i));
        result.AddRange(right.Skip(j));
        return result;
    }

    public static List<int> MergeSort(IReadOnlyList<int> values)
    {
        if (values.Count <= 1)
            return [.. values];
        int middle = values.Count / 2;
        List<int> left = MergeSort(
            values.Take(middle).ToList()
        );
        List<int> right = MergeSort(
            values.Skip(middle).ToList()
        );
        return Merge(left, right);
    }

    public static int MaxCrossingSum(
        IReadOnlyList<int> values,
        int low,
        int middle,
        int high
    )
    {
        int bestLeft = values[middle - 1],
            current = values[middle - 1];
        for (int i = middle - 2; i >= low; i--)
        {
            current += values[i];
            bestLeft = Math.Max(bestLeft, current);
        }
        int bestRight = values[middle];
        current = values[middle];
        for (int i = middle + 1; i < high; i++)
        {
            current += values[i];
            bestRight = Math.Max(bestRight, current);
        }
        return bestLeft + bestRight;
    }

    public static int MaxSubarray(IReadOnlyList<int> values)
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "MaxSubarray needs at least one value."
            );
        return MaxSubarray(values, 0, values.Count);
    }

    private static int MaxSubarray(
        IReadOnlyList<int> values,
        int low,
        int high
    )
    {
        if (high - low == 1)
            return values[low];
        int middle = low + (high - low) / 2;
        return Math.Max(
            Math.Max(
                // entirely on the left
                MaxSubarray(values, low, middle),
                // entirely on the right
                MaxSubarray(values, middle, high)
            ),
            // across the middle
            MaxCrossingSum(values, low, middle, high)
        );
    }
}
