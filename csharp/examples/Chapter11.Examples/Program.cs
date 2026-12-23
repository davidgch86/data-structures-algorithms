// Usage snippets that appear in chapter 11 of the book.
using Dsa.Chapter11;

foreach (
    int[] row in ElementarySorts.SinkingPasses([5, 1, 4, 2, 3])
)
    Console.WriteLine(string.Join(", ", row));
// 1, 4, 2, 3, 5
// 1, 2, 3, 4, 5
// 1, 2, 3, 4, 5
// 1, 2, 3, 4, 5

int[] grades = [70, 95, 60, 85];
SortStats stats = ElementarySorts.SelectionSort(grades);
Console.WriteLine(
    $"{string.Join(", ", grades)} {stats.Comparisons} "
        + $"{stats.Moves}"
);
// 60, 70, 85, 95 6 3

int[] almost = [1, 2, 4, 3, 5, 6];
Console.WriteLine(
    ElementarySorts.InsertionSort(almost).Comparisons
);
// 6

int[] reversedData = [.. Enumerable.Range(1, 100).Reverse()];
foreach (Measurement m in Measure.CompareSorts(reversedData))
    Console.WriteLine(
        $"{m.Name, -20}{m.Comparisons, 6}{m.Moves, 6}"
    );
int[] sortedData = [.. Enumerable.Range(1, 100)];
foreach (Measurement m in Measure.CompareSorts(sortedData))
    Console.WriteLine(
        $"{m.Name, -20}{m.Comparisons, 6}{m.Moves, 6}"
    );
