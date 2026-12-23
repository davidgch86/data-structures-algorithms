namespace Dsa.Chapter03.Solutions;

/// <summary>Section 3.6: tail recursion and loops.</summary>
public static class Section6
{
    public static int SumListTail(
        IReadOnlyList<int> values,
        int index = 0,
        int accumulator = 0
    )
    {
        if (index == values.Count)
            return accumulator;
        return SumListTail(
            values,
            index + 1,
            accumulator + values[index]
        );
    }

    public static int SumListLoop(IReadOnlyList<int> values)
    {
        int accumulator = 0;
        for (int index = 0; index < values.Count; index++)
            accumulator += values[index];
        return accumulator;
    }

    public static long RussianMultiplyIterative(long a, long b)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(a);
        long result = 0;
        while (a > 0)
        {
            if (a % 2 == 1)
                result += b;
            a /= 2;
            b *= 2;
        }
        return result;
    }
}
