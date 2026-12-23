namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.3: stacks and recursion.</summary>
public static class Section3
{
    /// <summary>
    /// How many items in a row are equal, counting from the
    /// tops. Both stacks are restored.
    /// </summary>
    public static int MatchingFromTop<T>(
        LinkedStack<T> a,
        LinkedStack<T> b
    )
    {
        if (a.IsEmpty || b.IsEmpty)
            // one of them ran out: nothing left to compare
            return 0;
        T topA = a.Pop(),
            topB = b.Pop();
        int count = EqualityComparer<T>.Default.Equals(
            topA,
            topB
        )
            ? 1 + MatchingFromTop(a, b)
            : 0;
        // put everything back on the way out
        a.Push(topA);
        b.Push(topB);
        return count;
    }
    /// <summary>
    /// Reverse a stack in place using only recursion (no other
    /// stack or list).
    /// </summary>
    public static void ReverseStack<T>(LinkedStack<T> stack)
    {
        if (stack.IsEmpty)
            return;
        T top = stack.Pop();
        ReverseStack(stack);
        PushToBottom(stack, top);
    }

    private static void PushToBottom<T>(
        LinkedStack<T> stack,
        T item
    )
    {
        if (stack.IsEmpty)
        {
            stack.Push(item);
            return;
        }
        T top = stack.Pop();
        PushToBottom(stack, item);
        stack.Push(top);
    }
}
