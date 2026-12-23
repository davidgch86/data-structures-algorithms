# Chapter 10: Stacks and Queues — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter10/solutions/`](../../python/src/dsa/chapter10/solutions/)
- C#: [`csharp/src/Chapter10/Solutions/`](../../csharp/src/Chapter10/Solutions/)

## 10.1 The stack: last in, first out

1. **Text backwards.** Write `reverse_text(text)` / `ReverseText(text)` using a stack.

    **Takes:** a string.\
    **Returns:** the string backwards.\
    **Rule:** push each letter onto the stack and then pop them all.\
    **Example:** `"stack"` returns `"kcats"`.

2. **To binary with a stack.** Write `to_binary(n)` / `ToBinary(n)`.

    **Takes:** an integer n ≥ 0.\
    **Returns:** the string with its binary digits.\
    **Rule:** keep on a stack the remainders of dividing by 2 until the number reaches 0.\
    **Example:** 13 returns `"1101"`; 0 returns `"0"`.\
    **Think about it:** why does the stack give the digits in the right order?

## 10.2 What a stack is good for

1. **From infix to postfix.** Write `infix_to_postfix(expression)` / `InfixToPostfix(expression)` with Edsger Dijkstra's **shunting-yard** algorithm.

    **Takes:** an expression with numbers, `+ - * /`, and parentheses, with the pieces separated by spaces.\
    **Returns:** the same expression in postfix notation, also separated by spaces.\
    **Example:** `( 3 + 4 ) * 2` returns `3 4 + 2 *`; `3 + 4 * 2` returns `3 4 2 * +`.\
    **Hint:** numbers go straight to the output. Operators wait on a stack; when a new one arrives, the ones with higher or equal precedence leave first. A closing parenthesis pops everything up to the opening one.

2. **Undo and redo.** Write the class `TextEditor`, using two stacks: one of things to undo and another of things to redo.

    **It should have:** `text` / `Text`, with the current text; `type(words)` / `Type(words)`, which adds text at the end; `undo()` / `Undo()` and `redo()` / `Redo()`. If there's nothing to undo or redo, they do nothing.\
    **Rule:** typing something new erases what could be redone.\
    **Example:** you type `"hello"` and then `" world"`; `undo` leaves `"hello"`, and `redo` goes back to `"hello world"`.

## 10.3 Stacks and recursion

1. **Two stacks of plates.** In a restaurant kitchen there are two stacks of colored plates. How many plates, counting from the top, are the same in both before the first difference? Write `matching_from_top(a, b)` / `MatchingFromTop(a, b)`.

    **Takes:** two stacks.\
    **Returns:** how many elements in a row match from the top.\
    **Rules:** **recursively**, and when it finishes both stacks must be as they were.\
    **Example:** with the tops on the left, \[green, blue, red, white\] and \[green, blue, white\] returns 2.\
    **Think about it:** what does it answer if one of the stacks is empty?

2. **Flip the stack.** The plates ended up with the oldest on top and you want to flip them without using another table. Write `reverse_stack(stack)` / `ReverseStack(stack)`.

    **Takes:** a stack.\
    **Does:** reverses it in place; it returns nothing.\
    **Rule:** only recursion, with no other stack or list.\
    **Hint:** first write a helper function that puts an element at the **bottom** of the stack.

## 10.4 The queue: first in, first out

1. **Who washes the dishes?** Some friends sit in a circle and pass a sponge around. After a certain number of passes, whoever holds it is off the hook and leaves the circle; this repeats until only one person is left, who washes the dishes. (It's a variant of the game hot potato.) Write `hot_potato(names, passes)` / `HotPotato(names, passes)`.

    **Takes:** the names in circle order and how many passes are made in each round.\
    **Returns:** the name of whoever is left at the end.\
    **Example:** with Ana, Beto, Caro, Dani, and Eli, and 3 passes per round, Ana washes.\
    **Hint:** use a queue as the circle, where passing the sponge is taking from the front and putting at the back.

2. **Only the latest messages.** Write the class `RecentMessages`, which keeps only the latest messages in a circular queue.

    **Created with:** how many messages fit.\
    **It should have:** `add(message)` / `Add(message)`, which drops the oldest when there's no room left, and `all()` / `All()`, which returns the messages from oldest to newest.\
    **Example:** with room for 3, after adding `a`, `b`, `c`, `d`, and `e`, `all` returns `c`, `d`, `e`.

## 10.5 A simple priority queue

1. **In what order are they served?** Write `process_in_order(jobs)` / `ProcessInOrder(jobs)` using this section's `JobQueue`.

    **Takes:** a list of jobs, each with a name and a priority.\
    **Returns:** the names in the order the queue serves them.\
    **Example:** with report (2), email (5), coffee (1), and alert (5) it returns email, alert, report, coffee. Email and alert tie, and the one that arrived first wins.

2. **Lowest number first.** Write `LowestFirstQueue`: the same idea, but a **smaller** number means more urgent, like a ticket number in a line.

    **It should have:** `enqueue(job)` / `Enqueue(job)` and `dequeue()` / `Dequeue()`.\
    **Example:** if A (3), B (1), and C (2) come in, the first to leave is B.

## 10.6 Application: the shortest path through a maze

1. **The path, not just its length.** Write `shortest_route(maze)` / `ShortestRoute(maze)`.

    **Takes:** a maze like the one in this section, with S, E, walls `#`, and corridors `.`.\
    **Returns:** the squares (row, column) of a shortest path from S to E, both included, or an empty list if there's no path.\
    **Example:** with the rows `S.#`, `..#`, and `#.E` it returns (0, 0), (1, 0), (1, 1), (2, 1), (2, 2).\
    **Hint:** keep track of which square you came from to reach each one and, when you reach E, walk back to S.

## 10.8 End-of-chapter challenges

1. **A line with two trays.** You only have two stacks and you need to serve in order of arrival. Write `QueueWithTwoStacks`.

    **It should have:** `enqueue` / `Enqueue`, `dequeue` / `Dequeue`, and the size.\
    **Rule:** whatever arrives is stacked on one tray. When it's time to serve and the other tray is empty, all the elements are moved to it, and that leaves them in the right order.\
    **Think about it:** why does each operation cost O(1) amortized, if sometimes everything is moved?

2. **The lowest price, always at hand.** You stack price quotes and sometimes remove the last one. Write `MinStack`, a stack of numbers.

    **It should have:** `push` / `Push`, `pop` / `Pop`, and `min()` / `Min()`, which returns the smallest of the remaining ones in O(1).\
    **Example:** after pushing 5, 3, and 7, the minimum is 3; if two are popped, the minimum is 5 again.\
    **Hint:** keep on another stack what the minimum was at each height.

3. **Mirror stack.** Write `mirror_stack(stack)` / `MirrorStack(stack)`.

    **Takes:** a stack.\
    **Returns:** a new stack with the elements upside down.\
    **Rule:** the original must stay as it was.
