using Dsa.Chapter03;

namespace Dsa.Chapter03.Tests;

public class RecursionTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(4, 24)]
    [InlineData(10, 3628800)]
    public void FactorialVersionsAgree(int n, long expected)
    {
        Assert.Equal(expected, Recursion.Factorial(n));
        Assert.Equal(expected, Recursion.FactorialIterative(n));
        Assert.Equal(expected, Recursion.FactorialTail(n));
    }

    [Fact]
    public void FactorialTrace()
    {
        var (result, lines) = Recursion.FactorialTrace(2);
        Assert.Equal(2, result);
        Assert.Equal(
            [
                "Factorial(2) calls Factorial(1)",
                "  Factorial(1) returns 1",
                "Factorial(2) returns 2",
            ],
            lines
        );
    }

    [Fact]
    public void FactorialRejectsNegatives()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Recursion.Factorial(-1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Recursion.FactorialIterative(-1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Recursion.FactorialTail(-1)
        );
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Recursion.FactorialTrace(-1)
        );
    }

    [Fact]
    public void SumArrayUsesOnlyTheFirstSizeElements()
    {
        Assert.Equal(9, Recursion.SumArray([1, 2, 6], 3));
        Assert.Equal(3, Recursion.SumArray([1, 2, 6], 2));
        Assert.Equal(0, Recursion.SumArray([], 0));
    }

    [Theory]
    [InlineData("Ana", true)]
    [InlineData("somarramos", true)]
    [InlineData("a", true)]
    [InlineData("", true)]
    [InlineData("casa", false)]
    [InlineData("Anita", false)]
    public void Palindromes(string word, bool expected) =>
        Assert.Equal(expected, Recursion.IsPalindrome(word));

    [Fact]
    public void SumDigitsInText()
    {
        Assert.Equal(
            20,
            Recursion.SumDigitsInText(
                "Buenas1Noches4@^&*(7@#$#$@#$8$%@#%"
            )
        );
        Assert.Equal(0, Recursion.SumDigitsInText("no digits"));
    }

    [Theory]
    [InlineData(1234, 4321)]
    [InlineData(7, 7)]
    [InlineData(1200, 21)]
    [InlineData(0, 0)]
    public void ReverseNumber(int n, int expected) =>
        Assert.Equal(expected, Recursion.ReverseNumber(n));

    [Fact]
    public void EvenAndOdd()
    {
        for (int n = 0; n < 10; n++)
        {
            Assert.Equal(n % 2 == 0, Recursion.IsEven(n));
            Assert.Equal(n % 2 == 1, Recursion.IsOdd(n));
        }
    }

    [Fact]
    public void FibonacciAndItsCalls()
    {
        Assert.Equal(
            [0L, 1, 1, 2, 3, 5, 8, 13, 21, 34],
            Enumerable.Range(0, 10).Select(Recursion.Fibonacci)
        );
        for (int n = 0; n < 15; n++)
            Assert.Equal(
                2 * Recursion.Fibonacci(n + 1) - 1,
                Recursion.FibonacciCalls(n)
            );
    }

    [Theory]
    [InlineData(13, 21)]
    [InlineData(0, 5)]
    [InlineData(1, 9)]
    [InlineData(100, 37)]
    public void RussianMultiply(long a, long b) =>
        Assert.Equal(a * b, Recursion.RussianMultiply(a, b));

    [Fact]
    public void SumDigitsIgnoresSymbolsLikeASuperscript()
    {
        Assert.Equal(0, Recursion.SumDigitsInText("m²"));
        Assert.Equal(7, Recursion.SumDigitsInText("3 m² + 4"));
    }

    [Fact]
    public void ResultsThatDoNotFitThrow()
    {
        Assert.Equal(2432902008176640000, Recursion.Factorial(20));
        Assert.Throws<OverflowException>(
            () => Recursion.Factorial(21)
        );
        Assert.Throws<OverflowException>(
            () => Recursion.ReverseNumber(1999999999)
        );
    }
}
