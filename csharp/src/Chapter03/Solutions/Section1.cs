namespace Dsa.Chapter03.Solutions;

/// <summary>
/// Section 3.1: your first recursive methods.
/// </summary>
public static class Section1
{
    public static int SumTo(int n)
    {
        if (n == 0)
            return 0;
        return n + SumTo(n - 1);
    }

    public static int CountDigits(long n)
    {
        n = Math.Abs(n);
        if (n < 10)
            return 1;
        return 1 + CountDigits(n / 10);
    }

    public static double Power(double baseValue, int exponent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(exponent);
        if (exponent == 0)
            return 1;
        return baseValue * Power(baseValue, exponent - 1);
    }
}
