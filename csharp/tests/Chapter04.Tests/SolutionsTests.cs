using Dsa.Chapter04;
using Dsa.Chapter04.Solutions;

namespace Dsa.Chapter04.Tests;

public class SolutionsTests
{
    [Fact]
    public void ChangeBreakdown()
    {
        var breakdown = Section1.ChangeBreakdown(
            1385,
            Greedy.Colones
        );
        Assert.Equal(2, breakdown[500]);
        Assert.Equal(3, breakdown[100]);
        Assert.Equal(5, breakdown.Count);
    }

    [Fact]
    public void ShortestFirstCanLose()
    {
        Meeting[] meetings =
        [
            new("long1", 0, 5),
            new("short", 4, 6),
            new("long2", 5, 10),
        ];
        Assert.Single(Section2.SelectShortestFirst(meetings));
        Assert.Equal(2, Greedy.SelectMeetings(meetings).Count);
    }

    [Fact]
    public void MinRooms()
    {
        Meeting[] meetings =
        [
            new("a", 9, 12),
            new("b", 9, 10),
            new("c", 10, 11),
            new("d", 11, 13),
        ];
        Assert.Equal(2, Section2.MinRooms(meetings));
        Assert.Equal(0, Section2.MinRooms([]));
    }

    [Fact]
    public void FractionalPlan()
    {
        Item[] tools =
        [
            new("drill", 8, 56),
            new("saw", 15, 90),
            new("toolbox", 25, 125),
        ];
        var plan = Section3.FractionalPlan(tools, 40);
        Assert.Equal(
            ["drill", "saw", "toolbox"],
            plan.Select(p => p.Name)
        );
        Assert.Equal(
            17.0 / 25,
            plan[2].Fraction,
            precision: 10
        );
    }

    [Fact]
    public void FirstGreedyFailure()
    {
        Assert.Equal(
            6,
            Section4.FirstGreedyFailure([4, 3, 1], 20)
        );
        Assert.Null(
            Section4.FirstGreedyFailure(Greedy.Colones, 200)
        );
        Assert.Null(
            Section4.FirstGreedyFailure([25, 10, 5, 1], 200)
        );
    }

    [Fact]
    public void SubsetSum()
    {
        Assert.Equal(
            26,
            Section4.SubsetSum([14, 6, 21, 9, 11], 26)!.Sum()
        );
        Assert.Null(Section4.SubsetSum([14, 6, 21, 9, 11], 28));
    }

    [Fact]
    public void PruningExploresFewerNodes()
    {
        (double W, double V)[] data =
        [
            (12, 4),
            (2, 2),
            (1, 1),
            (1, 2),
            (4, 10),
            (3, 7),
            (7, 8),
            (5, 6),
            (6, 9),
            (8, 9),
        ];
        var items = data.Select(
                (d, i) => new Item(i.ToString(), d.W, d.V)
            )
            .ToList();
        Assert.True(
            Section5.KnapsackNodes(items, 15, prune: true)
                < Section5.KnapsackNodes(
                    items,
                    15,
                    prune: false
                )
        );
    }

    [Fact]
    public void CountNQueens()
    {
        Assert.Equal(
            [1, 0, 0, 2, 10, 4, 40, 92],
            Enumerable.Range(1, 8).Select(Section6.CountNQueens)
        );
    }

    [Fact]
    public void BoardToText()
    {
        Assert.Equal(
            ". Q . .\n. . . Q\nQ . . .\n. . Q .",
            Section6.BoardToText([1, 3, 0, 2])
        );
    }

    [Fact]
    public void SolveSudoku()
    {
        int[,] grid =
        {
            { 5, 3, 0, 0, 7, 0, 0, 0, 0 },
            { 6, 0, 0, 1, 9, 5, 0, 0, 0 },
            { 0, 9, 8, 0, 0, 0, 0, 6, 0 },
            { 8, 0, 0, 0, 6, 0, 0, 0, 3 },
            { 4, 0, 0, 8, 0, 3, 0, 0, 1 },
            { 7, 0, 0, 0, 2, 0, 0, 0, 6 },
            { 0, 6, 0, 0, 0, 0, 2, 8, 0 },
            { 0, 0, 0, 4, 1, 9, 0, 0, 5 },
            { 0, 0, 0, 0, 8, 0, 0, 7, 9 },
        };
        Assert.True(Challenges.SolveSudoku(grid));
        for (int r = 0; r < 9; r++)
            Assert.Equal(
                45,
                Enumerable.Range(0, 9).Sum(c => grid[r, c])
            );
    }

    [Fact]
    public void SolveMaze()
    {
        var path = Challenges.SolveMaze([
            "S.#.",
            ".##.",
            "...E",
        ])!;
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((2, 3), path[^1]);
        Assert.Null(Challenges.SolveMaze(["S#E"]));
    }

    [Fact]
    public void SolveSudokuRejectsBrokenClues()
    {
        var solved = new int[9, 9];
        for (int r = 0; r < 9; r++)
        for (int c = 0; c < 9; c++)
            solved[r, c] = (3 * (r % 3) + r / 3 + c) % 9 + 1;
        var copy = (int[,])solved.Clone();
        Assert.True(Challenges.SolveSudoku(copy));
        var full = (int[,])solved.Clone();
        // two equal digits in the first row
        full[0, 0] = full[0, 1];
        copy = (int[,])full.Clone();
        Assert.False(Challenges.SolveSudoku(copy));
        full[8, 8] = 0;
        Assert.False(Challenges.SolveSudoku(full));
    }
}
