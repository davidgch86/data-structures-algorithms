namespace Dsa.Chapter15.Solutions;

/// <summary>Chapter 15 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Fewest one-letter changes from start to goal, every step
    /// a word in the list (BFS).
    /// </summary>
    public static int WordLadder(
        string start,
        string goal,
        IEnumerable<string> words
    )
    {
        var dictionary = new HashSet<string>(words);
        // every letter in the list, so ñ and accents work too
        var letters = new SortedSet<char>(
            dictionary.SelectMany(w => w)
        );
        var steps = new Dictionary<string, int> { [start] = 0 };
        var pending = new Queue<string>([start]);
        while (pending.Count > 0)
        {
            string word = pending.Dequeue();
            if (word == goal)
                return steps[word];
            for (int i = 0; i < word.Length; i++)
            {
                foreach (char letter in letters)
                {
                    string candidate = string.Concat(
                        word.AsSpan(0, i),
                        letter.ToString(),
                        word.AsSpan(i + 1)
                    );
                    if (
                        dictionary.Contains(candidate)
                        && steps.TryAdd(
                            candidate,
                            steps[word] + 1
                        )
                    )
                        pending.Enqueue(candidate);
                }
            }
        }
        return -1;
    }
    /// <summary>
    /// Shortest distance between every pair: allow each vertex
    /// k in turn as a stopover. O(V³).
    /// </summary>
    public static double[,] FloydWarshall(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        // a copy, so the input stays as it was
        var dist = (double[,])matrix.Clone();
        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (dist[i, k] + dist[k, j] < dist[i, j])
                        dist[i, j] = dist[i, k] + dist[k, j];
                }
            }
        }
        return dist;
    }
    /// <summary>
    /// Fewest knight jumps between two squares of an n x n
    /// board.
    /// </summary>
    public static int KnightMoves(
        int n,
        (int R, int C) start,
        (int R, int C) goal
    )
    {
        (int, int)[] jumps =
        [
            (1, 2),
            (2, 1),
            (2, -1),
            (1, -2),
            (-1, -2),
            (-2, -1),
            (-2, 1),
            (-1, 2),
        ];
        var steps = new Dictionary<(int, int), int>
        {
            [start] = 0,
        };
        var pending = new Queue<(int R, int C)>([start]);
        while (pending.Count > 0)
        {
            var square = pending.Dequeue();
            if (square == goal)
                return steps[square];
            foreach (var (dr, dc) in jumps)
            {
                var next = (R: square.R + dr, C: square.C + dc);
                if (
                    next.R >= 0
                    && next.R < n
                    && next.C >= 0
                    && next.C < n
                    && steps.TryAdd(next, steps[square] + 1)
                )
                    pending.Enqueue(next);
            }
        }
        return -1;
    }
}
