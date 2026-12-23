using System.Text;

namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.1: the stack.</summary>
public static class Section1
{
    /// <summary>
    /// Push every letter, then pop them all: they come out
    /// backwards.
    /// </summary>
    public static string ReverseText(string text)
    {
        var letters = new LinkedStack<char>();
        foreach (char ch in text)
            letters.Push(ch);
        var result = new StringBuilder();
        while (!letters.IsEmpty)
            result.Append(letters.Pop());
        return result.ToString();
    }
    /// <summary>
    /// Binary digits of n using a stack for the remainders.
    /// </summary>
    public static string ToBinary(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        if (n == 0)
            return "0";
        var digits = new LinkedStack<int>();
        for (; n > 0; n /= 2)
            digits.Push(n % 2);
        var result = new StringBuilder();
        while (!digits.IsEmpty)
            result.Append(digits.Pop());
        return result.ToString();
    }
}
