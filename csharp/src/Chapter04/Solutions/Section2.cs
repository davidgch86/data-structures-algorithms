namespace Dsa.Chapter04.Solutions;

/// <summary>Section 4.2: when greedy works.</summary>
public static class Section2
{
    /// <summary>
    /// A tempting greedy rule that is NOT always optimal.
    /// </summary>
    public static List<Meeting> SelectShortestFirst(
        IEnumerable<Meeting> meetings
    )
    {
        var chosen = new List<Meeting>();
        foreach (
            Meeting meeting in meetings.OrderBy(m =>
                m.End - m.Start
            )
        )
        {
            if (
                chosen.All(c =>
                    meeting.End <= c.Start
                    || meeting.Start >= c.End
                )
            )
                chosen.Add(meeting);
        }
        return chosen;
    }

    public static int MinRooms(IEnumerable<Meeting> meetings)
    {
        // the end time of each busy room
        var roomsFreeAt = new PriorityQueue<int, int>();
        foreach (
            Meeting meeting in meetings.OrderBy(m => m.Start)
        )
        {
            if (
                roomsFreeAt.Count > 0
                && roomsFreeAt.Peek() <= meeting.Start
            )
                // reuse the room that frees first
                roomsFreeAt.Dequeue();
            roomsFreeAt.Enqueue(meeting.End, meeting.End);
        }
        return roomsFreeAt.Count;
    }
}
