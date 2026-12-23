namespace Dsa.Chapter13;

/// <summary>Hash functions.</summary>
public static class Hashing
{
    /// <summary>
    /// h = c0·31^(k-1) + c1·31^(k-2) + ... + c(k-1), reduced
    /// modulo the number of buckets.
    /// </summary>
    public static int PolynomialHash(string text, int buckets)
    {
        long h = 0;
        foreach (char ch in text)
            // Horner's rule keeps the number small
            h = (h * 31 + ch) % buckets;
        return (int)h;
    }
}
/// <summary>
/// Separate chaining: every bucket is a small list of (key,
/// value) pairs.
/// </summary>
public class HashTable<TKey, TValue>(int capacity = 8)
    where TKey : notnull
{
    private List<(TKey Key, TValue Value)>[] buckets =
        NewBuckets(capacity);

    public int Size { get; private set; }
    public double LoadFactor => (double)Size / buckets.Length;

    private static List<(TKey, TValue)>[] NewBuckets(
        int capacity
    ) =>
        [
            .. Enumerable
                .Range(0, capacity)
                .Select(_ => new List<(TKey, TValue)>()),
        ];

    private List<(TKey Key, TValue Value)> Bucket(TKey key) =>
        // & int.MaxValue drops the sign
        buckets[
            (key.GetHashCode() & int.MaxValue) % buckets.Length
        ];
    // O(1) on average
    public void Put(TKey key, TValue value)
    {
        var bucket = Bucket(key);
        for (int i = 0; i < bucket.Count; i++)
        {
            if (bucket[i].Key.Equals(key))
            {
                // the key exists: replace its value
                bucket[i] = (key, value);
                return;
            }
        }
        bucket.Add((key, value));
        Size++;
        if (LoadFactor > 0.75)
            Resize(2 * buckets.Length);
    }
    // O(1) on average
    public TValue Get(TKey key)
    {
        foreach (var (k, v) in Bucket(key))
        {
            if (k.Equals(key))
                return v;
        }
        throw new KeyNotFoundException($"{key}");
    }

    public void Remove(TKey key)
    {
        var bucket = Bucket(key);
        int i = bucket.FindIndex(pair => pair.Key.Equals(key));
        if (i < 0)
            throw new KeyNotFoundException($"{key}");
        bucket.RemoveAt(i);
        Size--;
    }

    public bool Contains(TKey key) =>
        Bucket(key).Exists(pair => pair.Key.Equals(key));

    public List<TKey> Keys() =>
        [
            .. buckets.SelectMany(bucket =>
                bucket.Select(pair => pair.Key)
            ),
        ];

    private void Resize(int newCapacity)
    {
        var old = buckets.SelectMany(bucket => bucket).ToList();
        // every key gets a new bucket
        buckets = NewBuckets(newCapacity);
        foreach (var pair in old)
            Bucket(pair.Key).Add(pair);
    }
}
/// <summary>
/// Open addressing: one pair per slot; on a collision, try the
/// next slot.
/// </summary>
public class LinearProbingTable<TKey, TValue>(int capacity = 8)
    where TKey : notnull
{
    protected (TKey Key, TValue Value)?[] slots = new (
        TKey,
        TValue
    )?[capacity];

    public int Size { get; protected set; }
    // extra slots visited, to measure clustering
    public int Probes { get; private set; }
    /// <summary>
    /// Index of key's slot, or of the empty slot where it would
    /// go.
    /// </summary>
    protected int Find(TKey key)
    {
        int i =
            (key.GetHashCode() & int.MaxValue) % slots.Length;
        while (slots[i] is { } slot && !slot.Key.Equals(key))
        {
            // wrap around at the end
            i = (i + 1) % slots.Length;
            Probes++;
        }
        return i;
    }

    public void Put(TKey key, TValue value)
    {
        int i = Find(key);
        if (slots[i] is null)
            Size++;
        slots[i] = (key, value);
        // keep at least half of the slots empty
        if (Size > slots.Length / 2)
        {
            var old = slots
                .Where(slot => slot is not null)
                .ToList();
            slots = new (TKey, TValue)?[2 * slots.Length];
            foreach (var slot in old)
                slots[Find(slot!.Value.Key)] = slot;
        }
    }

    public TValue Get(TKey key) =>
        slots[Find(key)] is { } slot
            ? slot.Value
            : throw new KeyNotFoundException($"{key}");

    public bool Contains(TKey key) =>
        slots[Find(key)] is not null;
}
