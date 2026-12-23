// Usage snippets that appear in chapter 2 of the book.
using Dsa.Chapter02;

Console.WriteLine(Algorithms.FindMax([3, 9, 2, 7]));
// 9

// 1, 2, ..., 1 000 000
int[] numbers = Enumerable.Range(1, 1_000_000).ToArray();
Console.WriteLine(Algorithms.LinearSearch(numbers, 999_999));
// 999998
Console.WriteLine(Algorithms.BinarySearch(numbers, 999_999));
// 999998

// Section 2.3: counting comparisons in the worst case
foreach (int n in new[] { 10, 100, 1000 })
{
    int[] data = Enumerable.Range(0, n).ToArray();
    Console.WriteLine(
        $"{n} {StepCounting.LinearSearchComparisons(data, -1)} "
            + $"{StepCounting.HasDuplicatesComparisons(data)}"
    );
}
// 10 10 45
// 100 100 4950
// 1000 1000 499500

// Section 2.6: halving a million
Console.WriteLine(StepCounting.HalvingSteps(1_000_000));
// 19
Console.WriteLine(
    StepCounting.BinarySearchComparisons(numbers, -1)
);
// 19

var row = Growth.GrowthRow(1000);
Console.WriteLine(
    $"{Math.Round(row["log n"])} {row["n"]} {row["n^2"]}"
);
// 10 1000 1000000
