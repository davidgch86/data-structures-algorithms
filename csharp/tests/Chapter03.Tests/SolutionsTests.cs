using Dsa.Chapter03.Solutions;

namespace Dsa.Chapter03.Tests;

public class SolutionsTests
{
    [Fact]
    public void Section2Methods()
    {
        Assert.Equal(5050, Section1.SumTo(100));
        Assert.Equal(
            [1, 1, 2, 3, 7],
            new long[] { 0, 7, 42, -305, 1_000_000 }.Select(
                Section1.CountDigits
            )
        );
        Assert.Equal(1024, Section1.Power(2, 10));
        Assert.Equal(1, Section1.Power(5, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section1.Power(2, -1)
        );
    }

    [Fact]
    public void SumToTrace()
    {
        var (result, lines) = Section2.SumToTrace(2);
        Assert.Equal(3, result);
        Assert.Equal(
            [
                "SumTo(2) calls SumTo(1)",
                "  SumTo(1) calls SumTo(0)",
                "    SumTo(0) returns 0",
                "  SumTo(1) returns 1",
                "SumTo(2) returns 3",
            ],
            lines
        );
    }

    [Fact]
    public void Section4Methods()
    {
        Assert.Equal(
            "noisrucer",
            Section3.ReverseString("recursion")
        );
        Assert.Equal("", Section3.ReverseString(""));
        Assert.Equal(
            3,
            Section3.CountOccurrences([1, 2, 1, 3, 1], 1)
        );
        Assert.Equal(
            0,
            Section3.CountOccurrences(
                Array.Empty<string>(),
                "a"
            )
        );
        Assert.Equal(6, Section3.Gcd(48, 18));
        Assert.Equal(7, Section3.Gcd(7, 0));
    }

    [Fact]
    public void Section5Methods()
    {
        Assert.Equal(
            ["00", "10", "01", "11"],
            Section4.BinaryStrings(2)
        );
        Assert.Equal(1024, Section4.BinaryStrings(10).Count);
        Assert.Equal(6, Section4.CountPaths(3, 3));
        Assert.Equal(1, Section4.CountPaths(1, 5));
    }

    [Fact]
    public void Section7Methods()
    {
        int[] values = [4, 8, 15, 16, 23, 42];
        Assert.Equal(108, Section6.SumListTail(values));
        Assert.Equal(108, Section6.SumListLoop(values));
        Assert.Equal(
            273,
            Section6.RussianMultiplyIterative(13, 21)
        );
    }

    [Fact]
    public void DivideBySubtraction()
    {
        Assert.Equal(3, Challenges.DivideBySubtraction(17, 5));
        Assert.Equal(0, Challenges.DivideBySubtraction(4, 9));
        Assert.Throws<DivideByZeroException>(() =>
            Challenges.DivideBySubtraction(5, 0)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Challenges.DivideBySubtraction(-5, 2)
        );
    }

    [Fact]
    public void SortDescending()
    {
        Assert.Equal(
            [9, 9, 4, 3, 1],
            Challenges.SortDescending([3, 9, 1, 9, 4])
        );
        Assert.Empty(Challenges.SortDescending([]));
    }

    [Fact]
    public void Permutations()
    {
        var result = Challenges.Permutations("abc");
        result.Sort(StringComparer.Ordinal);
        Assert.Equal(
            ["abc", "acb", "bac", "bca", "cab", "cba"],
            result
        );
        Assert.Equal(
            120,
            Challenges.Permutations("abcde").Count
        );
    }

    [Fact]
    public void RussianMultiplyIterativeRejectsNegative() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section6.RussianMultiplyIterative(-3, 5)
        );
}
