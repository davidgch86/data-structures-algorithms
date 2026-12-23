namespace Dsa.Chapter08;
/// <summary>
/// The list ADT: what a list promises, written as an interface.
/// </summary>
public interface IListAdt<T>
{
    /// <summary>How many items the list holds.</summary>
    int Size { get; }

    /// <summary>True if the list holds no items.</summary>
    bool IsEmpty { get; }
    /// <summary>
    /// The item at index. Precondition: 0 &lt;= index &lt;
    /// Size.
    /// </summary>
    T Get(int index);
    /// <summary>
    /// Put item at the end. Postcondition: Size grows by one.
    /// </summary>
    void Add(T item);
    /// <summary>
    /// Take out and return the item at index; the ones after it
    /// move one place left.
    /// </summary>
    T RemoveAt(int index);
}
