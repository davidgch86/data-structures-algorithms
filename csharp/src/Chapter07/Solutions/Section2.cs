namespace Dsa.Chapter07.Solutions;

/// <summary>Section 7.2: numerical algorithms.</summary>
public static class Section2
{
    /// <summary>
    /// Average of f at random points, times the width: an
    /// estimate of the area under f.
    /// </summary>
    public static double EstimateIntegral(
        Func<double, double> f,
        double a,
        double b,
        int samples,
        Random rng
    )
    {
        double total = 0;
        for (int i = 0; i < samples; i++)
            total += f(a + (b - a) * rng.NextDouble());
        return (b - a) * total / samples;
    }
    /// <summary>
    /// Absolute error of EstimatePi for each number of samples.
    /// </summary>
    public static List<double> PiErrors(
        IEnumerable<int> sizes,
        Random rng
    ) =>
        sizes
            .Select(size =>
                Math.Abs(
                    Probabilistic.EstimatePi(size, rng)
                        - Math.PI
                )
            )
            .ToList();
}
