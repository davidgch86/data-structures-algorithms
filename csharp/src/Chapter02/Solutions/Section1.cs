namespace Dsa.Chapter02.Solutions;

/// <summary>Section 2.1: what an algorithm is.</summary>
public static class Section1
{
    public static (int Min, int Max) FindMinMax(
        IReadOnlyList<int> values
    )
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "values must not be empty",
                nameof(values)
            );
        int smallest = values[0],
            largest = values[0];
        for (int i = 1; i < values.Count; i++)
        {
            if (values[i] < smallest)
                smallest = values[i];
            else if (values[i] > largest)
                largest = values[i];
        }
        return (smallest, largest);
    }

    public static int SecondLargest(IEnumerable<int> values)
    {
        int? first = null,
            second = null;
        foreach (int value in values)
        {
            if (first is null || value > first)
            {
                second = first;
                first = value;
            }
            else if (
                value != first
                && (second is null || value > second)
            )
            {
                second = value;
            }
        }
        return second
            ?? throw new ArgumentException(
                "need at least two different values",
                nameof(values)
            );
    }
}
