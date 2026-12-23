namespace Dsa.Chapter02.Solutions;

/// <summary>Section 2.2: measuring with a stopwatch.</summary>
public static class Section2
{
    public static List<(
        int N,
        double Seconds
    )> MeasureLinearSearch(IEnumerable<int> sizes)
    {
        var results = new List<(int, double)>();
        foreach (int n in sizes)
        {
            int[] data = Enumerable.Range(0, n).ToArray();
            // worst case: not found
            double seconds = Timing.TimeIt(() =>
                Algorithms.LinearSearch(data, -1)
            );
            results.Add((n, seconds));
        }
        return results;
    }
}
