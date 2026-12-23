"""End-of-chapter challenges."""

from collections.abc import Callable
from dataclasses import dataclass

from ..singly_linked_list import Node, SinglyLinkedList


@dataclass(slots=True)
class Pet:
    id: int
    name: str
    species: str
    owner: str


def find_by_name(
    pets: SinglyLinkedList[Pet], name: str
) -> Pet | None:
    """Challenge 1: find a pet by name."""
    for pet in pets:
        if pet.name == name:
            return pet
    return None


def position_of_owner(
    pets: SinglyLinkedList[Pet], owner: str
) -> int:
    """Challenge 1: position of the first pet that belongs to
    owner, or -1.
    """
    for index, pet in enumerate(pets):
        if pet.owner == owner:
            return index
    return -1


def sorted_by_id(
    pets: SinglyLinkedList[Pet], descending: bool = False
) -> SinglyLinkedList[Pet]:
    """Challenge 1: new list sorted by id (insertion into a
    sorted list, O(n^2)).
    """
    result = SinglyLinkedList[Pet]()
    for pet in pets:
        index = 0
        for other in result:
            goes_before = (
                pet.id > other.id
                if descending
                else pet.id < other.id
            )
            if goes_before:
                break
            index += 1
        result.insert(index, pet)
    return result


def has_cycle[T](head: Node[T] | None) -> bool:
    """Floyd's tortoise and hare. O(n) time, O(1) memory."""
    slow = fast = head
    while fast is not None and fast.next is not None:
        assert slow is not None
        slow = slow.next  # one step
        fast = fast.next.next  # two steps
        if slow is fast:
            return True
    return False


def run_menu(
    read: Callable[[str], str] = input,
    write: Callable[[str], None] = print,
) -> None:
    """Challenge 3: console menu over a list. read/write can be
    replaced in tests.
    """
    items = SinglyLinkedList[str]()
    while True:
        write(
            "1) Add  2) Search  3) Remove  4) Count  5) Show  "
            "0) Exit"
        )
        option = read("Option: ").strip()
        if option == "1":
            items.add_last(read("Value: "))
        elif option == "2":
            write(
                f"Position: {items.index_of(read('Value: '))}"
            )
        elif option == "3":
            write(
                "Removed"
                if items.remove(read("Value: "))
                else "Not found"
            )
        elif option == "4":
            write(f"Count: {len(items)}")
        elif option == "5":
            write(repr(items))
        elif option == "0":
            write("Bye!")
            return
        else:
            write("Invalid option")


if __name__ == "__main__":
    run_menu()
