"""Chapter 15 challenges."""

from collections import deque


def word_ladder(start: str, goal: str, words: list[str]) -> int:
    """Fewest one-letter changes from start to goal, every step
    a word in the list (BFS).
    """
    dictionary = set(words)
    # every letter in the list, so ñ and accents work too
    letters = sorted(set("".join(words)))
    steps = {start: 0}
    pending = deque([start])
    while pending:
        word = pending.popleft()
        if word == goal:
            return steps[word]
        for i in range(len(word)):
            for letter in letters:
                candidate = word[:i] + letter + word[i + 1 :]
                if (
                    candidate in dictionary
                    and candidate not in steps
                ):
                    steps[candidate] = steps[word] + 1
                    pending.append(candidate)
    return -1


def floyd_warshall(
    matrix: list[list[float]],
) -> list[list[float]]:
    """Shortest distance between every pair: allow each vertex k
    in turn as a stopover. O(V³).
    """
    n = len(matrix)
    # a copy, so the input stays as it was
    dist = [row[:] for row in matrix]
    for k in range(n):
        for i in range(n):
            for j in range(n):
                if dist[i][k] + dist[k][j] < dist[i][j]:
                    dist[i][j] = dist[i][k] + dist[k][j]
    return dist


def knight_moves(
    n: int, start: tuple[int, int], goal: tuple[int, int]
) -> int:
    """Fewest knight jumps between two squares of an n x n
    board.
    """
    jumps = [
        (1, 2),
        (2, 1),
        (2, -1),
        (1, -2),
        (-1, -2),
        (-2, -1),
        (-2, 1),
        (-1, 2),
    ]
    steps = {start: 0}
    pending = deque([start])
    while pending:
        r, c = square = pending.popleft()
        if square == goal:
            return steps[square]
        for dr, dc in jumps:
            nxt = (r + dr, c + dc)
            if (
                0 <= nxt[0] < n
                and 0 <= nxt[1] < n
                and nxt not in steps
            ):
                steps[nxt] = steps[square] + 1
                pending.append(nxt)
    return -1
