"""Section 3.4: multiple and indirect recursion."""


def binary_strings(length: int) -> list[str]:
    if length == 0:
        return [""]
    shorter = binary_strings(length - 1)
    return [s + "0" for s in shorter] + [
        s + "1" for s in shorter
    ]


def count_paths(rows: int, cols: int) -> int:
    """Paths from the top-left to the bottom-right corner moving
    only right or down.
    """
    if rows == 1 or cols == 1:
        return 1
    return count_paths(rows - 1, cols) + count_paths(
        rows, cols - 1
    )
