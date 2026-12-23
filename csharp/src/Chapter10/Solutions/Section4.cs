namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.4: the queue.</summary>
public static class Section4
{
    /// <summary>
    /// Pass the sponge `passes` times; whoever holds it is free
    /// and leaves. The last one left washes the dishes.
    /// </summary>
    public static string HotPotato(
        IEnumerable<string> names,
        int passes
    )
    {
        var circle = new LinkedQueue<string>();
        foreach (string name in names)
            circle.Enqueue(name);
        while (circle.Size > 1)
        {
            for (int i = 0; i < passes; i++)
                // the front goes to the back
                circle.Enqueue(circle.Dequeue());
            // holding the potato: out
            circle.Dequeue();
        }
        return circle.Dequeue();
    }
}
/// <summary>
/// Keeps only the last `capacity` messages, dropping the oldest
/// when full.
/// </summary>
public class RecentMessages(int capacity)
{
    private readonly CircularQueue<string> queue = new(
        capacity
    );

    public void Add(string message)
    {
        if (queue.IsFull)
            queue.Dequeue();
        queue.Enqueue(message);
    }

    public List<string> All()
    {
        var items = new List<string>();
        int count = queue.Size;
        for (int i = 0; i < count; i++)
        {
            string item = queue.Dequeue();
            items.Add(item);
            queue.Enqueue(item);
        }
        return items;
    }
}
