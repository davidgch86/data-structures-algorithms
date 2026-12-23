namespace Dsa.Chapter02.Solutions;

/// <summary>
/// Section 2.6: the most common growth functions.
/// </summary>
public static class Section6
{
    public static int DoublingSteps(long target)
    {
        int steps = 0;
        long value = 1;
        while (value < target)
        {
            value *= 2;
            steps++;
        }
        return steps;
    }

    public static List<List<T>> AllSubsets<T>(
        IEnumerable<T> items
    )
    {
        var subsets = new List<List<T>> { new() };
        foreach (T item in items)
        {
            int count = subsets.Count;
            for (int i = 0; i < count; i++)
                subsets.Add([.. subsets[i], item]);
        }
        return subsets;
    }
}
