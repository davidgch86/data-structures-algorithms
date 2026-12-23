namespace Dsa.Chapter03.Solutions;

/// <summary>Section 3.2: the call stack.</summary>
public static class Section2
{
    public static (int, List<string>) SumToTrace(
        int n,
        int depth = 0
    )
    {
        string indent = new(' ', 2 * depth);
        if (n == 0)
            return (0, [$"{indent}SumTo(0) returns 0"]);
        var (below, inner) = SumToTrace(n - 1, depth + 1);
        int result = n + below;
        List<string> lines =
        [
            $"{indent}SumTo({n}) calls SumTo({n - 1})",
            .. inner,
            $"{indent}SumTo({n}) returns {result}",
        ];
        return (result, lines);
    }
}
