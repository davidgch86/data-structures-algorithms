namespace Dsa.Chapter12.Solutions;
/// <summary>
/// Section 12.7: choosing a sort and using your language's
/// tools.
/// </summary>
public static class Section7
{
    /// <summary>
    /// The k most frequent words; ties in alphabetical order.
    /// </summary>
    public static List<string> TopKFrequent(
        IEnumerable<string> words,
        int k
    ) =>
        [
            .. words
                .CountBy(w => w)
                .OrderByDescending(pair => pair.Value)
                .ThenBy(
                    pair => pair.Key,
                    StringComparer.Ordinal
                )
                .Take(k)
                .Select(pair => pair.Key),
        ];
    /// <summary>
    /// Order of service for (name, priority) pairs using
    /// PriorityQueue; larger priority first.
    /// </summary>
    public static List<string> Schedule(
        IList<(string Name, int Priority)> tasks
    )
    {
        var queue = new PriorityQueue<string, (int, int)>();
        for (int i = 0; i < tasks.Count; i++)
            // smallest priority goes first
            queue.Enqueue(
                tasks[i].Name,
                (-tasks[i].Priority, i)
            );
        var order = new List<string>();
        while (queue.Count > 0)
            order.Add(queue.Dequeue());
        return order;
    }
}
