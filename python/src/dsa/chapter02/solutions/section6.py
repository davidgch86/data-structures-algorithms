"""Section 2.6: the most common growth functions."""


def doubling_steps(target: int) -> int:
    steps = 0
    value = 1
    while value < target:
        value *= 2
        steps += 1
    return steps


def all_subsets[T](items: list[T]) -> list[list[T]]:
    subsets: list[list[T]] = [[]]
    for item in items:
        subsets += [subset + [item] for subset in subsets]
    return subsets
