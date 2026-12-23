namespace Dsa.Chapter02;

/// <summary>
/// The most common growth functions, to compare how fast they
/// grow.
/// </summary>
public static class Growth
{
    public static readonly IReadOnlyList<(
        string Name,
        Func<double, double> F
    )> Functions =
    [
        ("1", n => 1),
        ("log n", n => Math.Log2(n)),
        ("n", n => n),
        ("n log n", n => n * Math.Log2(n)),
        ("n^2", n => n * n),
        ("n^3", n => n * n * n),
        ("2^n", n => Math.Pow(2, n)),
    ];

    public static Dictionary<string, double> GrowthRow(double n)
    {
        var row = new Dictionary<string, double>();
        foreach (var (name, f) in Functions)
            row[name] = f(n);
        return row;
    }
}
