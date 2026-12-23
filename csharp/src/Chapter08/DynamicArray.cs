namespace Dsa.Chapter08;

/// <summary>
/// A dynamic implementation of the list ADT: an array that
/// doubles when it fills up.
/// </summary>
public class DynamicArray<T> : IListAdt<T>
{
    // capacity 1 to start
    protected T[] items = new T[1];
    protected int size;
    // items copied so far, to measure the cost
    public int Copies { get; private set; }
    public int Size => size;
    public bool IsEmpty => size == 0;
    public int Capacity => items.Length;

    public T Get(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(
                nameof(index),
                $"Index {index} out of range for size {size}."
            );
        return items[index];
    }
    // O(1) amortized
    public void Add(T item)
    {
        if (size == items.Length)
            // full: double the capacity
            Grow(2 * items.Length);
        items[size++] = item;
    }

    public virtual T RemoveAt(int index) // O(n)
    {
        T item = Get(index);
        for (int i = index; i < size - 1; i++)
            items[i] = items[i + 1];
        size--;
        items[size] = default!;
        return item;
    }
    // O(n): copy everything
    protected void Grow(int newCapacity)
    {
        var bigger = new T[newCapacity];
        for (int i = 0; i < size; i++)
        {
            bigger[i] = items[i];
            Copies++;
        }
        items = bigger;
    }
}
