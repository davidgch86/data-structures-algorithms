namespace Dsa.Chapter11.Solutions;

/// <summary>Section 11.5: comparing the methods.</summary>
public static class Section5
{
    /// <summary>
    /// Comparisons on an already sorted list and on a reversed
    /// one.
    /// </summary>
    public static (int Best, int Worst) BestAndWorst(
        Func<IList<int>, SortStats> sort,
        int n
    ) =>
        (
            sort([.. Enumerable.Range(0, n)]).Comparisons,
            sort([
                .. Enumerable.Range(1, n).Reverse(),
            ]).Comparisons
        );
    /// <summary>
    /// Name of the method with the fewest moves on a random
    /// list without repeated values.
    /// </summary>
    public static string FewestMoves(int n, int seed)
    {
        int[] data =
        [
            .. new Random(seed)
                .GetItems(
                    Enumerable.Range(0, 10 * n).ToArray(),
                    10 * n
                )
                .Distinct()
                .Take(n),
        ];
        return Measure
            .Sorts.MinBy(pair => pair.Value([.. data]).Moves)
            .Key;
    }
}
