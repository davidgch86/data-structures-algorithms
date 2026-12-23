namespace Dsa.Chapter03.Solutions;

/// <summary>Chapter 3 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Integer division of non-negative numbers using only
    /// subtraction.
    /// </summary>
    public static int DivideBySubtraction(
        int dividend,
        int divisor
    )
    {
        if (divisor == 0)
            throw new DivideByZeroException(
                "Cannot divide by zero."
            );
        ArgumentOutOfRangeException.ThrowIfNegative(dividend);
        ArgumentOutOfRangeException.ThrowIfNegative(divisor);
        if (dividend < divisor)
            return 0;
        return 1
            + DivideBySubtraction(dividend - divisor, divisor);
    }

    public static List<int> SortDescending(
        IReadOnlyList<int> values
    )
    {
        if (values.Count <= 1)
            return [.. values];
        int largest = values.Max();
        var rest = new List<int>(values);
        rest.Remove(largest);
        return [largest, .. SortDescending(rest)];
    }

    public static List<string> Permutations(string text)
    {
        if (text.Length <= 1)
            return [text];
        var result = new List<string>();
        for (int i = 0; i < text.Length; i++)
        {
            foreach (
                string rest in Permutations(text.Remove(i, 1))
            )
                result.Add(text[i] + rest);
        }
        return result;
    }
}
