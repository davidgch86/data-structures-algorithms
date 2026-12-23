namespace Dsa.Chapter01.Solutions;

/// <summary>Section 1.4: the built-in collections.</summary>
public static class Section4
{
    public static string MostFrequent(
        IReadOnlyList<string> words
    )
    {
        if (words.Count == 0)
            throw new ArgumentException(
                "words must not be empty",
                nameof(words)
            );
        var counts = new Dictionary<string, int>();
        foreach (string word in words)
            counts[word] = counts.GetValueOrDefault(word) + 1;
        string best = words[0];
        foreach (string word in words) // first word wins a tie
        {
            if (counts[word] > counts[best])
                best = word;
        }
        return best;
    }

    public static List<T> DedupeKeepOrder<T>(
        IEnumerable<T> items
    )
    {
        var seen = new HashSet<T>();
        var result = new List<T>();
        foreach (T item in items)
        {
            // Add returns false if it was already there
            if (seen.Add(item))
                result.Add(item);
        }
        return result;
    }

    public static Dictionary<TValue, List<TKey>> Invert<
        TKey,
        TValue
    >(IReadOnlyDictionary<TKey, TValue> mapping)
        where TValue : notnull
    {
        var result = new Dictionary<TValue, List<TKey>>();
        foreach (var (key, value) in mapping)
        {
            if (
                !result.TryGetValue(value, out List<TKey>? keys)
            )
            {
                keys = [];
                result[value] = keys;
            }
            keys.Add(key);
        }
        return result;
    }
}
