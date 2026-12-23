namespace Dsa.Chapter07.Tests;

public class ProbabilisticTests
{
    private static bool IsPrime(long n)
    {
        if (n < 2)
            return false;
        for (long d = 2; d * d <= n; d++)
            if (n % d == 0)
                return false;
        return true;
    }

    [Fact]
    public void EstimatePiIsClose() =>
        Assert.InRange(
            Probabilistic.EstimatePi(200_000, new Random(1)),
            Math.PI - 0.02,
            Math.PI + 0.02
        );

    [Fact]
    public void MillerRabinMatchesTrialDivision()
    {
        var rng = new Random(2);
        for (long n = 0; n < 3000; n++)
            Assert.Equal(
                IsPrime(n),
                Probabilistic.IsProbablyPrime(n, 10, rng)
            );
        foreach (
            long carmichael in new long[]
            {
                561,
                1105,
                1729,
                2465,
                2821,
                6601,
                8911,
            }
        )
            Assert.False(
                Probabilistic.IsProbablyPrime(
                    carmichael,
                    20,
                    rng
                )
            );
        Assert.True(
            Probabilistic.IsProbablyPrime(
                2_147_483_647,
                20,
                rng
            )
        );
    }

    [Fact]
    public void LasVegasNeverReturnsAWrongBoard()
    {
        var rng = new Random(4);
        for (int i = 0; i < 300; i++)
        {
            var board = Probabilistic.QueensLasVegas(8, rng);
            Assert.True(
                board is null
                    || Probabilistic.IsValidQueens(board)
            );
        }
        foreach (int n in new[] { 1, 4, 5, 6, 8, 10 })
        {
            var (solution, attempts) =
                Probabilistic.SolveQueens(n, rng);
            Assert.Equal(n, solution.Count);
            Assert.True(Probabilistic.IsValidQueens(solution));
            Assert.True(attempts >= 1);
        }
    }

    [Fact]
    public void QuickSelectMatchesSorting()
    {
        var rng = new Random(5);
        for (int round = 0; round < 20; round++)
        {
            int[] values = Enumerable
                .Range(0, rng.Next(1, 40))
                .Select(_ => rng.Next(0, 51))
                .ToArray();
            int[] sorted = [.. values.Order()];
            for (int k = 0; k < values.Length; k++)
                Assert.Equal(
                    sorted[k],
                    Probabilistic.QuickSelect(values, k, rng)
                );
        }
    }

    [Fact]
    public void InvalidInputsAreRejected()
    {
        var rng = new Random(1);
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Probabilistic.IsProbablyPrime(97, 0, rng)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Probabilistic.EstimatePi(0, rng)
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    public void SolveQueensRejectsImpossibleBoards(int n) =>
        Assert.Throws<ArgumentException>(
            () => Probabilistic.SolveQueens(n, new Random(1))
        );
}
