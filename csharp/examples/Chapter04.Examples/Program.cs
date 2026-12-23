// Usage snippets that appear in chapter 4 of the book.
using Dsa.Chapter04;

Console.WriteLine(
    string.Join(", ", Greedy.GreedyChange(1385, Greedy.Colones))
);
// 500, 500, 100, 100, 100, 50, 25, 10
Console.WriteLine(
    string.Join(", ", Greedy.GreedyChange(6, [4, 3, 1]))
);
// 4, 1, 1
Console.WriteLine(
    string.Join(", ", Backtracking.MinCoins(6, [4, 3, 1])!)
);
// 3, 3

Meeting[] meetings =
[
    new("design", 9, 12),
    new("standup", 9, 10),
    new("review", 10, 11),
    new("lunch", 11, 13),
    new("demo", 12, 14),
];
Console.WriteLine(
    string.Join(
        ", ",
        Greedy.SelectMeetings(meetings).Select(m => m.Name)
    )
);
// standup, review, lunch

Item[] tools =
[
    new("drill", 8, 56),
    new("saw", 15, 90),
    new("toolbox", 25, 125),
];
Console.WriteLine(Greedy.FractionalKnapsack(tools, 40));
// 231
Console.WriteLine(
    string.Join(
        ", ",
        Greedy.GreedyKnapsack01(tools, 40).Select(i => i.Name)
    )
);
// drill, saw
var (value, chosen) = Backtracking.Knapsack(tools, 40);
Console.WriteLine(
    $"{value} {string.Join(", ", chosen.Select(i => i.Name))}"
);
// 215 saw, toolbox

Console.WriteLine(string.Join(", ", Backtracking.NQueens(8)!));
// 0, 4, 7, 5, 2, 6, 1, 3
