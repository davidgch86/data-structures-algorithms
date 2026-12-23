namespace Dsa.Chapter05.Solutions;

/// <summary>Section 5.3: fast power.</summary>
public static class Section3
{
    /// <summary>
    /// (baseValue ^ exponent) % modulus without ever building
    /// the huge number.
    /// </summary>
    public static long PowerMod(
        long baseValue,
        int exponent,
        long modulus
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(exponent);
        if (exponent == 0)
            return 1 % modulus;
        long half = PowerMod(baseValue, exponent / 2, modulus);
        // Int128: the product may not fit in a long
        long result = (long)((Int128)half * half % modulus);
        if (exponent % 2 == 1)
            result = (long)(
                (Int128)result * baseValue % modulus
            );
        // C#'s % can be negative
        return result < 0 ? result + modulus : result;
    }
    /// <summary>
    /// How many multiplications FastPower does for this
    /// exponent.
    /// </summary>
    public static int Multiplications(int exponent)
    {
        if (exponent == 0)
            return 0;
        // half * half
        int steps = Multiplications(exponent / 2) + 1;
        if (exponent % 2 == 1)
            // ... * baseValue
            steps++;
        return steps;
    }
}
