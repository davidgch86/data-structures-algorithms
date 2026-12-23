"""Section 8.2: programming against the specification."""

from dsa.chapter08.list_adt import ListADT


def index_of[T](items: ListADT[T], target: T) -> int:
    """Position of target, or -1. Uses only the operations of
    the ADT.
    """
    for i in range(items.size()):
        if items.get(i) == target:
            return i
    return -1


def remove_all[T](items: ListADT[T], target: T) -> int:
    """Remove every copy of target; return how many were
    removed.
    """
    removed = 0
    i = 0
    while i < items.size():
        if items.get(i) == target:
            items.remove_at(i)
            removed += 1
        else:
            i += 1
    return removed
