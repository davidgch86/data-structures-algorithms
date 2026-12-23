"""Section 10.6: breadth-first search."""

from collections import deque


def shortest_route(maze: list[str]) -> list[tuple[int, int]]:
    """The cells of a shortest path from S to E (both included);
    [] if there is none.
    """
    rows, cols = len(maze), len(maze[0])
    start = next(
        (r, c)
        for r in range(rows)
        for c in range(cols)
        if maze[r][c] == "S"
    )
    came_from: dict[tuple[int, int], tuple[int, int] | None] = {
        start: None
    }
    pending = deque([start])
    while pending:
        cell = pending.popleft()
        r, c = cell
        if maze[r][c] == "E":
            path: list[tuple[int, int]] = []
            step: tuple[int, int] | None = cell
            # walk back to S
            while step is not None:
                path.append(step)
                step = came_from[step]
            return path[::-1]
        for nr, nc in (
            (r - 1, c),
            (r + 1, c),
            (r, c - 1),
            (r, c + 1),
        ):
            inside = 0 <= nr < rows and 0 <= nc < cols
            if (
                inside
                and maze[nr][nc] != "#"
                and (nr, nc) not in came_from
            ):
                came_from[(nr, nc)] = cell
                pending.append((nr, nc))
    return []
