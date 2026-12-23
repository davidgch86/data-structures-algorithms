using Dsa.Chapter11;

namespace Dsa.Chapter12.Tests;

public class SortingTests
{
    private sealed record Card(int Rank, string Suit)
        : IComparable<Card>
    {
        public int CompareTo(Card? other) =>
            Rank.CompareTo(other!.Rank);
    }

    public static TheoryData<string> Names =>
        [.. Measure.Sorts.Keys];

    [Theory]
    [MemberData(nameof(Names))]
    public void EveryMethodSorts(string name)
    {
        var rng = new Random(12);
        foreach (int n in new[] { 0, 1, 2, 3, 10, 100, 257 })
        {
            int[][] inputs =
            [
                [
                    .. Enumerable
                        .Range(0, n)
                        .Select(_ => rng.Next(10)),
                ],
                [.. Enumerable.Range(0, n)],
                [.. Enumerable.Range(0, n).Reverse()],
            ];
            foreach (int[] data in inputs)
            {
                int[] items = [.. data];
                Measure.Sorts[name](items);
                Assert.Equal(data.Order(), items);
            }
        }
    }

    [Fact]
    public void MergeSortIsStableAndNLogN()
    {
        Card[] cards =
        [
            new(2, "a"),
            new(1, "b"),
            new(2, "c"),
            new(1, "d"),
        ];
        EfficientSorts.MergeSort(cards);
        Assert.Equal(
            ["b", "d", "a", "c"],
            cards.Select(c => c.Suit)
        );
        Assert.True(
            EfficientSorts
                .MergeSort<int>([
                    .. Enumerable.Range(1, 1024).Reverse(),
                ])
                .Comparisons
                <= 10 * 1024
        );
        Assert.True(
            EfficientSorts
                .Quicksort<int>([.. Enumerable.Range(0, 2000)])
                .Comparisons
                < 15 * 2000
        );
    }

    [Fact]
    public void HeapPopsInOrder()
    {
        var rng = new Random(3);
        int[] values =
        [
            .. Enumerable
                .Range(0, 300)
                .Select(_ => rng.Next(-50, 51)),
        ];
        var heap = new BinaryHeap<int>();
        foreach (int v in values)
            heap.Push(v);
        Assert.Equal(values.Min(), heap.Peek());
        Assert.Equal(
            values.Order(),
            Enumerable.Range(0, 300).Select(_ => heap.Pop())
        );
        Assert.Throws<InvalidOperationException>(() =>
            heap.Pop()
        );
        Assert.Throws<InvalidOperationException>(() =>
            heap.Peek()
        );
    }

    [Fact]
    public void HeapJobQueueKeepsArrivalOrderOnTies()
    {
        var jobs = new HeapJobQueue();
        for (int i = 0; i < 10; i++)
            jobs.Enqueue($"J{i}", 1);
        Assert.Equal(
            Enumerable.Range(0, 10).Select(i => $"J{i}"),
            Enumerable.Range(0, 10).Select(_ => jobs.Dequeue())
        );
        Assert.True(jobs.IsEmpty);
    }

    [Fact]
    public void RadixSorts()
    {
        var rng = new Random(5);
        int[] data =
        [
            .. Enumerable
                .Range(0, 500)
                .Select(_ => rng.Next(100_000)),
        ];
        int[] items = [.. data];
        Radix.RadixSort(items);
        Assert.Equal(data.Order(), items);
        Assert.Equal(0, Radix.RadixSort([0, 0]));
        Assert.Throws<ArgumentException>(() =>
            Radix.RadixSort([3, -1])
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void QuicksortSurvivesManyRepeatedValues(
        int different
    )
    {
        int[] items =
        [
            .. Enumerable
                .Range(0, 3000)
                .Select(i => i % different),
        ];
        int[] expected = [.. items.Order()];
        EfficientSorts.Quicksort(items);
        Assert.Equal(expected, items);
    }
}
