"""Dynamic programming: solve each subproblem once and remember
the answer.
"""

from functools import cache

from dsa.chapter04.greedy import Item


def fibonacci_memo(
    n: int, memo: dict[int, int] | None = None
) -> int:
    if memo is None:
        memo = {}
    if n < 2:
        return n
    # first time: compute and remember
    if n not in memo:
        memo[n] = fibonacci_memo(n - 1, memo) + fibonacci_memo(
            n - 2, memo
        )
    # every other time: just look it up
    return memo[n]


@cache
def fibonacci_cached(n: int) -> int:
    if n < 2:
        return n
    return fibonacci_cached(n - 1) + fibonacci_cached(n - 2)


def fibonacci_table(n: int) -> int:
    if n < 0:
        raise ValueError("n cannot be negative")
    if n < 2:
        return n
    table = [0] * (n + 1)
    table[1] = 1
    # smallest subproblems first
    for i in range(2, n + 1):
        table[i] = table[i - 1] + table[i - 2]
    return table[n]


def fibonacci_two_values(n: int) -> int:
    previous, current = 0, 1
    for _ in range(n):
        previous, current = current, previous + current
    return previous


def min_coins(amount: int, coins: list[int]) -> int | None:
    """Fewest coins that add up to amount, or None if it cannot
    be paid.
    """
    # more coins than any real answer
    impossible = amount + 1
    # best[v]: fewest coins for value v
    best = [0] + [impossible] * amount
    for value in range(1, amount + 1):
        for coin in coins:
            if (
                coin <= value
                and best[value - coin] + 1 < best[value]
            ):
                best[value] = best[value - coin] + 1
    return best[amount] if best[amount] != impossible else None


def grid_paths(rows: int, cols: int) -> int:
    """Paths from the top-left to the bottom-right corner moving
    only right or down.
    """
    # first row and column: one path
    paths = [[1] * cols for _ in range(rows)]
    for r in range(1, rows):
        for c in range(1, cols):
            # from above + from the left
            paths[r][c] = paths[r - 1][c] + paths[r][c - 1]
    return paths[rows - 1][cols - 1]


def knapsack(
    items: list[Item], capacity: int
) -> tuple[float, list[Item]]:
    """0/1 knapsack for whole-number weights: best value and the
    items that give it.
    """
    if any(item.weight % 1 != 0 for item in items):
        raise ValueError("the weights must be whole numbers")
    n = len(items)
    # best[i][c]: first i items, room c
    best = [[0.0] * (capacity + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        item = items[i - 1]
        weight = int(item.weight)
        for c in range(capacity + 1):
            # option 1: leave it
            best[i][c] = best[i - 1][c]
            # option 2: take it
            if weight <= c:
                best[i][c] = max(
                    best[i][c],
                    best[i - 1][c - weight] + item.value,
                )
    chosen: list[Item] = []
    c = capacity
    # walk back through the table
    for i in range(n, 0, -1):
        # the value changed: item i was taken
        if best[i][c] != best[i - 1][c]:
            chosen.append(items[i - 1])
            c -= int(items[i - 1].weight)
    return best[n][capacity], chosen[::-1]


def lcs(a: str, b: str) -> str:
    """Longest common subsequence of two texts."""
    length = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    for i in range(1, len(a) + 1):
        for j in range(1, len(b) + 1):
            if a[i - 1] == b[j - 1]:
                # same letter: extend
                length[i][j] = length[i - 1][j - 1] + 1
            else:
                length[i][j] = max(
                    length[i - 1][j], length[i][j - 1]
                )
    letters: list[str] = []
    i, j = len(a), len(b)
    # walk back to rebuild the answer
    while i > 0 and j > 0:
        if a[i - 1] == b[j - 1]:
            letters.append(a[i - 1])
            i, j = i - 1, j - 1
        elif length[i - 1][j] >= length[i][j - 1]:
            i -= 1
        else:
            j -= 1
    return "".join(reversed(letters))


def longest_snake(grid: list[list[int]]) -> list[int]:
    """Longest snake: each step goes right or down to a value
    that differs by exactly 1.
    """
    rows, cols = len(grid), len(grid[0])
    # every cell is a snake of length 1
    length = [[1] * cols for _ in range(rows)]
    end = (0, 0)
    for r in range(rows):
        for c in range(cols):
            # it came from above or from the left
            for pr, pc in ((r - 1, c), (r, c - 1)):
                if (
                    pr >= 0
                    and pc >= 0
                    and abs(grid[r][c] - grid[pr][pc]) == 1
                ):
                    length[r][c] = max(
                        length[r][c], length[pr][pc] + 1
                    )
            if length[r][c] > length[end[0]][end[1]]:
                end = (r, c)
    snake = [grid[end[0]][end[1]]]
    r, c = end
    # walk back to the start
    while length[r][c] > 1:
        for pr, pc in ((r - 1, c), (r, c - 1)):
            if (
                pr >= 0
                and pc >= 0
                and abs(grid[r][c] - grid[pr][pc]) == 1
                and length[pr][pc] == length[r][c] - 1
            ):
                r, c = pr, pc
                break
        snake.append(grid[r][c])
    return snake[::-1]
