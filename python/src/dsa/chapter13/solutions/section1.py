"""Section 13.1: sequential search."""


def find_all[T](items: list[T], target: T) -> list[int]:
    """Every index where target appears."""
    return [
        i for i, value in enumerate(items) if value == target
    ]


def sentinel_search[T](items: list[T], target: T) -> int:
    """Put target at the end as a sentinel, so the loop needs
    only one test per step.
    """
    items.append(target)
    i = 0
    # no 'i < n' check: the sentinel stops us
    while items[i] != target:
        i += 1
    items.pop()
    return i if i < len(items) else -1
