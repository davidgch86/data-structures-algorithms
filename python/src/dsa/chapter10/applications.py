"""Classic uses of stacks and queues."""

from collections import deque

from dsa.chapter10.stacks import LinkedStack

PAIRS = {")": "(", "]": "[", "}": "{"}


def is_balanced(text: str) -> bool:
    """True if every bracket is closed by the right one, in the
    right order.
    """
    open_brackets: LinkedStack[str] = LinkedStack()
    for ch in text:
        if ch in "([{":
            open_brackets.push(ch)
        elif ch in PAIRS:
            if (
                open_brackets.is_empty()
                or open_brackets.pop() != PAIRS[ch]
            ):
                # wrong closer, or nothing to close
                return False
    # nothing left open
    return open_brackets.is_empty()


def evaluate_postfix(expression: str) -> float:
    """Evaluate an expression like '3 4 + 2 *' (that is, (3 + 4)
    * 2).
    """
    operands: LinkedStack[float] = LinkedStack()
    for token in expression.split():
        if token in ("+", "-", "*", "/"):
            # the top is the RIGHT operand
            right, left = operands.pop(), operands.pop()
            if token == "+":
                operands.push(left + right)
            elif token == "-":
                operands.push(left - right)
            elif token == "*":
                operands.push(left * right)
            else:
                operands.push(left / right)
        else:
            operands.push(float(token))
    result = operands.pop()
    if not operands.is_empty():
        raise ValueError("too many operands")
    return result


def shortest_path(maze: list[str]) -> int:
    """Fewest steps from S to E moving up, down, left or right;
    -1 if E cannot be reached.
    """
    rows, cols = len(maze), len(maze[0])
    start = next(
        (r, c)
        for r in range(rows)
        for c in range(cols)
        if maze[r][c] == "S"
    )
    distance = {start: 0}
    # cells seen but not yet explored
    pending = deque([start])
    while pending:
        # the oldest one first
        r, c = pending.popleft()
        if maze[r][c] == "E":
            return distance[(r, c)]
        for nr, nc in (
            (r - 1, c),
            (r + 1, c),
            (r, c - 1),
            (r, c + 1),
        ):
            if (
                0 <= nr < rows
                and 0 <= nc < cols
                and maze[nr][nc] != "#"
            ):
                if (nr, nc) not in distance:
                    distance[(nr, nc)] = distance[(r, c)] + 1
                    pending.append((nr, nc))
    return -1
