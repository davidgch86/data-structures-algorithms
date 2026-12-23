namespace Dsa.Chapter02.Solutions;

/// <summary>Chapter 2 challenges.</summary>
public static class Challenges
{
    public static List<Dictionary<string, double>> TimingTable(
        IReadOnlyDictionary<string, Action<int[]>> algorithms,
        IEnumerable<int> sizes
    )
    {
        var rows = new List<Dictionary<string, double>>();
        foreach (int n in sizes)
        {
            var row = new Dictionary<string, double>
            {
                ["n"] = n,
            };
            int[] data = Enumerable.Range(0, n).ToArray();
            foreach (var (name, algorithm) in algorithms)
                row[name] = Timing.TimeIt(() =>
                    algorithm(data)
                );
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>
    /// Smallest n where f(n) becomes larger than g(n) and stays
    /// larger up to limit.
    /// </summary>
    public static int Crossover(
        Func<double, double> f,
        Func<double, double> g,
        int limit = 1_000_000
    )
    {
        int answer = -1;
        for (int n = 1; n <= limit; n++)
        {
            if (f(n) > g(n))
            {
                if (answer == -1)
                    answer = n;
            }
            else
            {
                answer = -1;
            }
        }
        return answer;
    }
}
