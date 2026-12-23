namespace Dsa.Chapter05.Solutions;

/// <summary>Section 5.4: the towers of Hanoi.</summary>
public static class Section4
{
    /// <summary>
    /// Number of moves for n disks, from the recurrence M(n) =
    /// 2 M(n - 1) + 1.
    /// </summary>
    public static ulong HanoiCount(int n) =>
        n == 0 ? 0 : 2 * HanoiCount(n - 1) + 1;
    /// <summary>
    /// Play the moves and check that no disk ever lands on a
    /// smaller one.
    /// </summary>
    public static bool IsValidSolution(
        int n,
        IEnumerable<(string From, string To)> moves
    )
    {
        var pegs = new Dictionary<string, Stack<int>>
        {
            ["A"] = new(Enumerable.Range(1, n).Reverse()),
            ["B"] = new(),
            ["C"] = new(),
        };
        foreach (var (from, to) in moves)
        {
            if (pegs[from].Count == 0)
                return false;
            int disk = pegs[from].Peek();
            if (pegs[to].Count > 0 && pegs[to].Peek() < disk)
                return false;
            pegs[to].Push(pegs[from].Pop());
        }
        return pegs["C"].Count == n;
    }
}
