"""Section 12.2: merge sort."""

from dsa.chapter11.elementary import Comparable


def bottom_up_merge_sort[T: Comparable](items: list[T]) -> None:
    """Merge runs of width 1, then 2, 4, 8... without
    recursion."""
    n = len(items)
    width = 1
    while width < n:
        for low in range(0, n, 2 * width):
            mid, high = (
                min(low + width, n),
                min(low + 2 * width, n),
            )
            left, right = items[low:mid], items[mid:high]
            i = j = 0
            for k in range(low, high):
                if j >= len(right) or (
                    i < len(left) and not right[j] < left[i]
                ):
                    items[k] = left[i]
                    i += 1
                else:
                    items[k] = right[j]
                    j += 1
        width *= 2


def natural_runs[T: Comparable](
    items: list[T],
) -> list[list[T]]:
    """Split the list into its longest already sorted pieces
    (what Timsort looks for).
    """
    runs: list[list[T]] = []
    for value in items:
        if runs and not value < runs[-1][-1]:
            runs[-1].append(value)
        else:
            runs.append([value])
    return runs
