using System.Diagnostics;

namespace Dsa.Chapter02;
/// <summary>
/// Tools to measure running time experimentally.
/// </summary>
public static class Timing
{
    /// <summary>
    /// Runs the action several times and returns the best time
    /// in seconds.
    /// </summary>
    public static double TimeIt(Action action, int repeat = 5)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(repeat, 1);
        double best = double.MaxValue;
        for (int i = 0; i < repeat; i++)
        {
            long start = Stopwatch.GetTimestamp();
            action();
            best = Math.Min(
                best,
                Stopwatch.GetElapsedTime(start).TotalSeconds
            );
        }
        return best;
    }
    /// <summary>
    /// Times the algorithm on sizes start, 2*start, 4*start...
    /// and returns T(2n) / T(n).
    /// </summary>
    public static List<double> DoublingRatios(
        Action<int[]> algorithm,
        int start,
        int rounds
    )
    {
        var ratios = new List<double>();
        int[] first = Enumerable.Range(0, start).ToArray();
        double previous = TimeIt(() => algorithm(first));
        int n = start;
        for (int round = 0; round < rounds; round++)
        {
            n *= 2;
            int[] data = Enumerable.Range(0, n).ToArray();
            double current = TimeIt(() => algorithm(data));
            ratios.Add(current / previous);
            previous = current;
        }
        return ratios;
    }
}
