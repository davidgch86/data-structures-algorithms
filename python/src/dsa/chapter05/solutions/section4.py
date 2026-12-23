"""Section 5.4: the towers of Hanoi."""


def hanoi_count(n: int) -> int:
    """Number of moves for n disks, from the recurrence M(n) = 2
    M(n - 1) + 1.
    """
    if n == 0:
        return 0
    return 2 * hanoi_count(n - 1) + 1


def is_valid_solution(
    n: int, moves: list[tuple[str, str]]
) -> bool:
    """Play the moves and check that no disk ever lands on a
    smaller one.
    """
    pegs: dict[str, list[int]] = {
        "A": list(range(n, 0, -1)),
        "B": [],
        "C": [],
    }
    for source, target in moves:
        if not pegs[source]:
            return False
        disk = pegs[source][-1]
        if pegs[target] and pegs[target][-1] < disk:
            return False
        pegs[target].append(pegs[source].pop())
    return pegs["C"] == list(range(n, 0, -1))
