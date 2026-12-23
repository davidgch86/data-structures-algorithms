namespace Dsa.Chapter08.Solutions;

/// <summary>Section 8.4: the cost of growing.</summary>
public static class Section4
{
    /// <summary>
    /// Copies needed to add n items if the array grows by ONE
    /// slot each time it fills.
    /// </summary>
    // 0 + 1 + ... + (n - 1)
    public static long CopiesGrowingByOne(int n) =>
        (long)n * (n - 1) / 2;
}
/// <summary>
/// Halves its capacity when it is only a quarter full, so
/// memory follows the size.
/// </summary>
public class ShrinkingArray<T> : DynamicArray<T>
{
    public override T RemoveAt(int index)
    {
        T item = base.RemoveAt(index);
        if (size > 0 && size <= Capacity / 4)
            Grow(Capacity / 2);
        return item;
    }
}
