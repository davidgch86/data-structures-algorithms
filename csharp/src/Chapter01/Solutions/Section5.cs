namespace Dsa.Chapter01.Solutions;

// Section 1.5: classes, interfaces and generics.

public sealed record Square(double Side) : IShape
{
    public double Area() => Side * Side;
}

public sealed class TallyCounter
{
    public int Count { get; private set; }

    public void Click() => Count++;

    public void Reset() => Count = 0;
}

public static class Section5
{
    public static T LastOrDefault<T>(
        IReadOnlyList<T> items,
        T defaultValue
    ) => items.Count > 0 ? items[^1] : defaultValue;
}
