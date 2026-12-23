namespace Dsa.Chapter13.Solutions;
/// <summary>
/// Linear probing with removal: empty the slot, then re-insert
/// the rest of its cluster.
/// </summary>
public class RemovableProbingTable<TKey, TValue>(
    int capacity = 8
) : LinearProbingTable<TKey, TValue>(capacity)
    where TKey : notnull
{
    public void Remove(TKey key)
    {
        int i = Find(key);
        if (slots[i] is null)
            throw new KeyNotFoundException($"{key}");
        slots[i] = null;
        Size--;
        for (
            i = (i + 1) % slots.Length;
            slots[i] is { } slot;
            i = (i + 1) % slots.Length
        )
        {
            // items after the hole may need to move back
            slots[i] = null;
            slots[Find(slot.Key)] = slot;
        }
    }
}

/// <summary>Section 13.5: open addressing.</summary>
public static class Section5
{
    /// <summary>
    /// Average extra slots visited per insertion of keys into a
    /// fresh probing table.
    /// </summary>
    public static double AverageProbes(
        IList<int> keys,
        int capacity
    )
    {
        var table = new LinearProbingTable<int, int>(capacity);
        foreach (int key in keys)
            table.Put(key, key);
        return keys.Count > 0
            ? (double)table.Probes / keys.Count
            : 0.0;
    }
}
