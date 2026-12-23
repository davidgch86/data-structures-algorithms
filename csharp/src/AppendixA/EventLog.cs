using Dsa.Chapter14;

namespace Dsa.AppendixA;

public sealed record Event(
    DateTime When,
    int Sequence,
    string User,
    string Description
) : IComparable<Event>
{
    // Sequence: two events in the same instant still differ.
    public int CompareTo(Event? other) =>
        other is null
            ? 1
            : (When, Sequence).CompareTo(
                (other.When, other.Sequence)
            );
}

/// <summary>
/// Every action goes into an AVL tree ordered by time, as the
/// project asked.
/// </summary>
public class EventLog(Func<DateTime>? clock = null)
{
    private readonly AvlTree<Event> tree = new();
    // tests pass a fake clock
    private readonly Func<DateTime> clock = clock
        ?? (() => DateTime.Now);

    public int Count { get; private set; }
    public int Height => tree.Height;
    // O(log n)
    public Event Record(string user, string description)
    {
        var e = new Event(clock(), Count, user, description);
        Restore(e);
        return e;
    }

    public void Restore(Event e)
    {
        tree.Insert(e);
        Count = Math.Max(Count, e.Sequence + 1);
    }

    /// <summary>
    /// Range search: skip every subtree that cannot hold a
    /// matching event.
    /// </summary>
    public List<Event> Between(DateTime start, DateTime end)
    {
        var found = new List<Event>();
        Between(tree.Root, start, end, found);
        return found;
    }

    private static void Between(
        AvlNode<Event>? node,
        DateTime start,
        DateTime end,
        List<Event> found
    )
    {
        if (node is null)
            return;
        // there may be matches on the left
        if (start <= node.Value.When)
            Between(node.Left, start, end, found);
        if (start <= node.Value.When && node.Value.When <= end)
            found.Add(node.Value);
        // there may be matches on the right
        if (node.Value.When <= end)
            Between(node.Right, start, end, found);
    }

    public List<Event> All() =>
        Between(DateTime.MinValue, DateTime.MaxValue);
}
