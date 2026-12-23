using Dsa.Chapter04;

namespace Dsa.Chapter06.Tests;

public class DynamicProgrammingTests
{
    [Fact]
    public void FibonacciVersionsAgree()
    {
        long[] expected = [0, 1, 1, 2, 3, 5, 8, 13, 21, 34];
        for (int n = 0; n < expected.Length; n++)
        {
            Assert.Equal(
                expected[n],
                DynamicProgramming.FibonacciMemo(n)
            );
            Assert.Equal(
                expected[n],
                DynamicProgramming.FibonacciTable(n)
            );
            Assert.Equal(
                expected[n],
                DynamicProgramming.FibonacciTwoValues(n)
            );
        }
        Assert.Equal(
            2880067194370816120,
            DynamicProgramming.FibonacciTable(90)
        );
    }

    [Fact]
    public void MinCoinsMatchesBacktracking()
    {
        int[][] systems =
        [
            [4, 3, 1],
            [1, 7, 10],
            [2, 5],
            [500, 100, 50, 25, 10, 5],
        ];
        foreach (int[] coins in systems)
        {
            for (int amount = 0; amount < 40; amount++)
                Assert.Equal(
                    Backtracking.MinCoins(amount, coins)?.Count,
                    DynamicProgramming.MinCoins(amount, coins)
                );
        }
    }

    [Fact]
    public void GridPathsIsABinomial()
    {
        Assert.Equal(1, DynamicProgramming.GridPaths(1, 1));
        Assert.Equal(1, DynamicProgramming.GridPaths(1, 5));
        Assert.Equal(6, DynamicProgramming.GridPaths(3, 3));
        Assert.Equal(84, DynamicProgramming.GridPaths(4, 7));
        Assert.Equal(
            48620,
            DynamicProgramming.GridPaths(10, 10)
        );
    }

    [Fact]
    public void KnapsackMatchesBacktracking()
    {
        var rng = new Random(1);
        for (int round = 0; round < 15; round++)
        {
            Item[] items = Enumerable
                .Range(0, rng.Next(1, 10))
                .Select(k => new Item(
                    $"i{k}",
                    rng.Next(1, 13),
                    rng.Next(1, 31)
                ))
                .ToArray();
            int capacity = rng.Next(0, 31);
            var (value, chosen) = DynamicProgramming.Knapsack(
                items,
                capacity
            );
            Assert.Equal(
                Backtracking.Knapsack(items, capacity).Value,
                value
            );
            Assert.True(chosen.Sum(i => i.Weight) <= capacity);
            Assert.Equal(value, chosen.Sum(i => i.Value));
        }
    }

    [Fact]
    public void LcsAndSnake()
    {
        Assert.Equal(
            "TACA",
            DynamicProgramming.Lcs("GATTACA", "TACCAGA")
        );
        Assert.Equal("", DynamicProgramming.Lcs("", "ABC"));
        Assert.Equal(
            4,
            DynamicProgramming.Lcs("ABCBDAB", "BDCABA").Length
        );
        Assert.Equal(
            [7],
            DynamicProgramming.LongestSnake(
                new int[,]
                {
                    { 7 },
                }
            )
        );
        Assert.Single(
            DynamicProgramming.LongestSnake(
                new int[,]
                {
                    { 1, 3 },
                    { 5, 7 },
                }
            )
        );
    }

    [Fact]
    public void KnapsackRejectsFractionalWeights()
    {
        Assert.Throws<ArgumentException>(() =>
            DynamicProgramming.Knapsack(
                [new("a", 2.9, 10), new("b", 2.9, 10)],
                4
            )
        );
    }

    [Fact]
    public void FibonacciThrowsWhenTheResultDoesNotFit()
    {
        Assert.Equal(
            4660046610375530309,
            DynamicProgramming.FibonacciTwoValues(91)
        );
        Assert.Throws<OverflowException>(
            () => DynamicProgramming.FibonacciTwoValues(93)
        );
    }
}
