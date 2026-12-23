using Dsa.Chapter07.Solutions;

namespace Dsa.Chapter07.Tests;

public class SolutionsTests
{
    [Fact]
    public void DiceAndShuffle()
    {
        var counts = Section1.TwoDiceCounts(
            60_000,
            new Random(1)
        );
        Assert.Equal(60_000, counts.Values.Sum());
        Assert.Equal(7, counts.MaxBy(kv => kv.Value).Key);

        var rng = new Random(2);
        var seen = new Dictionary<string, int>();
        for (int i = 0; i < 6000; i++)
        {
            string key = string.Join(
                ",",
                Section1.FisherYates([1, 2, 3], rng)
            );
            seen[key] = seen.GetValueOrDefault(key) + 1;
        }
        Assert.Equal(6, seen.Count);
        Assert.All(seen.Values, count =>
            Assert.InRange(count, 801, 1199)
        );
    }

    [Fact]
    public void NumericalEstimates()
    {
        var rng = new Random(3);
        Assert.InRange(
            Section2.EstimateIntegral(
                x => x * x,
                0,
                3,
                200_000,
                rng
            ),
            8.9,
            9.1
        );
        Assert.True(
            Section2.PiErrors([100, 1_000_000], rng)[1] < 0.01
        );
    }

    [Fact]
    public void MonteCarloChecks()
    {
        var rng = new Random(4);
        Assert.True(Section3.FermatTest(97, 10, rng));
        Assert.False(Section3.FermatTest(91, 10, rng));
        Assert.True(
            Enumerable
                .Range(0, 200)
                .Count(_ => Section3.FermatTest(561, 1, rng))
                > 0
        );
        long[,] a =
            {
                { 1, 2 },
                { 3, 4 },
            },
            b =
            {
                { 5, 6 },
                { 7, 8 },
            };
        Assert.True(
            Section3.Freivalds(
                a,
                b,
                new long[,]
                {
                    { 19, 22 },
                    { 43, 50 },
                },
                20,
                rng
            )
        );
        Assert.False(
            Section3.Freivalds(
                a,
                b,
                new long[,]
                {
                    { 19, 22 },
                    { 43, 51 },
                },
                20,
                rng
            )
        );
    }

    [Fact]
    public void LasVegasSolutions()
    {
        var rng = new Random(6);
        Assert.InRange(
            Section4.AverageAttempts(8, 300, rng),
            4,
            12
        );
        int[] values =
        [
            .. Enumerable.Repeat(7, 50),
            .. Enumerable.Range(0, 50),
        ];
        rng.Shuffle(values);
        Assert.Equal(7, Section4.FindRepeated(values, rng));
    }

    [Fact]
    public void MedianAndQuicksort()
    {
        var rng = new Random(7);
        for (int round = 0; round < 10; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(1, 30))
                .Select(_ => rng.Next(0, 101))
                .ToArray();
            int[] sorted = [.. values.Order()];
            int n = values.Length;
            double expected =
                n % 2 == 1
                    ? sorted[n / 2]
                    : (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
            Assert.Equal(
                expected,
                Section5.Median(values, rng)
            );
            Assert.Equal(
                sorted,
                Section5.RandomizedQuicksort(values, rng)
            );
        }
    }

    [Fact]
    public void ChallengesWork()
    {
        var rng = new Random(8);
        Assert.InRange(
            Challenges.BirthdayProbability(23, 20_000, rng),
            0.487,
            0.527
        );
        var counts = new int[10];
        for (int i = 0; i < 10_000; i++)
            foreach (
                int v in Challenges.ReservoirSample(
                    Enumerable.Range(0, 10),
                    3,
                    rng
                )
            )
                counts[v]++;
        Assert.All(counts, c => Assert.InRange(c, 2700, 3300));
        Assert.InRange(
            Challenges.MontyHall(30_000, true, rng),
            2.0 / 3 - 0.02,
            2.0 / 3 + 0.02
        );
        Assert.InRange(
            Challenges.MontyHall(30_000, false, rng),
            1.0 / 3 - 0.02,
            1.0 / 3 + 0.02
        );
    }

    [Fact]
    public void ZeroRoundsAreRejected()
    {
        var rng = new Random(1);
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section3.FermatTest(97, 0, rng)
        );
        long[,] one = { { 1 } };
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section3.Freivalds(one, one, one, 0, rng)
        );
    }

    [Fact]
    public void FindRepeatedRejectsListWithoutRepeats() =>
        Assert.Throws<ArgumentException>(
            () =>
                Section4.FindRepeated([1, 2, 3], new Random(1))
        );
}
