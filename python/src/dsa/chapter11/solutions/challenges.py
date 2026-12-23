"""Chapter 11 challenges."""

from dsa.chapter11.elementary import Comparable


def gnome_sort[T: Comparable](items: list[T]) -> None:
    """A garden gnome sorting pots: step forward if in order,
    else swap and step back.
    """
    i = 1
    while i < len(items):
        if i == 0 or not items[i] < items[i - 1]:
            i += 1
        else:
            items[i], items[i - 1] = items[i - 1], items[i]
            i -= 1


def odd_even_sort[T: Comparable](items: list[T]) -> None:
    """Compare pairs (1,2), (3,4)... then (0,1), (2,3)... until
    a round changes nothing.
    """
    changed = True
    while changed:
        changed = False
        for first in (1, 0):
            for i in range(first, len(items) - 1, 2):
                if items[i + 1] < items[i]:
                    items[i], items[i + 1] = (
                        items[i + 1],
                        items[i],
                    )
                    changed = True


def min_swaps_to_sort(items: list[int]) -> int:
    """Fewest swaps (of any two positions) that sort a list of
    distinct values.
    """
    if len(set(items)) != len(items):
        raise ValueError("the values must be distinct")
    target = {value: i for i, value in enumerate(sorted(items))}
    seen = [False] * len(items)
    swaps = 0
    for i in range(len(items)):
        length = 0
        j = i
        # walk one cycle of the permutation
        while not seen[j]:
            seen[j] = True
            j = target[items[j]]
            length += 1
        if length > 0:
            # a cycle of k values needs k - 1 swaps
            swaps += length - 1
    return swaps
