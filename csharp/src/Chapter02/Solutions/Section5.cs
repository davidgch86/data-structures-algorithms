namespace Dsa.Chapter02.Solutions;
/// <summary>Section 2.5: big O notation.</summary>
public static class Section5
{
    /// <summary>
    /// Smallest n0 such that f(n) &lt;= c * g(n) for every n
    /// from n0 up to limit.
    /// </summary>
    public static int? FindN0(
        Func<double, double> f,
        Func<double, double> g,
        double c,
        int limit = 10_000
    )
    {
        int? n0 = null;
        for (int n = 1; n <= limit; n++)
        {
            if (f(n) <= c * g(n))
                n0 ??= n;
            else
                n0 = null;
        }
        return n0;
    }
}
