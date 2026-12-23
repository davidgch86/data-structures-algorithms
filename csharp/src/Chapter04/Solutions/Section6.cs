namespace Dsa.Chapter04.Solutions;

/// <summary>Section 4.6: the n queens.</summary>
public static class Section6
{
    public static int CountNQueens(int n)
    {
        var columns = new HashSet<int>();
        // row - col is the same along a diagonal
        var diagonals = new HashSet<int>();
        // row + col is the same along an anti-diagonal
        var antiDiagonals = new HashSet<int>();

        int Place(int row)
        {
            if (row == n)
                return 1;
            int count = 0;
            for (int col = 0; col < n; col++)
            {
                if (
                    columns.Contains(col)
                    || diagonals.Contains(row - col)
                    || antiDiagonals.Contains(row + col)
                )
                    continue;
                columns.Add(col);
                diagonals.Add(row - col);
                antiDiagonals.Add(row + col);
                count += Place(row + 1);
                columns.Remove(col);
                diagonals.Remove(row - col);
                antiDiagonals.Remove(row + col);
            }
            return count;
        }

        return Place(0);
    }

    public static string BoardToText(
        IReadOnlyList<int> columns
    ) =>
        string.Join(
            "\n",
            columns.Select(col =>
                string.Join(
                    " ",
                    Enumerable
                        .Range(0, columns.Count)
                        .Select(c => c == col ? "Q" : ".")
                )
            )
        );
}
