namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.6: breadth-first search.</summary>
public static class Section6
{
    /// <summary>
    /// The cells of a shortest path from S to E (both
    /// included); empty if there is none.
    /// </summary>
    public static List<(int R, int C)> ShortestRoute(
        string[] maze
    )
    {
        int rows = maze.Length,
            cols = maze[0].Length;
        var start = (
            from r in Enumerable.Range(0, rows)
            from c in Enumerable.Range(0, cols)
            where maze[r][c] == 'S'
            select (r, c)
        ).First();
        var cameFrom = new Dictionary<(int, int), (int, int)?>
        {
            [start] = null,
        };
        var pending = new Queue<(int R, int C)>([start]);
        while (pending.Count > 0)
        {
            var cell = pending.Dequeue();
            var (r, c) = cell;
            if (maze[r][c] == 'E')
            {
                var path = new List<(int, int)>();
                // walk back to S
                for (
                    (int, int)? step = cell;
                    step is not null;
                    step = cameFrom[step.Value]
                )
                    path.Add(step.Value);
                path.Reverse();
                return path;
            }
            foreach (
                var next in new[]
                {
                    (r - 1, c),
                    (r + 1, c),
                    (r, c - 1),
                    (r, c + 1),
                }
            )
            {
                var (nr, nc) = next;
                bool inside =
                    nr >= 0
                    && nr < rows
                    && nc >= 0
                    && nc < cols;
                if (
                    inside
                    && maze[nr][nc] != '#'
                    && !cameFrom.ContainsKey(next)
                )
                {
                    cameFrom[next] = cell;
                    pending.Enqueue(next);
                }
            }
        }
        return [];
    }
}
