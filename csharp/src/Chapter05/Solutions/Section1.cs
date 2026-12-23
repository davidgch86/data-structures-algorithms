namespace Dsa.Chapter05.Solutions;

/// <summary>
/// Section 5.1: the three steps of divide and conquer.
/// </summary>
public static class Section1
{
    public static (int Min, int Max) MinMax(
        IReadOnlyList<int> values
    )
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "MinMax needs at least one value.",
                nameof(values)
            );
        return Solve(0, values.Count);

        (int Min, int Max) Solve(int low, int high)
        {
            if (high - low == 1)
                return (values[low], values[low]);
            int middle = low + (high - low) / 2;
            var left = Solve(low, middle);
            var right = Solve(middle, high);
            return (
                Math.Min(left.Min, right.Min),
                Math.Max(left.Max, right.Max)
            );
        }
    }

    public static int SumHalves(IReadOnlyList<int> values)
    {
        if (values.Count == 0)
            return 0;
        if (values.Count == 1)
            return values[0];
        int middle = values.Count / 2;
        return SumHalves(values.Take(middle).ToList())
            + SumHalves(values.Skip(middle).ToList());
    }
}
