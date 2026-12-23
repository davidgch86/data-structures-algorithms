using System.Diagnostics;

namespace Dsa.Chapter09.Solutions;

public static class Section6
{
    /// <summary>
    /// Exercise 9.6.1: time to add n items at the front of a
    /// List and of a LinkedList.
    /// </summary>
    public static (
        TimeSpan ListTime,
        TimeSpan LinkedListTime
    ) MeasureFrontInsertions(int n)
    {
        var stopwatch = Stopwatch.StartNew();
        var list = new List<int>();
        // O(n) each time
        for (var i = 0; i < n; i++)
            list.Insert(0, i);
        var listTime = stopwatch.Elapsed;

        stopwatch.Restart();
        var linkedList = new LinkedList<int>();
        // O(1) each time
        for (var i = 0; i < n; i++)
            linkedList.AddFirst(i);
        var linkedListTime = stopwatch.Elapsed;

        return (listTime, linkedListTime);
    }
}
