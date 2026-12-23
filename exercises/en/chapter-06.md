# Chapter 6: Dynamic Programming — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter06/solutions/`](../../python/src/dsa/chapter06/solutions/)
- C#: [`csharp/src/Chapter06/Solutions/`](../../csharp/src/Chapter06/Solutions/)

## 6.1 Remembering instead of recomputing: memoization

1. **The frog and the stones.** A frog crosses a river jumping from stone to stone. With each jump it moves forward one stone or two. Write `climb_stairs(n)` / `ClimbStairs(n)` with memoization.

    **Takes:** the number of the stone it wants to reach.\
    **Returns:** how many different ways it can get there.\
    **Example:** it can reach stone 1 in only one way; stone 5, in 8.\
    **Hint:** think about where it could have made its last jump from.

2. **Tribonacci.** Write `tribonacci(n)` / `Tribonacci(n)` with memoization. It's like Fibonacci, but each value is the sum of the **three** before it: 0, 0, 1, 1, 2, 4, 7, 13…

    **Takes:** the position n, counting from 0.\
    **Returns:** the value at that position.\
    **Example:** tribonacci(7) = 13.

## 6.2 Filling in a table: tabulation

1. **The frog, with a table.** Write `climb_stairs_table(n)` / `ClimbStairsTable(n)`: the frog problem again, now filling a table from the bottom up, without recursion.

    **Takes and returns:** the same as `climb_stairs` / `ClimbStairs`.\
    **Example:** for 5 it returns 8.

2. **Coffee stands.** You're going to set up coffee stands along a street and you know the expected profit of each block, but the permit doesn't allow stands on two blocks in a row. Write `max_non_adjacent_sum(values)` / `MaxNonAdjacentSum(values)`.

    **Takes:** the profit of each block, in order; all of them are 0 or more.\
    **Returns:** the largest possible total profit.\
    **Example:** for \[4, 10, 3, 1, 8\] it returns 18 (10 + 8).\
    **Hint:** on each block, either you set up a stand and add the best from two blocks back, or you don't and keep the best from the previous one. Two variables are enough, as in `fibonacci_two_values` / `FibonacciTwoValues`.

## 6.3 The four-step recipe: making change, again

1. **How many ways to pay?** A coffee machine takes several kinds of coins. Write `coin_ways(amount, coins)` / `CoinWays(amount, coins)`.

    **Takes:** the amount and the list of coins.\
    **Returns:** how many different combinations of coins pay exactly the amount, regardless of the order they go in.\
    **Example:** to pay 100 with coins of 10, 25, and 50 there are 6 combinations.\
    **Hint:** walk the coins in the outer loop and the amounts in the inner one; that way you don't count 25 + 50 and 50 + 25 as two combinations.

2. **The coins, not just how many.** Write `min_coins_list(amount, coins)` / `MinCoinsList(amount, coins)`.

    **Takes:** the amount and the list of coins.\
    **Returns:** a list with the coins of the best way to pay, or `None` / `null` if it can't be done.\
    **Example:** 6 with coins of 4, 3, and 1 gives \[3, 3\]; 7 with coins of 2 and 4, `None` / `null`.\
    **Hint:** keep in another table which coin you used last for each amount, and rebuild from the end.

## 6.4 Paths in a grid

1. **Closed streets.** The courier from chapter 3 has found some closed streets. Write `grid_paths_blocked(grid)` / `GridPathsBlocked(grid)`, which counts their routes moving only right or down.

    **Takes:** the grid, where 0 is an open corner and 1 one you can't go through.\
    **Returns:** how many routes go from the top-left corner to the bottom-right one.\
    **Example:** on a 3 × 3 grid with the center corner closed there are 2 routes.

2. **The cheapest toll.** Now every corner charges a toll. Write `min_path_sum(grid)` / `MinPathSum(grid)`.

    **Takes:** the grid with the toll of each corner.\
    **Returns:** the lowest total the courier can pay to cross it, counting the starting and ending corners.\
    **Example:** with the rows \[1, 3, 1\], \[1, 5, 1\], and \[4, 2, 1\] it returns 7.

## 6.5 The 0/1 knapsack, now with a table

1. **A single row.** Write `knapsack_one_row(weights, values, capacity)` / `KnapsackOneRow(weights, values, capacity)`, which computes the best value of the 0/1 knapsack while keeping only one row of the table.

    **Takes:** the list of weights (integers), the list of values, and the capacity.\
    **Returns:** the best possible value.\
    **Example:** with the tools in this section (weights 8, 15, and 25; values 56, 90, and 125) and capacity 40 it returns 215, just like `knapsack` / `Knapsack`.\
    **Hint:** walk the capacity from highest to lowest, so you don't use the same tool twice.

2. **Unlimited tools.** Write `unbounded_knapsack(weights, values, capacity)` / `UnboundedKnapsack(weights, values, capacity)`: the same knapsack, but each tool can be taken as many times as you like.

    **Takes and returns:** the same as the previous exercise.\
    **Example:** with the same tools and capacity 40 it returns 280: five drills.

## 6.6 The longest common subsequence

1. **Just the length, with two rows.** Write `lcs_length(a, b)` / `LcsLength(a, b)`, which computes the length of the longest common subsequence while keeping only two rows of the table.

    **Takes:** two strings.\
    **Returns:** the length of the longest common subsequence.\
    **Example:** for `GATTACA` and `TACCAGA` it returns 4.

2. **Consecutive letters.** Write `longest_common_substring(a, b)` / `LongestCommonSubstring(a, b)`: now the letters have to be **consecutive** in both strings.

    **Takes:** two strings.\
    **Returns:** the longest stretch that appears in both.\
    **Example:** for `PAINTER` and `SPRINTER` it returns `INTER`.\
    **Think about it:** what changes in the recurrence when the letters don't match?

## 6.7 The snake sequence

1. **The snake, top-down.** Write `longest_snake_length(grid)` / `LongestSnakeLength(grid)`, with a recursive function and memoization that computes the longest snake that **starts** at each square.

    **Takes:** the matrix of numbers.\
    **Returns:** the length of the longest snake, counting its squares.\
    **Example:** for the matrix in this section it returns 8, the same length the table version finds.

## 6.9 End-of-chapter challenges

1. **What did you mean to type?** A phone keyboard suggests the word that's the fewest corrections away from what you typed. Write `edit_distance(a, b)` / `EditDistance(a, b)`.

    **Takes:** two strings.\
    **Returns:** the fewest corrections to go from a to b, where each correction adds, removes, or changes one letter.\
    **Example:** from `form` to `from` it's 2; from `cast` to `coast`, 1.\
    **Hint:** if the last letters match, they cost nothing; if not, try the three corrections and keep the cheapest.

2. **The best streak with breaks.** A runner records her kilometers each day and wants to choose the largest number of days, in order and not necessarily consecutive, so that each chosen day beats the one before. Write `longest_increasing_subsequence(values)` / `LongestIncreasingSubsequence(values)`.

    **Takes:** the list of kilometers.\
    **Returns:** how many days the best selection has.\
    **Example:** for \[7, 2, 8, 4, 5, 1, 9, 6\] it returns 4 (2, 4, 5, 9).\
    **Hint:** for each day, compute the longest streak that **ends** on it.

3. **Canonical coins, for real.** Write `first_greedy_failure_dp(coins, limit)` / `FirstGreedyFailureDp(coins, limit)`: the dynamic programming version of the exercise from chapter 4.

    **Takes and returns:** the same as `first_greedy_failure` / `FirstGreedyFailure`.\
    **Example:** with \[1, 7, 10\] and limit 100 it returns 14.\
    **Expected answer:** whether Costa Rica's system of coins and bills is canonical up to ₡100,000.
