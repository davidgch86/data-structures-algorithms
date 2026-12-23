using Dsa.Chapter01;

namespace Dsa.Chapter01.Tests;

public class BasicsTests
{
    [Fact]
    public void AverageOfThreeNumbers()
    {
        Assert.Equal(7, Basics.Average([4, 8, 9]));
    }

    [Fact]
    public void AverageOfEmptyListThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            Basics.Average([])
        );
    }

    [Theory]
    [InlineData(95, "excellent")]
    [InlineData(90, "excellent")]
    [InlineData(70, "pass")]
    [InlineData(69, "fail")]
    public void GradeLabelMatchesScore(int score, string label)
    {
        Assert.Equal(label, Basics.GradeLabel(score));
    }

    [Fact]
    public void CountEvenCountsEvenNumbers()
    {
        Assert.Equal(3, Basics.CountEven([1, 2, 3, 4, 6]));
        Assert.Equal(0, Basics.CountEven([]));
    }

    [Fact]
    public void CountdownGoesDownToOne()
    {
        Assert.Equal([3, 2, 1], Basics.Countdown(3));
        Assert.Empty(Basics.Countdown(0));
    }
}
