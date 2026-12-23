"""Chapter 4 challenges."""


def solve_sudoku(grid: list[list[int]]) -> bool:
    """Fill a 9x9 grid in place (0 means empty). Return False if
    there is no solution.
    """
    # a given digit that breaks the rules: no solution
    for row in range(9):
        for col in range(9):
            digit, grid[row][col] = grid[row][col], 0
            ok = digit == 0 or _can_place(grid, row, col, digit)
            grid[row][col] = digit
            if not ok:
                return False
    return _fill(grid)


def _fill(grid: list[list[int]]) -> bool:
    for row in range(9):
        for col in range(9):
            if grid[row][col] == 0:
                for digit in range(1, 10):
                    if _can_place(grid, row, col, digit):
                        grid[row][col] = digit
                        if _fill(grid):
                            return True
                        grid[row][col] = 0
                return False
    return True


def _can_place(
    grid: list[list[int]], row: int, col: int, digit: int
) -> bool:
    if digit in grid[row] or any(
        grid[r][col] == digit for r in range(9)
    ):
        return False
    top, left = 3 * (row // 3), 3 * (col // 3)
    return all(
        grid[r][c] != digit
        for r in range(top, top + 3)
        for c in range(left, left + 3)
    )


def solve_maze(maze: list[str]) -> list[tuple[int, int]] | None:
    """Path from 'S' to 'E' moving up, down, left or right; '#'
    is a wall.
    """
    rows, cols = len(maze), len(maze[0])
    start = next(
        (r, c)
        for r in range(rows)
        for c in range(cols)
        if maze[r][c] == "S"
    )
    path: list[tuple[int, int]] = []
    visited: set[tuple[int, int]] = set()

    def walk(r: int, c: int) -> bool:
        if (
            not (0 <= r < rows and 0 <= c < cols)
            or maze[r][c] == "#"
            or (r, c) in visited
        ):
            return False
        visited.add((r, c))
        path.append((r, c))
        if maze[r][c] == "E":
            return True
        for dr, dc in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            if walk(r + dr, c + dc):
                return True
        path.pop()
        return False

    return list(path) if walk(*start) else None
