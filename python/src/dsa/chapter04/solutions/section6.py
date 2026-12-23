"""Section 4.6: the n queens."""


def count_n_queens(n: int) -> int:
    columns: set[int] = set()
    # row - col is the same along a diagonal
    diagonals: set[int] = set()
    # row + col is the same along an anti-diagonal
    anti_diagonals: set[int] = set()

    def place(row: int) -> int:
        if row == n:
            return 1
        count = 0
        for col in range(n):
            if (
                col in columns
                or row - col in diagonals
                or row + col in anti_diagonals
            ):
                continue
            columns.add(col)
            diagonals.add(row - col)
            anti_diagonals.add(row + col)
            count += place(row + 1)
            columns.remove(col)
            diagonals.remove(row - col)
            anti_diagonals.remove(row + col)
        return count

    return place(0)


def board_to_text(columns: list[int]) -> str:
    n = len(columns)
    return "\n".join(
        " ".join("Q" if c == col else "." for c in range(n))
        for col in columns
    )
