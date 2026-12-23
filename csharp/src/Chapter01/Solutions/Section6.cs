namespace Dsa.Chapter01.Solutions;

/// <summary>Section 1.6: iterators with yield return.</summary>
public static class Section6
{
    public static IEnumerable<int> Squares(int limit)
    {
        for (int i = 1; i * i <= limit; i++)
            yield return i * i;
    }

    public static IEnumerable<List<T>> Chunked<T>(
        IEnumerable<T> items,
        int size
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        return Iterate();

        IEnumerable<List<T>> Iterate()
        {
            var chunk = new List<T>(size);
            foreach (T item in items)
            {
                chunk.Add(item);
                if (chunk.Count == size)
                {
                    yield return chunk;
                    chunk = new List<T>(size);
                }
            }
            if (chunk.Count > 0)
                yield return chunk;
        }
    }
}
