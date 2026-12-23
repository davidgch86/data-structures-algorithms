namespace Dsa.Chapter08.Solutions;

/// <summary>
/// Section 8.1: a counter that only goes from 0 to limit.
/// Nobody can break that rule from outside.
/// </summary>
public class BoundedCounter
{
    private readonly int limit;

    public BoundedCounter(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        this.limit = limit;
    }

    public int Value { get; private set; }

    /// <summary>
    /// Add one if there is room; return whether it changed.
    /// </summary>
    public bool Increment()
    {
        if (Value == limit)
            return false;
        Value++;
        return true;
    }

    public void Reset() => Value = 0;
}
