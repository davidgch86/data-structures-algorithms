using System.Globalization;
using Dsa.Chapter10;
using Dsa.Chapter14;

namespace Dsa.AppendixA;

public static class Traversal
{
    /// <summary>
    /// Left, root, right: a search tree comes out sorted.
    /// </summary>
    public static IEnumerable<T> InOrder<T>(AvlNode<T>? node)
    {
        if (node is null)
            yield break;
        foreach (var value in InOrder(node.Left))
            yield return value;
        yield return node.Value;
        foreach (var value in InOrder(node.Right))
            yield return value;
    }
}

public sealed record Measurement
{
    public Measurement(
        DateOnly day,
        double weight,
        double fat,
        double muscle,
        double water,
        string note = ""
    )
    {
        if (weight <= 0)
            throw new ArgumentException(
                $"Weight must be positive, got {weight}."
            );
        foreach (
            var (name, value) in new[]
            {
                ("fat", fat),
                ("muscle", muscle),
                ("water", water),
            }
        )
            if (value is < 0 or > 100)
                throw new ArgumentException(
                    $"{name} must be a percentage, got {value}."
                );
        (Day, Weight, Fat, Muscle, Water, Note) = (
            day,
            weight,
            fat,
            muscle,
            water,
            note
        );
    }
    public DateOnly Day { get; }
    // kilograms
    public double Weight { get; }
    // percentages from 0 to 100
    public double Fat { get; }
    public double Muscle { get; }
    public double Water { get; }
    public string Note { get; }

    public double this[string name] =>
        name switch
        {
            "weight" => Weight,
            "fat" => Fat,
            "muscle" => Muscle,
            "water" => Water,
            _ => throw new ArgumentException(
                $"Unknown measure: {name}"
            ),
        };
}

public class ClientRecord(string client)
{
    private static readonly string[] Measures =
    [
        "weight",
        "fat",
        "muscle",
        "water",
    ];
    // sorted by day; the counter breaks ties by arrival
    private readonly AvlTree<(
        DateOnly Day,
        int Arrival,
        Measurement Value
    )> history = new();
    private int count;

    public string Client { get; } = client;
    // O(log n)
    public void Add(Measurement measurement) =>
        history.Insert((measurement.Day, count++, measurement));
    // oldest first
    public List<Measurement> History() =>
        [
            .. Traversal
                .InOrder(history.Root)
                .Select(entry => entry.Value),
        ];
    /// <summary>
    /// Change from the first measurement to the last one.
    /// </summary>
    public Dictionary<string, double> Progress()
    {
        var all = History();
        if (all.Count < 2)
            return [];
        return Measures.ToDictionary(
            name => name,
            name => Math.Round(all[^1][name] - all[0][name], 1)
        );
    }
    /// <summary>
    /// A text bar chart: good enough to see a trend in the
    /// console. The shortest bar is the lowest value, not zero,
    /// so a change of one or two kilograms still shows.
    /// </summary>
    public List<string> Chart(string name, int width = 30)
    {
        var all = History();
        double low = all.Count == 0 ? 0 : all.Min(m => m[name]);
        double top = all.Count == 0 ? 0 : all.Max(m => m[name]);
        var lines = new List<string>();
        foreach (var m in all)
        {
            var hashes = new string(
                '#',
                Bar(m[name], low, top - low, width)
            );
            lines.Add(
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{m.Day:yyyy-MM-dd} {hashes} {m[name]:0.0}"
                )
            );
        }
        return lines;
    }

    /// <summary>
    /// From 1 hash for the lowest value to width for the top.
    /// </summary>
    private static int Bar(
        double value,
        double low,
        double span,
        int width
    )
    {
        if (span == 0)
            // every value is the same; avoid dividing by zero
            return width;
        var share = (value - low) / span;
        return 1 + (int)Math.Round((width - 1) * share);
    }
}
/// <summary>
/// Clients are attended in the order they arrive: first in,
/// first out.
/// </summary>
public class WaitingRoom
{
    private readonly LinkedQueue<string> queue = new();
    // O(1)
    public void CheckIn(string client) => queue.Enqueue(client);
    // O(1)
    public string AttendNext() => queue.Dequeue();

    public int Size => queue.Size;
}
