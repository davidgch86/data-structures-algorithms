using Dsa.Chapter02;
using Dsa.Chapter02.Solutions;

namespace Dsa.Chapter02.Tests;

public class SolutionsTests
{
    [Fact]
    public void FindMinMax()
    {
        Assert.Equal((2, 9), Section1.FindMinMax([3, 9, 2, 7]));
        Assert.Equal((5, 5), Section1.FindMinMax([5]));
        Assert.Throws<ArgumentException>(() =>
            Section1.FindMinMax([])
        );
    }

    [Fact]
    public void SecondLargest()
    {
        Assert.Equal(7, Section1.SecondLargest([3, 9, 2, 7]));
        Assert.Equal(4, Section1.SecondLargest([9, 9, 4]));
        Assert.Throws<ArgumentException>(() =>
            Section1.SecondLargest([5, 5])
        );
    }

    [Fact]
    public void MeasureLinearSearch()
    {
        var results = Section2.MeasureLinearSearch([100, 1000]);
        Assert.Equal([100, 1000], results.Select(r => r.N));
        Assert.All(results, r => Assert.True(r.Seconds >= 0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(57)]
    public void PairChecks(int n) =>
        Assert.Equal(
            Section3.PairChecksFormula(n),
            Section3.CountPairChecks(n)
        );

    [Theory]
    [InlineData(0, 0)]
    [InlineData(7, 1)]
    [InlineData(10, 2)]
    [InlineData(4096, 4)]
    [InlineData(1_000_000, 7)]
    public void DigitLoopSteps(int n, int steps) =>
        Assert.Equal(steps, Section3.DigitLoopSteps(n));

    [Fact]
    public void FindN0ForTheBookExample()
    {
        Assert.Equal(
            1,
            Section5.FindN0(n => 3 * n + 2, n => n, 5)
        );
        Assert.Equal(
            2,
            Section5.FindN0(n => 3 * n + 2, n => n, 4)
        );
        Assert.Null(
            Section5.FindN0(
                n => n * n,
                n => n,
                100,
                limit: 1000
            )
        );
    }

    [Fact]
    public void DoublingSteps()
    {
        Assert.Equal(0, Section6.DoublingSteps(1));
        Assert.Equal(20, Section6.DoublingSteps(1_000_000));
    }

    [Fact]
    public void AllSubsets()
    {
        var subsets = Section6.AllSubsets(["a", "b", "c"]);
        Assert.Equal(8, subsets.Count);
        Assert.Contains(subsets, s => s.Count == 0);
        Assert.Contains(subsets, s =>
            s.SequenceEqual(["a", "b", "c"])
        );
    }

    [Fact]
    public void CommonElementsVersionsAgree()
    {
        int[] a = [5, 1, 9, 3];
        List<int> b = [3, 4, 5];
        Assert.Equal([5, 3], Section8.CommonElements(a, b));
        Assert.Equal([5, 3], Section8.CommonElementsSlow(a, b));
    }

    [Fact]
    public void HasPairWithSum()
    {
        Assert.True(
            Section8.HasPairWithSum([1, 3, 4, 6, 9], 10)
        );
        Assert.False(
            Section8.HasPairWithSum([1, 3, 4, 6, 9], 2)
        );
        Assert.False(Section8.HasPairWithSum([], 0));
    }

    [Fact]
    public void CompareDuplicateChecksShape()
    {
        var ratios = Section9.CompareDuplicateChecks(
            start: 100,
            rounds: 2
        );
        Assert.Equal(2, ratios["HasDuplicates"].Count);
        Assert.Equal(2, ratios["HasDuplicatesFast"].Count);
    }

    [Fact]
    public void TimingTable()
    {
        var algorithms = new Dictionary<string, Action<int[]>>
        {
            ["search"] = d => Algorithms.LinearSearch(d, -1),
            ["dups"] = d => Algorithms.HasDuplicates(d),
        };
        var rows = Challenges.TimingTable(
            algorithms,
            [50, 100]
        );
        Assert.Equal([50.0, 100.0], rows.Select(r => r["n"]));
        Assert.Equal(3, rows[0].Count);
    }

    [Fact]
    public void Crossover()
    {
        Assert.Equal(
            101,
            Challenges.Crossover(n => n * n, n => 100 * n)
        );
        Assert.Equal(
            10,
            Challenges.Crossover(
                n => Math.Pow(2, n),
                n => n * n * n,
                limit: 100
            )
        );
    }

    [Fact]
    public void HasPairWithSumDoesNotOverflow()
    {
        Assert.True(
            Section8.HasPairWithSum(
                [1_000_000_000, 1_100_000_000, 2_000_000_000],
                2_100_000_000
            )
        );
    }
}
