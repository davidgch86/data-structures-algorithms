namespace Dsa.Chapter12.Solutions;

/// <summary>Section 12.6: sorting without comparing.</summary>
public static class Section6
{
    /// <summary>
    /// Count how often each value in 0..maxValue appears, then
    /// write them in order. O(n + k).
    /// </summary>
    public static List<int> CountingSort(
        IEnumerable<int> items,
        int maxValue
    )
    {
        var counts = new int[maxValue + 1];
        foreach (int value in items)
            counts[value]++;
        var result = new List<int>();
        for (int value = 0; value <= maxValue; value++)
            result.AddRange(
                Enumerable.Repeat(value, counts[value])
            );
        return result;
    }
    /// <summary>
    /// LSD radix sort for lowercase words of the same length,
    /// one letter at a time from the end.
    /// </summary>
    public static List<string> RadixSortWords(
        IEnumerable<string> input
    )
    {
        List<string> words = [.. input];
        if (words.Count == 0)
            return words;
        int length = words[0].Length;
        if (
            words.Any(w =>
                w.Length != length
                || w.Any(ch => ch is < 'a' or > 'z')
            )
        )
            throw new ArgumentException(
                "All words must be lowercase ASCII and of the "
                    + "same length."
            );
        for (
            int position = length - 1;
            position >= 0;
            position--
        )
        {
            var buckets = Enumerable
                .Range(0, 26)
                .Select(_ => new List<string>())
                .ToArray();
            foreach (string word in words)
                buckets[word[position] - 'a'].Add(word);
            words = [.. buckets.SelectMany(bucket => bucket)];
        }
        return words;
    }
}
