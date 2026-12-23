namespace Dsa.Chapter08.Solutions;

/// <summary>
/// Section 8.5: encapsulation and invariants.
/// </summary>
public static class Section5
{
    public static Fraction Subtract(Fraction a, Fraction b) =>
        a + new Fraction(-b.Numerator, b.Denominator);

    public static Fraction Divide(Fraction a, Fraction b)
    {
        if (b.Numerator == 0)
            throw new DivideByZeroException(
                "Cannot divide by zero."
            );
        return a * new Fraction(b.Denominator, b.Numerator);
    }

    /// <summary>
    /// 1/1 + 1/2 + ... + 1/n, exactly. Throws OverflowException
    /// when the numbers no longer fit in a long.
    /// </summary>
    public static Fraction Harmonic(int n)
    {
        var total = new Fraction(0);
        for (int k = 1; k <= n; k++)
            total += new Fraction(1, k);
        return total;
    }
}
