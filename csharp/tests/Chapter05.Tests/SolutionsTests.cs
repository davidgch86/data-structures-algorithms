using Dsa.Chapter05;
using Dsa.Chapter05.Solutions;

namespace Dsa.Chapter05.Tests;

public class SolutionsTests
{
    [Fact]
    public void MinMaxAndSumHalves()
    {
        Assert.Equal((-1, 9), Section1.MinMax([4, -1, 9, 3]));
        Assert.Equal((7, 7), Section1.MinMax([7]));
        Assert.Throws<ArgumentException>(() =>
            Section1.MinMax([])
        );
        Assert.Equal(0, Section1.SumHalves([]));
        Assert.Equal(
            5050,
            Section1.SumHalves(
                Enumerable.Range(0, 101).ToList()
            )
        );
    }

    [Fact]
    public void FirstOccurrence()
    {
        int[] values = [1, 2, 2, 2, 3, 5, 5, 8];
        Assert.Equal(1, Section2.FirstOccurrence(values, 2));
        Assert.Equal(5, Section2.FirstOccurrence(values, 5));
        Assert.Equal(7, Section2.FirstOccurrence(values, 8));
        Assert.Equal(-1, Section2.FirstOccurrence(values, 4));
        Assert.Equal(
            0,
            Section2.FirstOccurrence(
                Enumerable.Repeat(7, 50).ToList(),
                7
            )
        );
    }

    [Fact]
    public void IntegerSqrt()
    {
        for (long n = 0; n < 200; n++)
            Assert.Equal(
                (long)Math.Sqrt(n),
                Section2.IntegerSqrt(n)
            );
        Assert.Equal(
            1_000_000,
            Section2.IntegerSqrt(1_000_000_000_000)
        );
        Assert.Equal(
            999_999,
            Section2.IntegerSqrt(999_999_999_999)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section2.IntegerSqrt(-1)
        );
    }

    [Fact]
    public void PowerModAndMultiplications()
    {
        Assert.Equal(
            (long)
                System.Numerics.BigInteger.ModPow(3, 200, 1000),
            Section3.PowerMod(3, 200, 1000)
        );
        Assert.Equal(0, Section3.PowerMod(5, 0, 1));
        Assert.Equal(1024, Section3.PowerMod(2, 10, 1025));
        Assert.Equal(2, Section3.Multiplications(1));
        Assert.Equal(12, Section3.Multiplications(1024));
    }

    [Fact]
    public void HanoiCountAndValidation()
    {
        Assert.Equal(
            [0UL, 1, 3, 7, 15, 31],
            Enumerable.Range(0, 6).Select(Section4.HanoiCount)
        );
        // 2^64 - 1 still fits in a ulong
        Assert.Equal(ulong.MaxValue, Section4.HanoiCount(64));
        Assert.True(
            Section4.IsValidSolution(
                3,
                DivideAndConquer.Hanoi(3, "A", "C", "B")
            )
        );
        Assert.False(
            Section4.IsValidSolution(
                2,
                [("A", "C"), ("A", "C")]
            )
        );
        Assert.False(Section4.IsValidSolution(1, [("B", "C")]));
        Assert.False(
            Section4.IsValidSolution(
                2,
                [("A", "B"), ("A", "C")]
            )
        );
    }

    [Fact]
    public void MergeSortByIsStable()
    {
        string[] words =
        [
            "pear",
            "fig",
            "apple",
            "kiwi",
            "plum",
            "date",
        ];
        Assert.Equal(
            ["fig", "pear", "kiwi", "plum", "date", "apple"],
            Section5.MergeSortBy(words, w => w.Length)
        );
        Assert.Equal(
            [0, 1, 2, 7, 8, 9],
            Section5.MergeThree([1, 7], [2, 8], [0, 9])
        );
    }

    [Fact]
    public void FibonacciMemoAndRepeats()
    {
        Assert.Equal(
            2880067194370816120,
            Section6.FibonacciMemo(90)
        );
        var counts = Section6.RepeatedSubproblems(10);
        Assert.Equal(1, counts[10]);
        Assert.Equal(34, counts[2]);
        Assert.Equal(55, counts[1]);
    }

    [Fact]
    public void MaxSubarrayRange()
    {
        Assert.Equal(
            (2, 6, 9),
            Section8.MaxSubarrayRange([
                3,
                -5,
                6,
                -2,
                4,
                1,
                -7,
                2,
                -1,
            ])
        );
        Assert.Throws<ArgumentException>(() =>
            Section8.MaxSubarrayRange([])
        );
        var rng = new Random(4);
        for (int round = 0; round < 30; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(1, 25))
                .Select(_ => rng.Next(-20, 21))
                .ToArray();
            var (start, end, total) = Section8.MaxSubarrayRange(
                values
            );
            Assert.Equal(total, values[start..end].Sum());
            Assert.Equal(Challenges.Kadane(values), total);
        }
    }

    [Fact]
    public void KaratsubaAndInversions()
    {
        var rng = new Random(5);
        for (int round = 0; round < 20; round++)
        {
            long x = rng.NextInt64(0, 1_000_000_000),
                y = rng.NextInt64(0, 1_000_000_000);
            Assert.Equal(x * y, Challenges.Karatsuba(x, y));
            int[] values = Enumerable
                .Range(0, rng.Next(0, 40))
                .Select(_ => rng.Next(0, 31))
                .ToArray();
            long brute = 0;
            for (int i = 0; i < values.Length; i++)
            for (int j = i + 1; j < values.Length; j++)
                if (values[i] > values[j])
                    brute++;
            Assert.Equal(
                brute,
                Challenges.CountInversions(values)
            );
        }
    }

    [Theory]
    [InlineData(3, 100, 10_000_000_019)]
    [InlineData(7, 1000, long.MaxValue)]
    public void PowerModDoesNotOverflow(
        long baseValue,
        int exponent,
        long modulus
    )
    {
        var expected = System.Numerics.BigInteger.ModPow(
            baseValue,
            exponent,
            modulus
        );
        Assert.Equal(
            (long)expected,
            Section3.PowerMod(baseValue, exponent, modulus)
        );
    }

    [Fact]
    public void PowerModIsNeverNegative()
    {
        Assert.Equal(2, Section3.PowerMod(-2, 3, 5));
        Assert.Equal(4, Section3.PowerMod(-2, 2, 5));
    }
}
