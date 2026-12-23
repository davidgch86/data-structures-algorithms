using Dsa.Chapter04;

namespace Dsa.Chapter04.Tests;

public class GreedyBacktrackingTests
{
    private static readonly Item[] Tools =
    [
        new("drill", 8, 56),
        new("saw", 15, 90),
        new("toolbox", 25, 125),
    ];

    [Fact]
    public void GreedyChangeWithColones()
    {
        Assert.Equal(
            1385,
            Greedy.GreedyChange(1385, Greedy.Colones).Sum()
        );
        Assert.Empty(Greedy.GreedyChange(0, Greedy.Colones));
        Assert.Throws<ArgumentException>(() =>
            Greedy.GreedyChange(3, Greedy.Colones)
        );
    }

    [Fact]
    public void GreedyIsOptimalForColones()
    {
        for (int amount = 0; amount < 1000; amount += 5)
            Assert.Equal(
                Backtracking
                    .MinCoins(amount, Greedy.Colones)!
                    .Count,
                Greedy
                    .GreedyChange(amount, Greedy.Colones)
                    .Count
            );
    }

    [Fact]
    public void MinCoins()
    {
        Assert.Equal(
            [3, 3],
            Backtracking.MinCoins(6, [4, 3, 1])
        );
        Assert.Null(Backtracking.MinCoins(7, [2, 4]));
        Assert.Empty(Backtracking.MinCoins(0, [1])!);
    }

    [Fact]
    public void SelectMeetingsKeepsTheMaximumWithoutOverlaps()
    {
        Meeting[] meetings =
        [
            new("a", 1, 3),
            new("b", 2, 5),
            new("c", 0, 7),
            new("d", 4, 6),
            new("e", 3, 8),
            new("f", 5, 9),
            new("g", 6, 10),
            new("h", 9, 12),
        ];
        var chosen = Greedy.SelectMeetings(meetings);
        Assert.Equal(3, chosen.Count);
        Assert.All(chosen.Zip(chosen.Skip(1)), pair =>
            Assert.True(pair.First.End <= pair.Second.Start)
        );
    }

    [Fact]
    public void FractionalKnapsack()
    {
        Assert.Equal(231, Greedy.FractionalKnapsack(Tools, 40));
        Assert.Equal(0, Greedy.FractionalKnapsack(Tools, 0));
        Assert.Equal(
            271,
            Greedy.FractionalKnapsack(Tools, 100)
        );
    }

    [Fact]
    public void Greedy01IsNotOptimalButBacktrackingIs()
    {
        Assert.Equal(
            146,
            Greedy.GreedyKnapsack01(Tools, 40).Sum(i => i.Value)
        );
        var (value, chosen) = Backtracking.Knapsack(Tools, 40);
        Assert.Equal(215, value);
        Assert.True(chosen.Sum(i => i.Weight) <= 50);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(8)]
    public void NQueensFindsAValidBoard(int n)
    {
        var columns = Backtracking.NQueens(n)!;
        Assert.Equal(n, columns.Count);
        for (int a = 0; a < n; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                Assert.NotEqual(columns[a], columns[b]);
                Assert.NotEqual(
                    b - a,
                    Math.Abs(columns[a] - columns[b])
                );
            }
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void NQueensWithoutSolution(int n) =>
        Assert.Null(Backtracking.NQueens(n));

    [Fact]
    public void GreedyChangeRejectsZeroCoin() =>
        Assert.Throws<ArgumentException>(
            () => Greedy.GreedyChange(5, [0, 1])
        );
}
