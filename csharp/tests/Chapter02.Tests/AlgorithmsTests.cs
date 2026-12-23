using Dsa.Chapter02;

namespace Dsa.Chapter02.Tests;

public class AlgorithmsTests
{
    [Fact]
    public void FindMax()
    {
        Assert.Equal(9, Algorithms.FindMax([3, 9, 2, 7]));
        Assert.Equal(-5, Algorithms.FindMax([-5]));
        Assert.Throws<ArgumentException>(() =>
            Algorithms.FindMax([])
        );
    }

    [Fact]
    public void SearchesFindEveryPosition()
    {
        int[] items = [2, 4, 6, 8, 10];
        for (int i = 0; i < items.Length; i++)
        {
            Assert.Equal(
                i,
                Algorithms.LinearSearch(items, items[i])
            );
            Assert.Equal(
                i,
                Algorithms.BinarySearch(items, items[i])
            );
        }
        Assert.Equal(-1, Algorithms.LinearSearch(items, 5));
        Assert.Equal(-1, Algorithms.BinarySearch(items, 5));
        Assert.Equal(-1, Algorithms.BinarySearch([], 1));
    }

    [Fact]
    public void DuplicateChecksAgree()
    {
        Assert.True(Algorithms.HasDuplicates([1, 2, 3, 2]));
        Assert.True(Algorithms.HasDuplicatesFast([1, 2, 3, 2]));
        Assert.False(Algorithms.HasDuplicates([1, 2, 3]));
        Assert.False(Algorithms.HasDuplicatesFast([]));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void ComparisonCountsMatchTheFormulas(int n)
    {
        int[] data = Enumerable.Range(0, n).ToArray();
        Assert.Equal(
            n,
            StepCounting.LinearSearchComparisons(data, -1)
        );
        Assert.Equal(
            (long)n * (n - 1) / 2,
            StepCounting.HasDuplicatesComparisons(data)
        );
    }

    [Fact]
    public void BinarySearchComparisonsGrowLikeLog()
    {
        Assert.True(
            StepCounting.BinarySearchComparisons(
                Enumerable.Range(0, 1_000_000).ToArray(),
                -1
            ) <= 20
        );
        Assert.Equal(
            1,
            StepCounting.BinarySearchComparisons([1, 2, 3], 2)
        );
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(8, 3)]
    [InlineData(12, 3)]
    [InlineData(1_000_000, 19)]
    public void HalvingSteps(long n, int steps) =>
        Assert.Equal(steps, StepCounting.HalvingSteps(n));

    [Fact]
    public void GrowthRow()
    {
        var row = Growth.GrowthRow(16);
        Assert.Equal(4, row["log n"]);
        Assert.Equal(64, row["n log n"]);
        Assert.Equal(65536, row["2^n"]);
    }

    [Fact]
    public void DoublingRatiosHasOneRatioPerRound()
    {
        var ratios = Timing.DoublingRatios(
            d => Array.Sort(d),
            1000,
            3
        );
        Assert.Equal(3, ratios.Count);
        Assert.All(ratios, r => Assert.True(r > 0));
    }

    [Fact]
    public void TimeItRejectsZeroRepeats() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Timing.TimeIt(() => { }, repeat: 0)
        );
}
