namespace Dsa.Chapter08;

/// <summary>
/// A static implementation of the list ADT: an array with a
/// fixed capacity.
/// </summary>
public class FixedList<T> : IListAdt<T>
{
    // reserved once, never grows
    protected readonly T[] items;
    protected int size;

    public FixedList(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            capacity
        );
        items = new T[capacity];
    }

    public int Size => size;
    public bool IsEmpty => size == 0;
    public bool IsFull => size == items.Length;

    public T Get(int index)
    {
        CheckIndex(index);
        return items[index];
    }

    public void Add(T item) // O(1)
    {
        if (IsFull)
            throw new InvalidOperationException(
                "The list is full."
            );
        items[size++] = item;
    }
    // O(n): the rest moves left
    public T RemoveAt(int index)
    {
        T item = Get(index);
        for (int i = index; i < size - 1; i++)
            items[i] = items[i + 1];
        size--;
        // do not keep a reference to it
        items[size] = default!;
        return item;
    }

    protected void CheckIndex(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"Index {index} out of range for size {size}."
            );
    }
}
