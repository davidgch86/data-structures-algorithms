"""Section 10.3: stacks and recursion."""

from dsa.chapter10.stacks import LinkedStack


def matching_from_top[T](
    a: LinkedStack[T], b: LinkedStack[T]
) -> int:
    """How many items in a row are equal, counting from the
    tops. Both stacks are restored.
    """
    if a.is_empty() or b.is_empty():
        # one of them ran out: nothing left to compare
        return 0
    top_a, top_b = a.pop(), b.pop()
    count = 1 + matching_from_top(a, b) if top_a == top_b else 0
    # put everything back on the way out
    a.push(top_a)
    b.push(top_b)
    return count


def reverse_stack[T](stack: LinkedStack[T]) -> None:
    """Reverse a stack in place using only recursion (no other
    stack or list).
    """
    if stack.is_empty():
        return
    top = stack.pop()
    reverse_stack(stack)
    _push_to_bottom(stack, top)


def _push_to_bottom[T](stack: LinkedStack[T], item: T) -> None:
    if stack.is_empty():
        stack.push(item)
        return
    top = stack.pop()
    _push_to_bottom(stack, item)
    stack.push(top)
