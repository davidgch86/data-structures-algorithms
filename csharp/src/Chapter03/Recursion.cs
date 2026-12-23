namespace Dsa.Chapter03;

/// <summary>
/// The recursive methods explained in chapter 3.
/// </summary>
public static class Recursion
{
    public static long FactorialIterative(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    public static long Factorial(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        // base case: 0! = 1! = 1
        if (n <= 1)
            return 1;
        // recursive case: a smaller problem
        return n * Factorial(n - 1);
    }

    /// <summary>
    /// Returns n! and the calls and returns that computed it,
    /// indented by depth.
    /// </summary>
    public static (long, List<string>) FactorialTrace(
        int n,
        int depth = 0
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        string indent = new(' ', 2 * depth);
        if (n <= 1)
            return (1, [$"{indent}Factorial({n}) returns 1"]);
        var (below, inner) = FactorialTrace(n - 1, depth + 1);
        long result = n * below;
        List<string> lines =
        [
            $"{indent}Factorial({n}) calls Factorial({n - 1})",
            .. inner,
            $"{indent}Factorial({n}) returns {result}",
        ];
        return (result, lines);
    }

    public static int SumArray(int[] values, int size)
    {
        if (size == 0)
            return 0;
        return SumArray(values, size - 1) + values[size - 1];
    }

    public static bool IsPalindrome(string text)
    {
        if (text.Length <= 1)
            return true;
        if (
            char.ToLowerInvariant(text[0])
            != char.ToLowerInvariant(text[^1])
        )
            return false;
        return IsPalindrome(text[1..^1]);
    }

    public static int SumDigitsInText(string text)
    {
        if (text.Length == 0)
            return 0;
        int first = char.IsAsciiDigit(text[0])
            ? text[0] - '0'
            : 0;
        return first + SumDigitsInText(text[1..]);
    }

    public static int ReverseNumber(int n) => Reverse(n, 0);

    private static int Reverse(int n, int reversedSoFar)
    {
        if (n == 0)
            return reversedSoFar;
        return Reverse(n / 10, reversedSoFar * 10 + n % 10);
    }

    public static bool IsEven(int n)
    {
        if (n == 0)
            return true;
        return IsOdd(n - 1);
    }

    public static bool IsOdd(int n)
    {
        if (n == 0)
            return false;
        return IsEven(n - 1);
    }

    public static long Fibonacci(int n)
    {
        if (n < 2)
            return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    /// <summary>
    /// How many calls Fibonacci(n) makes, counting the first
    /// one.
    /// </summary>
    public static long FibonacciCalls(int n)
    {
        if (n < 2)
            return 1;
        return 1
            + FibonacciCalls(n - 1)
            + FibonacciCalls(n - 2);
    }

    public static long RussianMultiply(long a, long b)
    {
        if (a == 0)
            return 0;
        long half = RussianMultiply(a / 2, b * 2);
        return a % 2 == 1 ? half + b : half;
    }

    public static long FactorialTail(
        int n,
        long accumulator = 1
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        if (n <= 1)
            return accumulator;
        return FactorialTail(n - 1, accumulator * n);
    }
}
