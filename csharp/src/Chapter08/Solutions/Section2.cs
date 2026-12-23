namespace Dsa.Chapter08.Solutions;
/// <summary>
/// Section 8.2: programming against the specification.
/// </summary>
public static class Section2
{
    /// <summary>
    /// Position of target, or -1. Uses only the operations of
    /// the ADT.
    /// </summary>
    public static int IndexOf<T>(IListAdt<T> items, T target)
    {
        for (int i = 0; i < items.Size; i++)
            if (
                EqualityComparer<T>.Default.Equals(
                    items.Get(i),
                    target
                )
            )
                return i;
        return -1;
    }
    /// <summary>
    /// Remove every copy of target; return how many were
    /// removed.
    /// </summary>
    public static int RemoveAll<T>(IListAdt<T> items, T target)
    {
        int removed = 0,
            i = 0;
        while (i < items.Size)
        {
            if (
                EqualityComparer<T>.Default.Equals(
                    items.Get(i),
                    target
                )
            )
            {
                items.RemoveAt(i);
                removed++;
            }
            else
                i++;
        }
        return removed;
    }
}
