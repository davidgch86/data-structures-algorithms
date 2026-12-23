// Usage snippets that appear in chapter 6 of the book.
using Dsa.Chapter04;
using Dsa.Chapter06;

Console.WriteLine(DynamicProgramming.FibonacciMemo(90));
// 2880067194370816120
Console.WriteLine(
    $"{DynamicProgramming.FibonacciTable(10)} "
        + $"{DynamicProgramming.FibonacciTwoValues(10)}"
);
// 55 55

Console.WriteLine(DynamicProgramming.MinCoins(6, [4, 3, 1]));
// 2
Console.WriteLine(
    DynamicProgramming.MinCoins(1385, [500, 100, 50, 25, 10, 5])
);
// 8
Console.WriteLine(
    DynamicProgramming.MinCoins(7, [2, 4]) is null
);
// True

Console.WriteLine(DynamicProgramming.GridPaths(3, 3));
// 6
Console.WriteLine(DynamicProgramming.GridPaths(10, 10));
// 48620

Item[] tools =
[
    new("drill", 8, 56),
    new("saw", 15, 90),
    new("toolbox", 25, 125),
];
var (value, chosen) = DynamicProgramming.Knapsack(tools, 40);
Console.WriteLine(
    $"{value} {string.Join(", ", chosen.Select(i => i.Name))}"
);
// 215 saw, toolbox

Console.WriteLine(DynamicProgramming.Lcs("GATTACA", "TACCAGA"));
// TACA

int[,] grid =
{
    { 4, 5, 6, 1, 3 },
    { 9, 2, 7, 8, 0 },
    { 3, 6, 4, 7, 6 },
    { 1, 8, 2, 9, 5 },
};
Console.WriteLine(
    string.Join(", ", DynamicProgramming.LongestSnake(grid))
);
// 4, 5, 6, 7, 8, 7, 6, 5
