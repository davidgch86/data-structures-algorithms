namespace Dsa.Chapter08.Solutions;

/// <summary>
/// Coefficients from the constant term up: [1, 0, 3] is 1 +
/// 3x^2. No trailing zeros.
/// </summary>
public sealed class Polynomial : IEquatable<Polynomial>
{
    private readonly int[] coefficients;

    public Polynomial(IEnumerable<int> coefficients)
    {
        var trimmed = coefficients.ToList();
        while (trimmed.Count > 0 && trimmed[^1] == 0)
            trimmed.RemoveAt(trimmed.Count - 1);
        this.coefficients = [.. trimmed];
    }
    // -1 for the zero polynomial
    public int Degree => coefficients.Length - 1;

    public long Evaluate(long x)
    {
        long result = 0;
        // Horner's rule
        for (int i = coefficients.Length - 1; i >= 0; i--)
            result = result * x + coefficients[i];
        return result;
    }

    public static Polynomial operator +(
        Polynomial p,
        Polynomial q
    )
    {
        int size = Math.Max(
            p.coefficients.Length,
            q.coefficients.Length
        );
        return new Polynomial(
            Enumerable
                .Range(0, size)
                .Select(i => p.At(i) + q.At(i))
        );
    }

    public static Polynomial operator *(
        Polynomial p,
        Polynomial q
    )
    {
        if (
            p.coefficients.Length == 0
            || q.coefficients.Length == 0
        )
            return new Polynomial([]);
        var result = new int[
            p.coefficients.Length + q.coefficients.Length - 1
        ];
        for (int i = 0; i < p.coefficients.Length; i++)
        for (int j = 0; j < q.coefficients.Length; j++)
            result[i + j] +=
                p.coefficients[i] * q.coefficients[j];
        return new Polynomial(result);
    }

    public bool Equals(Polynomial? other) =>
        other is not null
        && coefficients.SequenceEqual(other.coefficients);

    public override bool Equals(object? obj) =>
        Equals(obj as Polynomial);

    public override int GetHashCode() =>
        coefficients.Aggregate(17, (hash, c) => hash * 31 + c);

    private int At(int i) =>
        i < coefficients.Length ? coefficients[i] : 0;
}

/// <summary>
/// A time of day from 00:00 to 23:59. Adding minutes wraps
/// around midnight.
/// </summary>
public readonly struct ClockTime
{
    // one number inside, two outside
    private readonly int totalMinutes;

    public ClockTime(int hours, int minutes)
    {
        if (hours is < 0 or >= 24 || minutes is < 0 or >= 60)
            throw new ArgumentException(
                "Not a valid time of day."
            );
        totalMinutes = hours * 60 + minutes;
    }

    public int Hours => totalMinutes / 60;
    public int Minutes => totalMinutes % 60;

    public ClockTime AddMinutes(int amount)
    {
        int total =
            ((totalMinutes + amount) % (24 * 60) + 24 * 60)
            % (24 * 60);
        return new ClockTime(total / 60, total % 60);
    }

    public override string ToString() =>
        $"{Hours:D2}:{Minutes:D2}";
}
