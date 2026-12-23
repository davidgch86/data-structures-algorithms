# Chapter 4: Greedy Algorithms and Backtracking — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter04/solutions/`](../../python/src/dsa/chapter04/solutions/)
- C#: [`csharp/src/Chapter04/Solutions/`](../../csharp/src/Chapter04/Solutions/)
- Questions without code: [`chapter-04-answers.md`](chapter-04-answers.md)

## 4.1 The greedy idea: the best at each step

1. **Change, coin by coin.** `greedy_change` / `GreedyChange` returns the coins one by one, but it's more useful for the cashier to know how many of each kind to hand over. Write `change_breakdown(amount, coins)` / `ChangeBreakdown(amount, coins)`, which uses the greedy rule and groups the result.

    **Takes:** the amount and the list of coins, from largest to smallest.\
    **Returns:** a dictionary from each coin to how many are handed over. Coins that aren't used don't appear.\
    **Example:** `change_breakdown(1385, COLONES)` / `ChangeBreakdown(1385, Greedy.Colones)` gives two ₡500 coins, three ₡100 coins, and one each of ₡50, ₡25, and ₡10.

2. **Find the failure by hand.** *(No code.)* With coins of 1, 7, and 10, the greedy rule doesn't always hand over the fewest coins. Try the amounts one by one from 1 and compare how many coins the greedy rule gives with how many would be enough.

    **Expected answer:** the smallest amount where the greedy rule uses too many coins, with both ways of paying it.\
    **Hint:** amounts below 7 can only be paid with 1s, so it can't fail there.

## 4.2 When it works: choosing meetings

1. **Shortest first.** A tempting greedy rule for choosing meetings is to take the shortest ones first. Write `select_shortest_first(meetings)` / `SelectShortestFirst(meetings)`, which walks the meetings from shortest to longest and takes each one that doesn't clash with those already chosen. Then find, with pencil and paper, three meetings where this rule chooses fewer than `select_meetings` / `SelectMeetings`.

    **Takes:** a list of meetings (`Meeting`).\
    **Returns:** the list of chosen meetings.\
    **Example:** with the five meetings in this section it chooses `standup`, `review`, and `lunch`, just like `select_meetings`. Your counterexample should give a different result.\
    **Hint:** a short meeting that overlaps two long ones that don't clash with each other.

2. **How many rooms do you need?** Now every meeting has to take place, and two meetings that overlap need different rooms. Write `min_rooms(meetings)` / `MinRooms(meetings)`.

    **Takes:** a list of meetings.\
    **Returns:** the smallest number of rooms that fits them all.\
    **Example:** with the five meetings in this section it returns 2.\
    **Hint:** walk the meetings by start time and keep, in a priority queue (`heapq` / `PriorityQueue`), the time at which each room frees up. If the one that frees up first is already free, reuse it; if not, open another.

## 4.3 The fractional knapsack

1. **The loading plan.** `fractional_knapsack` / `FractionalKnapsack` only tells you the total value. Write `fractional_plan(items, capacity)` / `FractionalPlan(items, capacity)`, which also says how much of each tool you take.

    **Takes:** the list of tools (`Item`) and the capacity of the knapsack.\
    **Returns:** a list of pairs (name, fraction), in the order they are loaded. The fraction goes from 0 to 1; tools that don't fit don't appear.\
    **Example:** with the three tools in this section and capacity 40, you take the whole drill (1), the whole saw (1), and 0.68 of the toolbox.

## 4.4 Backtracking: try, explore, and undo

1. **When does the greedy rule fail?** With coins of 4, 3, and 1, the greedy rule pays 6 with three coins (4 + 1 + 1), but two are enough (3 + 3). Write `first_greedy_failure(coins, limit)` / `FirstGreedyFailure(coins, limit)`, which finds the first amount where that happens.

    **Takes:** the list of coins, from largest to smallest, and the highest amount to check.\
    **Returns:** the first amount between 1 and `limit` where the greedy rule uses more coins than the best way, or `None` / `null` if there's none.\
    **Example:** with \[4, 3, 1\] and limit 20 it returns 6; with \[1, 7, 10\], 14; with coins of 25, 10, 5, and 1 and limit 100, `None` / `null`.\
    **Hint:** walk the amounts from 1 and compare the number of coins from `greedy_change` / `GreedyChange` with that from `min_coins` / `MinCoins`.

2. **Gift cards.** You have several gift cards that can't be used partially, and you want to pay an exact amount. Each card is used at most once. Write `subset_sum(numbers, target)` / `SubsetSum(numbers, target)` with backtracking.

    **Takes:** the list with the balance of each card and the amount to pay.\
    **Returns:** a list with the cards that add up to exactly that amount, or `None` / `null` if there's no way.\
    **Example:** with 14, 6, 21, 9, and 11, for 26 it returns \[6, 9, 11\]; for 28, `None` / `null`.\
    **Hint:** each card gives two branches, use it or not. If what's left to pay reaches 0, you're done; if it goes negative or you run out of cards, that branch is no good.

## 4.5 The 0/1 knapsack with backtracking

1. **How much does pruning save?** Write `knapsack_nodes(items, capacity, prune)` / `KnapsackNodes(items, capacity, prune)`: the same search as in this section, but instead of the best load it returns how many calls it made. The `prune` parameter turns pruning with the fractional knapsack on or off.

    **Takes:** the list of tools, the capacity, and whether to prune.\
    **Returns:** the number of recursive calls.\
    **Example:** with the three tools in the section and capacity 40, it's 14 calls without pruning and 12 with pruning. Then try it with ten made-up tools: the difference grows a lot.\
    **Hint:** use a counter that goes up on entering each call.

## 4.6 The n queens

1. **All the solutions.** `n_queens` / `NQueens` stops at the first solution. Write `count_n_queens(n)` / `CountNQueens(n)`, which counts them all.

    **Takes:** the size of the board, n.\
    **Returns:** how many ways there are to place n queens without them attacking each other.\
    **Example:** for 4 queens there are 2; for 8, 92.\
    **Hint:** keep the occupied columns and diagonals in sets, so that checking a square costs O(1). On one diagonal, `row - col` is constant; on the other, `row + col`.

2. **Draw the board.** Write `board_to_text(columns)` / `BoardToText(columns)`, which draws a solution as in figure 4.2.

    **Takes:** the list of columns, as `n_queens` / `NQueens` returns it: position `row` holds the column of that row's queen.\
    **Returns:** a string with one line per row, a `Q` where there's a queen and a `.` on the other squares, separated by spaces.\
    **Example:** for \[1, 3, 0, 2\], the first line is `. Q . .` and the last, `. . Q .`.

## 4.8 End-of-chapter challenges

1. **Sudoku.** Write `solve_sudoku(grid)` / `SolveSudoku(grid)`, which completes a sudoku with backtracking.

    **Takes:** a 9 × 9 grid, where 0 is an empty square. The function fills it in place.\
    **Returns:** `True` / `true` if it found a solution, or `False` / `false` if the sudoku has none.\
    **Hint:** find the first empty square and try the digits from 1 to 9 that don't repeat in its row, its column, or its 3 × 3 box. If none works, set it back to 0 and backtrack.

2. **Maze.** Write `solve_maze(maze)` / `SolveMaze(maze)`, which finds a path from `S` to `E` moving only up, down, left, or right.

    **Takes:** the maze as a list of lines of text, where `#` is a wall and `.` a corridor.\
    **Returns:** the list of squares (row, column) on the path, from `S` to `E`, or `None` / `null` if there's no way out.\
    **Example:** for `S.#`, `..#`, and `#.E` it returns (0, 0), (0, 1), (1, 1), (2, 1), and (2, 2).\
    **Hint:** mark the visited squares so you don't go in circles, and remove from the path the square you back out of.

3. **Costa Rica's coins and bills.** *(No new code.)* Use `first_greedy_failure` / `FirstGreedyFailure` to find out whether Costa Rica's system of coins and bills, from ₡5 to ₡50,000, is canonical.

    **Expected answer:** whether it's canonical and, if not, the first amount where it fails.\
    **Hint:** with large amounts, `min_coins` / `MinCoins` takes a long time. Start with a small limit; in chapter 6 you'll see how to do it quickly.
