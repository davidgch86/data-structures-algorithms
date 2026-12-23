namespace Dsa.Chapter05.Solutions;

/// <summary>Section 5.8: the maximum subarray.</summary>
public static class Section8
{
    /// <summary>
    /// (Start, End, Total) of the best run; values[Start..End]
    /// has the largest sum.
    /// </summary>
    public static (
        int Start,
        int End,
        int Total
    ) MaxSubarrayRange(IReadOnlyList<int> values)
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "MaxSubarrayRange needs at least one value.",
                nameof(values)
            );
        return Solve(0, values.Count);

        (int Start, int End, int Total) Solve(int low, int high)
        {
            if (high - low == 1)
                return (low, high, values[low]);
            int middle = low + (high - low) / 2;
            var left = Solve(low, middle);
            var right = Solve(middle, high);
            var best = left.Total >= right.Total ? left : right;

            int start = middle - 1,
                leftTotal = values[middle - 1],
                current = values[middle - 1];
            for (int i = middle - 2; i >= low; i--)
            {
                current += values[i];
                if (current > leftTotal)
                    (start, leftTotal) = (i, current);
            }
            int end = middle + 1,
                rightTotal = values[middle];
            current = values[middle];
            for (int i = middle + 1; i < high; i++)
            {
                current += values[i];
                if (current > rightTotal)
                    (end, rightTotal) = (i + 1, current);
            }
            var crossing = (start, end, leftTotal + rightTotal);
            return crossing.Item3 > best.Total
                ? crossing
                : best;
        }
    }
}
