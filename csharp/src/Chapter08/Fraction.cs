namespace Dsa.Chapter08;

/// <summary>
/// A Fraction ADT: the invariant keeps every fraction in lowest
/// terms.
/// </summary>
public readonly record struct Fraction
{
    public long Numerator { get; }
    public long Denominator { get; }

    public Fraction(long numerator, long denominator = 1)
    {
        if (denominator == 0)
            throw new DivideByZeroException(
                "The denominator cannot be zero."
            );
        // keep the sign on top
        if (denominator < 0)
            (numerator, denominator) = (
                -numerator,
                -denominator
            );
        long common = Gcd(Math.Abs(numerator), denominator);
        // invariant: lowest terms
        Numerator = numerator / common;
        Denominator = denominator / common;
    }

    // checked: an error is better than a wrong result
    public static Fraction operator +(Fraction a, Fraction b) =>
        new(
            checked(
                a.Numerator * b.Denominator
                + b.Numerator * a.Denominator
            ),
            checked(a.Denominator * b.Denominator)
        );

    public static Fraction operator *(Fraction a, Fraction b) =>
        new(
            checked(a.Numerator * b.Numerator),
            checked(a.Denominator * b.Denominator)
        );

    public override string ToString() =>
        $"{Numerator}/{Denominator}";

    private static long Gcd(long a, long b) =>
        b == 0 ? a : Gcd(b, a % b);
}
