using System.Diagnostics;

namespace Dsa.Chapter11;

public sealed record Measurement(
    string Name,
    int Comparisons,
    int Moves,
    TimeSpan Time
);

/// <summary>
/// Run several sorting methods on the same data and compare
/// their work.
/// </summary>
public static class Measure
{
    public static readonly IReadOnlyDictionary<
        string,
        Func<IList<int>, SortStats>
    > Sorts = new Dictionary<
        string,
        Func<IList<int>, SortStats>
    >
    {
        ["bubble"] = ElementarySorts.BubbleSort,
        ["improved bubble"] =
            ElementarySorts.ImprovedBubbleSort,
        ["sinking"] = ElementarySorts.SinkingSort,
        ["selection"] = ElementarySorts.SelectionSort,
        ["counting selection"] =
            ElementarySorts.CountingSelectionSort,
        ["insertion"] = ElementarySorts.InsertionSort,
    };

    /// <summary>
    /// Sort a copy of data, so every method gets exactly the
    /// same input.
    /// </summary>
    public static Measurement Run(
        string name,
        Func<IList<int>, SortStats> sort,
        int[] data
    )
    {
        int[] items = [.. data];
        var watch = Stopwatch.StartNew();
        SortStats stats = sort(items);
        watch.Stop();
        Debug.Assert(
            items.SequenceEqual(data.Order()),
            $"{name} did not sort"
        );
        return new Measurement(
            name,
            stats.Comparisons,
            stats.Moves,
            watch.Elapsed
        );
    }

    public static List<Measurement> CompareSorts(int[] data) =>
        [
            .. Sorts.Select(pair =>
                Run(pair.Key, pair.Value, data)
            ),
        ];
}
