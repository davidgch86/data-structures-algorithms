using Dsa.Chapter05;
using Dsa.Chapter05.Solutions;

namespace Dsa.Chapter05.Tests;

public class DivideAndConquerTests
{
    private static int BruteMaxSubarray(int[] values)
    {
        int best = int.MinValue;
        for (int i = 0; i < values.Length; i++)
        {
            int sum = 0;
            for (int j = i; j < values.Length; j++)
                best = Math.Max(best, sum += values[j]);
        }
        return best;
    }

    [Fact]
    public void MaxValueMatchesLinq()
    {
        var rng = new Random(1);
        for (int round = 0; round < 20; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(1, 40))
                .Select(_ => rng.Next(-100, 101))
                .ToArray();
            Assert.Equal(
                values.Max(),
                DivideAndConquer.MaxValue(values)
            );
        }
    }

    [Fact]
    public void BinarySearchFindsEveryValueAndMissesTheRest()
    {
        int[] values = Enumerable
            .Range(0, 34)
            .Select(i => i * 3)
            .ToArray();
        for (int i = 0; i < values.Length; i++)
            Assert.Equal(
                i,
                DivideAndConquer.BinarySearch(values, values[i])
            );
        foreach (int missing in new[] { -1, 1, 50, 100 })
            Assert.Equal(
                -1,
                DivideAndConquer.BinarySearch(values, missing)
            );
        Assert.Equal(-1, DivideAndConquer.BinarySearch([], 5));
    }

    [Fact]
    public void FastPowerMatchesRepeatedMultiplication()
    {
        foreach (long b in new long[] { 0, 1, 2, 3, -2, 10 })
        {
            long expected = 1;
            for (int e = 0; e < 18; e++)
            {
                Assert.Equal(
                    expected,
                    DivideAndConquer.FastPower(b, e)
                );
                expected *= b;
            }
        }
    }

    [Fact]
    public void HanoiHas2ToTheNMinus1ValidMoves()
    {
        for (int n = 0; n <= 10; n++)
        {
            var moves = DivideAndConquer.Hanoi(
                n,
                "A",
                "C",
                "B"
            );
            Assert.Equal((1 << n) - 1, moves.Count);
            Assert.True(Section4.IsValidSolution(n, moves));
        }
    }

    [Fact]
    public void MergeAndMergeSort()
    {
        Assert.Empty(DivideAndConquer.Merge([], []));
        Assert.Equal(
            [1, 1, 1, 2, 5],
            DivideAndConquer.Merge([1, 1, 5], [1, 2])
        );
        var rng = new Random(2);
        for (int round = 0; round < 20; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(0, 60))
                .Select(_ => rng.Next(-50, 51))
                .ToArray();
            Assert.Equal(
                values.Order(),
                DivideAndConquer.MergeSort(values)
            );
        }
    }

    [Fact]
    public void MaxSubarrayMatchesBruteForce()
    {
        var rng = new Random(3);
        for (int round = 0; round < 30; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(1, 25))
                .Select(_ => rng.Next(-20, 21))
                .ToArray();
            Assert.Equal(
                BruteMaxSubarray(values),
                DivideAndConquer.MaxSubarray(values)
            );
        }
        Assert.Equal(
            -2,
            DivideAndConquer.MaxSubarray([-5, -2, -8])
        );
    }

    [Fact]
    public void EmptyListIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            DivideAndConquer.MaxValue([])
        );
        Assert.Throws<ArgumentException>(() =>
            DivideAndConquer.MaxSubarray([])
        );
        Assert.Equal(-3, DivideAndConquer.MaxValue([-3]));
        Assert.Equal(-3, DivideAndConquer.MaxSubarray([-3]));
    }

    [Fact]
    public void FastPowerThrowsWhenTheResultDoesNotFit()
    {
        Assert.Throws<OverflowException>(
            () => DivideAndConquer.FastPower(2, 64)
        );
        Assert.Throws<OverflowException>(
            () => DivideAndConquer.FastPower(3, 50)
        );
    }

    [Fact]
    public void NegativeExponentsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DivideAndConquer.FastPower(2, -1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section3.PowerMod(2, -1, 7)
        );
    }
}
