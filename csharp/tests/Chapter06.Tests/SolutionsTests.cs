using Dsa.Chapter06.Solutions;

namespace Dsa.Chapter06.Tests;

public class SolutionsTests
{
    [Fact]
    public void ClimbStairsAndTribonacci()
    {
        for (int n = 0; n < 30; n++)
        {
            Assert.Equal(
                DynamicProgramming.FibonacciTable(n + 1),
                Section1.ClimbStairs(n)
            );
            Assert.Equal(
                Section1.ClimbStairs(n),
                Section2.ClimbStairsTable(n)
            );
        }
        Assert.Equal(
            [0L, 0, 1, 1, 2, 4, 7, 13, 24, 44],
            Enumerable.Range(0, 10).Select(Section1.Tribonacci)
        );
    }

    [Fact]
    public void MaxNonAdjacentSum()
    {
        Assert.Equal(0, Section2.MaxNonAdjacentSum([]));
        Assert.Equal(
            18,
            Section2.MaxNonAdjacentSum([4, 10, 3, 1, 8])
        );
        Assert.Equal(
            10,
            Section2.MaxNonAdjacentSum([5, 1, 1, 5])
        );
    }

    [Fact]
    public void CoinWaysAndList()
    {
        Assert.Equal(6, Section3.CoinWays(100, [10, 25, 50]));
        Assert.Equal(1, Section3.CoinWays(0, [3]));
        Assert.Equal(0, Section3.CoinWays(3, [2]));
        Assert.Equal(
            [3, 3],
            Section3.MinCoinsList(6, [4, 3, 1])!.Order()
        );
        Assert.Null(Section3.MinCoinsList(7, [2, 4]));
    }

    [Fact]
    public void GridSolutions()
    {
        Assert.Equal(
            2,
            Section4.GridPathsBlocked(
                new int[,]
                {
                    { 0, 0, 0 },
                    { 0, 1, 0 },
                    { 0, 0, 0 },
                }
            )
        );
        Assert.Equal(
            0,
            Section4.GridPathsBlocked(
                new int[,]
                {
                    { 1, 0 },
                    { 0, 0 },
                }
            )
        );
        Assert.Equal(
            11,
            Section4.MinPathSum(
                new int[,]
                {
                    { 2, 4, 1 },
                    { 3, 1, 6 },
                    { 5, 2, 3 },
                }
            )
        );
    }

    [Fact]
    public void KnapsackVariants()
    {
        int[] weights = [8, 15, 25],
            values = [56, 90, 125];
        Assert.Equal(
            215,
            Section5.KnapsackOneRow(weights, values, 40)
        );
        Assert.Equal(
            336,
            Section5.UnboundedKnapsack(weights, values, 50)
        );
        Assert.Equal(
            15,
            Section5.UnboundedKnapsack([3], [5], 10)
        );
    }

    [Fact]
    public void LcsSolutions()
    {
        Assert.Equal(
            4,
            Section6.LcsLength("GATTACA", "TACCAGA")
        );
        Assert.Equal(
            "PINT",
            Section6.LongestCommonSubstring(
                "CARPINTERO",
                "PINTORESCO"
            )
        );
        Assert.Equal(
            "",
            Section6.LongestCommonSubstring("ABC", "XYZ")
        );
    }

    [Fact]
    public void SnakeTopDownMatchesBottomUp()
    {
        var rng = new Random(2);
        for (int round = 0; round < 20; round++)
        {
            var grid = new int[5, 5];
            for (int r = 0; r < 5; r++)
            for (int c = 0; c < 5; c++)
                grid[r, c] = rng.Next(1, 5);
            Assert.Equal(
                DynamicProgramming.LongestSnake(grid).Count,
                Section7.LongestSnakeLength(grid)
            );
        }
    }

    [Fact]
    public void ChallengesWork()
    {
        Assert.Equal(
            3,
            Challenges.EditDistance("casa", "calle")
        );
        Assert.Equal(3, Challenges.EditDistance("", "abc"));
        Assert.Equal(
            4,
            Challenges.LongestIncreasingSubsequence([
                7,
                2,
                8,
                4,
                5,
                1,
                9,
                6,
            ])
        );
        Assert.Equal(
            6,
            Challenges.FirstGreedyFailureDp([4, 3, 1], 100)
        );
        Assert.Equal(
            14,
            Challenges.FirstGreedyFailureDp([1, 7, 10], 100)
        );
        int[] colones =
        [
            5,
            10,
            25,
            50,
            100,
            500,
            1000,
            2000,
            5000,
            10000,
            20000,
            50000,
        ];
        Assert.Null(
            Challenges.FirstGreedyFailureDp(colones, 100_000)
        );
    }

    [Theory]
    [InlineData(4, 3)]
    [InlineData(5, 3)]
    [InlineData(9, 8)]
    [InlineData(4, 3, 1)]
    [InlineData(5, 2, 1)]
    public void BothGreedyChecksAgree(params int[] coins)
    {
        Assert.Equal(
            Dsa.Chapter04.Solutions.Section4.FirstGreedyFailure(
                coins,
                40
            ),
            Challenges.FirstGreedyFailureDp(coins, 40)
        );
    }

    [Fact]
    public void GreedyCanGetStuck()
    {
        // greedy takes a 4 and cannot pay the other 2
        Assert.Equal(
            6,
            Challenges.FirstGreedyFailureDp([4, 3], 20)
        );
    }

    [Fact]
    public void InvalidInputsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DynamicProgramming.FibonacciTable(-5)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section1.ClimbStairs(-3)
        );
        Assert.Throws<ArgumentException>(
            () => Section3.CoinWays(5, [0, 1])
        );
    }
}
