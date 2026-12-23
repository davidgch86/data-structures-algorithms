namespace Dsa.Chapter08.Solutions;
/// <summary>
/// Section 8.3: a fixed list that can also insert in the
/// middle.
/// </summary>
public class InsertableFixedList<T>(int capacity)
    : FixedList<T>(capacity)
{
    /// <summary>
    /// Put item at index; the ones from index on move one place
    /// right. O(n).
    /// </summary>
    public void Insert(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(
                nameof(index)
            );
        if (IsFull)
            throw new InvalidOperationException(
                "The list is full."
            );
        for (int i = size; i > index; i--)
            items[i] = items[i - 1];
        items[index] = item;
        size++;
    }
}
