namespace Dsa.Chapter01;

/// <summary>
/// The built-in collections: List, Dictionary and HashSet
/// (section 1.4).
/// </summary>
public static class CollectionsTour
{
    public static Dictionary<string, int> WordFrequencies(
        string text
    )
    {
        var counts = new Dictionary<string, int>();
        foreach (
            string word in text.ToLowerInvariant()
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries
                )
        )
            counts[word] = counts.GetValueOrDefault(word) + 1;
        return counts;
    }

    public static List<string> UniqueSorted(
        IEnumerable<string> items
    )
    {
        var unique = new HashSet<string>(items);
        var result = new List<string>(unique);
        result.Sort(StringComparer.Ordinal);
        return result;
    }
}
