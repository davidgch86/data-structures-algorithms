# Chapter 9: Linked Lists — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter09/solutions/`](../../python/src/dsa/chapter09/solutions/)
- C#: [`csharp/src/Chapter09/Solutions/`](../../csharp/src/Chapter09/Solutions/)

## 9.2 The node: the card with the clue

1. **Build nodes by hand.** Write `build_chain(items)` / `BuildChain(items)`, without using any list class.

    **Takes:** a collection of values.\
    **Returns:** the first node of a series of linked nodes with those values, in the same order, or `None` / `null` if the collection is empty.\
    **Example:** with `a`, `b`, `c` it returns the node `a`, which points to `b`, which points to `c`.

2. **Count nodes.** Write `chain_length(head)` / `ChainLength(head)`.

    **Takes:** the first node, or `None` / `null`.\
    **Returns:** how many nodes there are following the links.\
    **Example:** with the nodes from the previous exercise it returns 3; with no nodes, 0.

3. **Show nodes.** Write `chain_to_string(head)` / `ChainToString(head)`.

    **Takes:** the first node, or `None` / `null`.\
    **Returns:** a string with the values separated by `" -> "`.\
    **Example:** `"a -> b -> c"`; with no nodes, `"(empty)"`.

## 9.3 The singly linked list, step by step

1. **The bus back.** A list holds the stops of an outbound bus. Write `reverse(items)` / `Reverse(items)`, which turns it into the return route.

    **Takes:** a `SinglyLinkedList`.\
    **Does:** reverses the list in place; it returns nothing.\
    **Rules:** O(n) and without creating new nodes. When it finishes, `head` / `Head` and `tail` / `Tail` must be right.\
    **Example:** 1, 2, 3, 4, 5 becomes 5, 4, 3, 2, 1.\
    **Hint:** walk the list with three references: the previous node, the current one, and the next one.

2. **A piece of the list.** Write `sublist(items, start, end)` / `Sublist(items, start, end)`.

    **Takes:** a list and two positions.\
    **Returns:** a new list with the elements from `start` (inclusive) to `end` (exclusive). The original doesn't change.\
    **Example:** in `a`, `b`, `c`, `d`, `e`, with 1 and 3 it returns `b`, `c`.

3. **Remove every copy.** Write `remove_all(items, item)` / `RemoveAll(items, item)`.

    **Takes:** a list and a value.\
    **Returns:** how many copies of the value it removed.\
    **Example:** in 1, 2, 1, 1, removing 1 returns 3 and leaves only 2.\
    **Watch out:** the copies can be at the start, next to each other, or at the end.

4. **The one in the middle.** Write `middle(items)` / `Middle(items)`.

    **Takes:** a list that isn't empty.\
    **Returns:** the middle element. If the length is even, the second of the two in the center.\
    **Rule:** a single pass, without asking for the length first.\
    **Example:** in 1, 2, 3, 4, 5 it returns 3; in 1, 2, 3, 4 it also returns 3.\
    **Hint:** use two references; when the one moving twice as fast reaches the end, where is the other one?

## 9.4 The doubly linked list: being able to look back

1. **Browser history.** Write the class `BrowserHistory`.

    **Created with:** the home page.\
    **It should have:** `visit(url)` / `Visit(url)`; `back()` / `Back()` and `forward()` / `Forward()`, which move one page and return the current page (if there's nowhere to go, they stay where they are); and `current` / `Current`.\
    **Rule:** visiting a new page erases the pages you could go forward to.\
    **Example:** from `home` you visit `a` and then `b`. Three calls to `back` return `a`, `home`, and `home`; `forward` returns `a`. If you now visit `c`, `forward` stays on `c`.\
    **Hint:** a doubly linked list fits well, because it moves both ways.

2. **The doubly linked list with a sentinel.** Write `SentinelDoublyLinkedList`: a doubly linked list that always has a sentinel node, with no data, which acts as both start and end.

    **It should have:** `add_first`, `add_last`, `remove_first`, and `remove_last` / `AddFirst`, `AddLast`, `RemoveFirst`, and `RemoveLast`, the length, and traversal.\
    **To compare:** count how many `if`s you need to unlink a node, compared with the doubly linked list in this section.

3. **Does it read the same backwards?** Write `is_palindrome(items)` / `IsPalindrome(items)`.

    **Takes:** a doubly linked list.\
    **Returns:** `True` / `true` if it reads the same in both directions.\
    **Rule:** move from both ends toward the center, without copying the list.\
    **Example:** with the letters of `racecar` it returns `True` / `true`; with `abc`, `False` / `false`.

## 9.5 The circular list: turns that never end

1. **Every exit in the Josephus problem.** Write `elimination_order(n, k)` / `EliminationOrder(n, k)`.

    **Takes:** how many people are in the circle (numbered from 1) and how often one leaves.\
    **Returns:** the full list of exits, in order, not just who's left.\
    **Example:** for n = 9 and k = 4 it returns `[4, 8, 3, 9, 6, 5, 7, 2, 1]`.

2. **Processor turns.** Write `round_robin(tasks, quantum)` / `RoundRobin(tasks, quantum)`, a turn-based scheduler.

    **Takes:** a dictionary with the name of each task and the time it needs (Python) / a collection of pairs with the name of each task and the time it needs (C#), and how much time each task gets per turn.\
    **Does:** serves the tasks in order; one that doesn't finish in its turn goes back to the end of the circle.\
    **Returns:** the names of the tasks in the order they finish.\
    **Example:** with A = 5, B = 2, C = 4 and turns of 2 it returns B, C, A.

3. **A two-way circle.** Write `CircularDoublyLinkedList`, a circular doubly linked list.

    **It should have:** `insert_first` / `InsertFirst`, `insert_last` / `InsertLast`, `remove_at(index)` / `RemoveAt(index)`, which returns the removed element, and traversal in both directions.\
    **Example:** with 1, 2, 3, inserting 0 at the start gives 0, 1, 2, 3; backwards, 3, 2, 1, 0. Removing position 1 returns 1.

## 9.6 What everything costs, and what to use at work

1. **Measure it yourself.** Write `measure_front_insertions(n)` / `MeasureFrontInsertions(n)`.

    **Takes:** how many elements to add.\
    **Returns:** two times in seconds: how long it took to add n elements **at the front** of a dynamic array (`list` / `List<T>`) and of a linked list (`deque` / `LinkedList<T>`).\
    **Try it with:** 1,000, 10,000, and 100,000.\
    **Expected answer:** the array gets much slower as n grows, because each insertion at the front shifts every element, O(n); in the linked list each insertion costs O(1). For reference, on a test computer with 100,000 elements the `list` took about 1.2 seconds and the `deque` less than 0.01.

## 9.8 End-of-chapter challenges

1. **Pets.** With a `Pet` record (id, name, species, and owner), load several pets into a `SinglyLinkedList` and write three functions:

    - `find_by_name(pets, name)` / `FindByName(pets, name)`: returns the pet with that name, or `None` / `null`.
    - `position_of_owner(pets, owner)` / `PositionOfOwner(pets, owner)`: returns the position of that person's first pet, or −1. For example, Leticia's pet.
    - `sorted_by_id(pets, descending)` / `SortedById(pets, descending)`: returns a new list sorted by id, ascending or descending.

2. **Detect a cycle.** A mistake while linking nodes left a series that might never end, because some node points back to an earlier one. Write `has_cycle(head)` / `HasCycle(head)`.

    **Takes:** the first node.\
    **Returns:** `True` / `true` if there's a cycle.\
    **Rules:** only two references and O(1) memory; no storing the nodes you've already seen.\
    **Hint:** look up the "tortoise and hare" algorithm. Donald Knuth attributed it to Robert W. Floyd, although its exact origin is unclear.

3. **Console menu.** Write `run_menu` / `RunMenu`, a program where the user chooses operations on a list (add, search, remove, count, and show) until they choose "exit."

    **Takes:** how to read and how to write, so that input and output can be replaced in the tests.\
    **To check:** test the menu without a keyboard, with a list of prepared answers.
