namespace Dsa.Chapter10;

/// <summary>Classic uses of stacks and queues.</summary>
public static class Applications
{
    private static readonly Dictionary<char, char> Pairs = new()
    {
        [')'] = '(',
        [']'] = '[',
        ['}'] = '{',
    };

    /// <summary>
    /// True if every bracket is closed by the right one, in the
    /// right order.
    /// </summary>
    public static bool IsBalanced(string text)
    {
        var openBrackets = new LinkedStack<char>();
        foreach (char ch in text)
        {
            if (ch is '(' or '[' or '{')
                openBrackets.Push(ch);
            else if (Pairs.TryGetValue(ch, out char opener))
            {
                if (
                    openBrackets.IsEmpty
                    || openBrackets.Pop() != opener
                )
                    // wrong closer, or nothing to close
                    return false;
            }
        }
        // nothing left open
        return openBrackets.IsEmpty;
    }

    /// <summary>
    /// Evaluate an expression like "3 4 + 2 *" (that is, (3 +
    /// 4) * 2).
    /// </summary>
    public static double EvaluatePostfix(string expression)
    {
        var operands = new LinkedStack<double>();
        foreach (
            string token in expression.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            if (token is "+" or "-" or "*" or "/")
            {
                // the top is the RIGHT operand
                double right = operands.Pop(),
                    left = operands.Pop();
                operands.Push(
                    token switch
                    {
                        "+" => left + right,
                        "-" => left - right,
                        "*" => left * right,
                        _ => left / right,
                    }
                );
            }
            else
                operands.Push(
                    double.Parse(
                        token,
                        System
                            .Globalization
                            .CultureInfo
                            .InvariantCulture
                    )
                );
        }
        double result = operands.Pop();
        if (!operands.IsEmpty)
            throw new ArgumentException("Too many operands.");
        return result;
    }

    /// <summary>
    /// Fewest steps from S to E moving up, down, left or right;
    /// -1 if E cannot be reached.
    /// </summary>
    public static int ShortestPath(string[] maze)
    {
        int rows = maze.Length,
            cols = maze[0].Length;
        var start = (
            from r in Enumerable.Range(0, rows)
            from c in Enumerable.Range(0, cols)
            where maze[r][c] == 'S'
            select (r, c)
        ).First();
        var distance = new Dictionary<(int, int), int>
        {
            [start] = 0,
        };
        // cells seen but not yet explored
        var pending = new Queue<(int R, int C)>([start]);
        while (pending.Count > 0)
        {
            // the oldest one first
            var (r, c) = pending.Dequeue();
            if (maze[r][c] == 'E')
                return distance[(r, c)];
            foreach (
                var (nr, nc) in new[]
                {
                    (r - 1, c),
                    (r + 1, c),
                    (r, c - 1),
                    (r, c + 1),
                }
            )
            {
                if (
                    nr >= 0
                    && nr < rows
                    && nc >= 0
                    && nc < cols
                    && maze[nr][nc] != '#'
                    && !distance.ContainsKey((nr, nc))
                )
                {
                    distance[(nr, nc)] = distance[(r, c)] + 1;
                    pending.Enqueue((nr, nc));
                }
            }
        }
        return -1;
    }
}
