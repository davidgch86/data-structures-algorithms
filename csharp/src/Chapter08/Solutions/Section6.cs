using System.Collections;

namespace Dsa.Chapter08.Solutions;

/// <summary>
/// Section 8.6: wraps any IListAdt so it works with foreach,
/// LINQ, Count and indexing.
/// </summary>
public class ReadOnlyListView<T>(IListAdt<T> items)
    : IReadOnlyList<T>
{
    public int Count => items.Size;

    public T this[int index] => items.Get(index);

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < items.Size; i++)
            yield return items.Get(i);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
