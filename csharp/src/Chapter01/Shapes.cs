namespace Dsa.Chapter01;

// Classes, interfaces and generics (section 1.5).

public interface IShape
{
    double Area();
}

public sealed record Rectangle(double Width, double Height)
    : IShape
{
    public double Area() => Width * Height;
}

public sealed record Circle(double Radius) : IShape
{
    public double Area() => Math.PI * Radius * Radius;
}

public static class Shapes
{
    public static double TotalArea(IEnumerable<IShape> shapes)
    {
        double total = 0;
        foreach (IShape shape in shapes)
            total += shape.Area();
        return total;
    }
}

public sealed record Pair<TFirst, TSecond>(
    TFirst First,
    TSecond Second
)
{
    public Pair<TSecond, TFirst> Swap() => new(Second, First);
}
