using Dsa.Chapter12.Solutions;

namespace Dsa.Chapter12.Tests;

public class SolutionsTests
{
    private static IEnumerable<int[]> RandomLists()
    {
        var rng = new Random(9);
        foreach (int n in new[] { 0, 1, 2, 7, 33, 100 })
            yield return
            [
                .. Enumerable
                    .Range(0, n)
                    .Select(_ => rng.Next(21)),
            ];
    }

    [Fact]
    public void Section1Works()
    {
        Assert.Equal([10, 5, 2, 1], Section1.ShellGaps(20));
        foreach (int[] data in RandomLists())
        {
            int[] items = [.. data];
            Section1.ShellSortWithGaps(
                items,
                Section1.ShellGaps(items.Length)
            );
            Assert.Equal(data.Order(), items);
        }
        Assert.True(Section1.IsHSorted<int>([1, 0, 2, 1], 2));
        Assert.Throws<ArgumentException>(() =>
            Section1.ShellSortWithGaps<int>([1], [2])
        );
    }

    [Fact]
    public void Section2Works()
    {
        foreach (int[] data in RandomLists())
        {
            int[] items = [.. data];
            Section2.BottomUpMergeSort(items);
            Assert.Equal(data.Order(), items);
        }
        var runs = Section2.NaturalRuns([1, 2, 5, 3, 4, 0]);
        Assert.Equal([3, 2, 1], runs.Select(r => r.Count));
    }

    [Fact]
    public void Section3Works()
    {
        int[] items = [3, 1, 3, 5, 3, 0];
        var (lt, gt) = Section3.ThreeWayPartition(items, 3);
        Assert.Equal([0, 1], items[..lt].Order());
        Assert.Equal([3, 3, 3], items[lt..gt]);
        Assert.Equal([5], items[gt..]);
        foreach (int[] data in RandomLists())
        {
            int[] copy = [.. data];
            Section3.ThreeWayQuicksort(copy);
            Assert.Equal(data.Order(), copy);
        }
    }

    [Fact]
    public void Section4Works()
    {
        Assert.Equal(
            [9, 7],
            Section4.KLargest([4, 1, 9, 7, 3], 2)
        );
        Assert.Equal([4, 1], Section4.KLargest([4, 1], 5));
        Assert.Empty(Section4.KLargest([4], 0));
        Assert.Equal(
            [0, 1, 2, 3, 4, 9, 10],
            Section4.MergeKSorted([
                [1, 4, 9],
                [2, 3],
                [],
                [0, 10],
            ])
        );
    }

    [Fact]
    public void Section5Works()
    {
        Assert.True(Section5.IsMaxHeap<int>([9, 5, 8, 1, 2]));
        Assert.False(Section5.IsMaxHeap<int>([1, 5]));
        foreach (int[] data in RandomLists())
            Assert.Equal(
                data.Order(),
                Section5.HeapSortWithHeap(data)
            );
    }

    [Fact]
    public void Section6Works()
    {
        Assert.Equal(
            [0, 1, 2, 3, 3],
            Section6.CountingSort([3, 0, 2, 3, 1], 3)
        );
        Assert.Equal(
            ["ace", "bad", "cab", "dab", "dad", "ebb", "fad"],
            Section6.RadixSortWords([
                "dab",
                "cab",
                "fad",
                "bad",
                "dad",
                "ebb",
                "ace",
            ])
        );
        Assert.Throws<ArgumentException>(() =>
            Section6.RadixSortWords(["ab", "abc"])
        );
    }

    [Fact]
    public void Section7Works()
    {
        Assert.Equal(
            ["the", "and"],
            Section7.TopKFrequent(
                "the cat and the dog and the bird".Split(' '),
                2
            )
        );
        Assert.Equal(
            ["T5", "T2", "T3", "T1", "T4"],
            Section7.Schedule([
                ("T1", 3),
                ("T2", 100),
                ("T3", 99),
                ("T4", 3),
                ("T5", 1000),
            ])
        );
    }

    [Fact]
    public void ChallengesWork()
    {
        var running = new RunningMedian();
        var medians = new List<double>();
        foreach (int v in new[] { 5, 15, 1, 3, 8 })
        {
            running.Add(v);
            medians.Add(running.Median());
        }
        Assert.Equal([5, 10, 5, 4, 5], medians);
        Assert.Throws<InvalidOperationException>(() =>
            new RunningMedian().Median()
        );
        Assert.Equal(
            [1, 2, 3, 4, 5, 6],
            Challenges.SortNearlySorted([2, 1, 3, 5, 4, 6], 1)
        );
        foreach (int[] data in RandomLists())
        {
            List<int> items = [.. data];
            Challenges.HybridQuicksort(items, cutoff: 4);
            Assert.Equal(data.Order(), items);
        }
        // exactly cutoff items, and no items with no cutoff
        List<int> three = [3, 1, 2];
        Challenges.HybridQuicksort(three, cutoff: 3);
        Assert.Equal([1, 2, 3], three);
        List<int> empty = [];
        Challenges.HybridQuicksort(empty, cutoff: 0);
        Assert.Empty(empty);
    }

    [Fact]
    public void Section6RejectsValuesOutOfRange()
    {
        Assert.ThrowsAny<Exception>(() =>
            Section6.CountingSort([-1, 2, 0], 2)
        );
        Assert.ThrowsAny<Exception>(() =>
            Section6.CountingSort([0, 3], 2)
        );
        Assert.Throws<ArgumentException>(() =>
            Section6.RadixSortWords(["a_", "aa"])
        );
    }

    [Fact]
    public void IsHSortedRejectsHZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section1.IsHSorted<int>([1, 2, 3], 0)
        );
}
