using Dsa.Chapter11;

namespace Dsa.Chapter12;

/// <summary>
/// Compare the elementary and the efficient sorts on the same
/// data.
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
        ["insertion"] = ElementarySorts.InsertionSort,
        ["shell"] = EfficientSorts.ShellSort,
        ["merge"] = EfficientSorts.MergeSort,
        ["quick"] = EfficientSorts.Quicksort,
        ["heap"] = EfficientSorts.HeapSort,
    };

    public static List<Measurement> CompareSorts(int[] data) =>
        [
            .. Sorts.Select(pair =>
                Chapter11.Measure.Run(
                    pair.Key,
                    pair.Value,
                    data
                )
            ),
        ];
}
