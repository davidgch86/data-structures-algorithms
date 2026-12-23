namespace Dsa.Chapter07.Solutions;

/// <summary>Section 7.4: Las Vegas algorithms.</summary>
public static class Section4
{
    /// <summary>
    /// Average number of Las Vegas attempts needed to place n
    /// queens.
    /// </summary>
    public static double AverageAttempts(
        int n,
        int trials,
        Random rng
    ) =>
        Enumerable
            .Range(0, trials)
            .Average(_ =>
                Probabilistic.SolveQueens(n, rng).Attempts
            );
    /// <summary>
    /// Half of the list is the same value: pick random pairs
    /// until two equal ones meet.
    /// </summary>
    public static int FindRepeated(
        IReadOnlyList<int> values,
        Random rng
    )
    {
        if (values.Distinct().Count() == values.Count)
            throw new ArgumentException("No value repeats.");
        while (true)
        {
            int i = rng.Next(values.Count),
                j = rng.Next(values.Count);
            if (i != j && values[i] == values[j])
                return values[i];
        }
    }
}
