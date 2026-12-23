namespace Dsa.Chapter13.Solutions;

/// <summary>Section 13.3: hash functions.</summary>
public static class Section3
{
    /// <summary>
    /// How many keys land in each bucket with PolynomialHash.
    /// </summary>
    public static int[] BucketCounts(
        IEnumerable<string> keys,
        int buckets
    )
    {
        var counts = new int[buckets];
        foreach (string key in keys)
            counts[Hashing.PolynomialHash(key, buckets)]++;
        return counts;
    }
    /// <summary>
    /// The first two keys that share a bucket, or null.
    /// </summary>
    public static (string, string)? FirstCollision(
        IEnumerable<string> keys,
        int buckets
    )
    {
        var seen = new Dictionary<int, string>();
        foreach (string key in keys)
        {
            int h = Hashing.PolynomialHash(key, buckets);
            if (seen.TryGetValue(h, out string? earlier))
                return (earlier, key);
            seen[h] = key;
        }
        return null;
    }
}
