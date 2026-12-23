"""Section 6.4: paths in a grid."""


def grid_paths_blocked(grid: list[list[int]]) -> int:
    """Paths moving right or down; cells with 1 are blocked."""
    rows, cols = len(grid), len(grid[0])
    paths = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                continue
            if r == 0 and c == 0:
                paths[r][c] = 1
                continue
            above = paths[r - 1][c] if r > 0 else 0
            left = paths[r][c - 1] if c > 0 else 0
            paths[r][c] = above + left
    return paths[rows - 1][cols - 1]


def min_path_sum(grid: list[list[int]]) -> int:
    """Smallest sum of a path from the top-left to the bottom-
    right moving right or down.
    """
    rows, cols = len(grid), len(grid[0])
    best = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if r == 0 and c == 0:
                best[r][c] = grid[r][c]
            elif r == 0:
                best[r][c] = best[r][c - 1] + grid[r][c]
            elif c == 0:
                best[r][c] = best[r - 1][c] + grid[r][c]
            else:
                best[r][c] = (
                    min(best[r - 1][c], best[r][c - 1])
                    + grid[r][c]
                )
    return best[rows - 1][cols - 1]
