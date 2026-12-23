namespace Dsa.Chapter03.Solutions;

/// <summary>Section 3.3: thinking recursively.</summary>
public static class Section3
{
    public static string ReverseString(string text)
    {
        if (text.Length <= 1)
            return text;
        return ReverseString(text[1..]) + text[0];
    }

    public static int CountOccurrences<T>(
        IReadOnlyList<T> items,
        T target,
        int start = 0
    )
    {
        if (start == items.Count)
            return 0;
        int first = EqualityComparer<T>.Default.Equals(
            items[start],
            target
        )
            ? 1
            : 0;
        return first
            + CountOccurrences(items, target, start + 1);
    }

    public static int Gcd(int a, int b)
    {
        if (b == 0)
            return Math.Abs(a);
        return Gcd(b, a % b);
    }
}
