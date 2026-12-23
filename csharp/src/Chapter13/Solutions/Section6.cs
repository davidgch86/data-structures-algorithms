namespace Dsa.Chapter13.Solutions;
/// <summary>
/// Section 13.6: dictionaries and sets in your language.
/// </summary>
public static class Section6
{
    /// <summary>
    /// Words with the same letters share a key: their sorted
    /// letters.
    /// </summary>
    public static List<List<string>> GroupAnagrams(
        IEnumerable<string> words
    )
    {
        var groups = new Dictionary<string, List<string>>();
        foreach (string word in words)
        {
            string key = new([.. word.Order()]);
            if (!groups.TryGetValue(key, out var group))
                groups[key] = group = [];
            group.Add(word);
        }
        return [.. groups.Values];
    }
    /// <summary>
    /// Members in both lists, with a set intersection: O(n + m)
    /// instead of O(n · m).
    /// </summary>
    public static HashSet<string> CommonMembers(
        IEnumerable<string> first,
        IEnumerable<string> second
    )
    {
        var common = new HashSet<string>(first);
        common.IntersectWith(second);
        return common;
    }
}
