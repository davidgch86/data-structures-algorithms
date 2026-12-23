"""Section 6.7: the snake sequence."""


def longest_snake_length(grid: list[list[int]]) -> int:
    """Top-down version: the longest snake that STARTS at each
    cell, with memoization.
    """
    rows, cols = len(grid), len(grid[0])
    memo: dict[tuple[int, int], int] = {}

    def from_cell(r: int, c: int) -> int:
        if (r, c) not in memo:
            best = 1
            # it goes down or to the right
            for nr, nc in ((r + 1, c), (r, c + 1)):
                if (
                    nr < rows
                    and nc < cols
                    and abs(grid[r][c] - grid[nr][nc]) == 1
                ):
                    best = max(best, 1 + from_cell(nr, nc))
            memo[(r, c)] = best
        return memo[(r, c)]

    return max(
        from_cell(r, c)
        for r in range(rows)
        for c in range(cols)
    )
