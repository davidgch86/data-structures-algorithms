namespace Dsa.Chapter01;

/// <summary>
/// Iterators with yield return (section 1.6).
/// </summary>
public static class Sequences
{
    public static IEnumerable<int> EvenNumbers(int limit)
    {
        int n = 0;
        while (n <= limit)
        {
            yield return n;
            n += 2;
        }
    }
}
