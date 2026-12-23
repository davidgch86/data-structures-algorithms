namespace Dsa.Chapter13.Solutions;

/// <summary>
/// Section 13.4: hash tables with separate chaining.
/// </summary>
public static class Section4
{
    public static HashTable<string, int> WordFrequencies(
        string text
    )
    {
        var counts = new HashTable<string, int>();
        foreach (
            string word in text.ToLowerInvariant()
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries
                )
        )
            counts.Put(
                word,
                counts.Contains(word) ? counts.Get(word) + 1 : 1
            );
        return counts;
    }

    /// <summary>
    /// Indexes of two numbers that add up to target, in one
    /// pass: O(n) on average.
    /// </summary>
    public static (int, int)? TwoSum(
        IList<int> numbers,
        int target
    )
    {
        // value -> index
        var seen = new HashTable<int, int>();
        for (int i = 0; i < numbers.Count; i++)
        {
            if (seen.Contains(target - numbers[i]))
                return (seen.Get(target - numbers[i]), i);
            seen.Put(numbers[i], i);
        }
        return null;
    }
}
