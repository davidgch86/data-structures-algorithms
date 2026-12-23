// Usage snippets that appear in chapter 12 of the book.
using Dsa.Chapter11;
using Dsa.Chapter12;

int[] scores = [45, 12, 30, 8, 51, 27, 19];
Console.WriteLine(
    $"{EfficientSorts.MergeSort(scores).Comparisons} "
        + $"{string.Join(", ", scores)}"
);
// 14 8, 12, 19, 27, 30, 45, 51

int[] ages = [31, 18, 25, 40, 22];
EfficientSorts.Quicksort(ages);
Console.WriteLine(string.Join(", ", ages));
// 18, 22, 25, 31, 40

var heap = new BinaryHeap<int>();
foreach (int n in new[] { 5, 3, 8, 1 })
    heap.Push(n);
Console.WriteLine(
    string.Join(
        ", ",
        Enumerable.Range(0, 4).Select(_ => heap.Pop())
    )
);
// 1, 3, 5, 8

var jobs = new HeapJobQueue();
foreach (
    var (name, priority) in new[]
    {
        ("T1", 3),
        ("T2", 100),
        ("T3", 99),
        ("T4", 3),
        ("T5", 1000),
    }
)
    jobs.Enqueue(name, priority);
Console.WriteLine(
    string.Join(
        ", ",
        Enumerable.Range(0, 5).Select(_ => jobs.Dequeue())
    )
);
// T5, T2, T3, T1, T4

int[] codes = [170, 45, 75, 90, 802, 24, 2, 66];
Console.WriteLine(
    $"{Radix.RadixSort(codes)} {string.Join(", ", codes)}"
);
// 3 2, 24, 45, 66, 75, 90, 170, 802

int[] data = [.. Enumerable.Range(1, 5_000)];
new Random(2026).Shuffle(data);
foreach (
    Measurement m in Dsa.Chapter12.Measure.CompareSorts(data)
)
    Console.WriteLine(
        $"{m.Name, -10}{m.Comparisons, 12:N0}"
            + $"{m.Time.TotalSeconds, 10:F3} s"
    );
