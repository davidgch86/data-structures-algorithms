namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.5: a simple priority queue.</summary>
public static class Section5
{
    /// <summary>
    /// Names in the order the JobQueue serves them.
    /// </summary>
    public static List<string> ProcessInOrder(
        IEnumerable<Job> jobs
    )
    {
        var queue = new JobQueue();
        foreach (Job job in jobs)
            queue.Enqueue(job);
        var order = new List<string>();
        while (queue.Names.Any())
            order.Add(queue.Dequeue().Name);
        return order;
    }
}
/// <summary>
/// Same idea, but a SMALLER number means more urgent (like a
/// ticket number).
/// </summary>
public class LowestFirstQueue
{
    private readonly List<Job> jobs = [];

    public void Enqueue(Job job)
    {
        int position = jobs.FindIndex(other =>
            job.Priority < other.Priority
        );
        jobs.Insert(
            position == -1 ? jobs.Count : position,
            job
        );
    }

    public Job Dequeue()
    {
        if (jobs.Count == 0)
            throw new InvalidOperationException(
                "The queue is empty."
            );
        Job job = jobs[0];
        jobs.RemoveAt(0);
        return job;
    }
}
