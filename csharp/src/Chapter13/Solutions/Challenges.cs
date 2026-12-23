namespace Dsa.Chapter13.Solutions;
/// <summary>
/// Keeps the most recently used entries; when full, forgets the
/// least recently used.
/// </summary>
public class LruCache
{
    private readonly int capacity;

    public LruCache(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(
            capacity,
            1
        );
        this.capacity = capacity;
    }

    // most recent at the front
    private readonly LinkedList<(
        string Key,
        string Value
    )> order = new();
    private readonly Dictionary<
        string,
        LinkedListNode<(string Key, string Value)>
    > nodes = [];

    public string? Get(string key)
    {
        if (!nodes.TryGetValue(key, out var node))
            return null;
        // O(1): we already have the node
        order.Remove(node);
        order.AddFirst(node);
        return node.Value.Value;
    }

    public void Put(string key, string value)
    {
        if (nodes.TryGetValue(key, out var old))
            order.Remove(old);
        nodes[key] = order.AddFirst((key, value));
        if (nodes.Count > capacity)
        {
            // the oldest is at the back
            nodes.Remove(order.Last!.Value.Key);
            order.RemoveLast();
        }
    }
}

/// <summary>Chapter 13 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Length of the longest run of consecutive integers, in
    /// any order: O(n) with a set.
    /// </summary>
    public static int LongestConsecutive(
        IEnumerable<int> numbers
    )
    {
        var values = new HashSet<int>(numbers);
        int best = 0;
        foreach (int value in values)
        {
            if (values.Contains(value - 1))
                // value does not start a run
                continue;
            int length = 1;
            while (values.Contains(value + length))
                length++;
            best = Math.Max(best, length);
        }
        return best;
    }
    /// <summary>
    /// True if some contiguous slice adds up to 0: two equal
    /// prefix sums mean exactly that.
    /// </summary>
    public static bool HasZeroSumSlice(IEnumerable<int> numbers)
    {
        var seen = new HashSet<long> { 0 };
        long total = 0;
        foreach (int value in numbers)
        {
            total += value;
            if (!seen.Add(total))
                return true;
        }
        return false;
    }
}
