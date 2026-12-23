namespace Dsa.Chapter07.Solutions;

/// <summary>Section 7.5: random pivots.</summary>
public static class Section5
{
    /// <summary>
    /// Median with QuickSelect: the middle value, or the mean
    /// of the two middle values.
    /// </summary>
    public static double Median(
        IReadOnlyList<int> values,
        Random rng
    )
    {
        int n = values.Count;
        if (n % 2 == 1)
            return Probabilistic.QuickSelect(
                values,
                n / 2,
                rng
            );
        return (
                Probabilistic.QuickSelect(
                    values,
                    n / 2 - 1,
                    rng
                )
                + Probabilistic.QuickSelect(values, n / 2, rng)
            ) / 2.0;
    }

    public static List<int> RandomizedQuicksort(
        IReadOnlyList<int> values,
        Random rng
    )
    {
        if (values.Count <= 1)
            return [.. values];
        int pivot = values[rng.Next(values.Count)];
        return
        [
            .. RandomizedQuicksort(
                values.Where(v => v < pivot).ToList(),
                rng
            ),
            .. values.Where(v => v == pivot),
            .. RandomizedQuicksort(
                values.Where(v => v > pivot).ToList(),
                rng
            ),
        ];
    }
}
