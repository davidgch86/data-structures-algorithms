# Chapter 14: Binary Trees, Search Trees, and AVL Trees — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter14/solutions/`](../../python/src/dsa/chapter14/solutions/)
- C#: [`csharp/src/Chapter14/Solutions/`](../../csharp/src/Chapter14/Solutions/)

## 14.1 The vocabulary of trees

1. **Count leaves.** Write `count_leaves(node)` / `CountLeaves(node)`.

    **Takes:** the root of a general tree, or `None` / `null`.\
    **Returns:** how many nodes have no children.\
    **Example:** in Rosa's family tree it returns 4: Luis, Sofía, Marta, and Carlos.

2. **What floor is it on?** Write `level_of(node, value)` / `LevelOf(node, value)`.

    **Takes:** the root of a general tree and a value.\
    **Returns:** the level of the first node with that value, counting the root as level 1, or 0 if it isn't there.\
    **Example:** in Rosa's family, Rosa is on level 1 and Sofía on level 3; Pedro gives 0.

## 14.2 Binary trees and their traversals

1. **Preorder without recursion.** Write `preorder_iterative(root)` / `PreorderIterative(root)`.

    **Takes:** the root of a binary tree.\
    **Returns:** the list of values in preorder, just like the recursive version.\
    **Rule:** no recursion, using a stack (chapter 10).\
    **Example:** with the search tree in figure 14.2 it returns \[60, 42, 14, 2, 54, 75, 66, 73, 72, 85\].\
    **Think about it:** in what order do you have to push the children onto the stack?

2. **Height without recursion.** Write `height_iterative(root)` / `HeightIterative(root)`.

    **Takes:** the root of a binary tree.\
    **Returns:** its height, just like the recursive version.\
    **Rule:** no recursion; walk the tree level by level and count the levels.\
    **Example:** the tree in figure 14.2 has height 5.

## 14.3 Binary search trees

1. **The closest value.** Write `closest_value(root, target)` / `ClosestValue(root, target)`.

    **Takes:** the root of a search tree of integers and a number.\
    **Returns:** the value in the tree closest to the number; in a tie, the smaller one. If the tree is empty, it raises an exception.\
    **Rule:** go down a single branch, without walking the whole tree.\
    **Example:** with the tree in figure 14.2, for 70 it returns 72 and for 48 it returns 42.

2. **Who's the parent?** Write `parent_of(root, value)` / `ParentOf(root, value)` **recursively**.

    **Takes:** the root of a search tree and a value.\
    **Returns:** the parent's value, or `None` / `null` if the value is the root or isn't there.\
    **Example:** in figure 14.2, the parent of 72 is 73; that of 60, the root, is `None` / `null`.

## 14.4 Deleting from a search tree

1. **Does it follow the rule?** Write `is_bst(root)` / `IsBst(root)`.

    **Takes:** the root of any binary tree.\
    **Returns:** `True` / `true` if it follows the search tree rule.\
    **Example:** the tree in figure 14.2 follows it. A tree with root 10, left child 5 and, to the right of that 5, a 12 doesn't: each node is fine with its children, but the 12 is to the left of the 10.\
    **Hint:** each node must be within the bounds that **all** its ancestors impose. Pass them as parameters.

2. **The floor of a value.** Write `floor(root, value)` / `Floor(root, value)`.

    **Takes:** the root of a search tree and a value.\
    **Returns:** the largest value in the tree that doesn't exceed the given value, or `None` / `null` if there's none.\
    **Example:** in figure 14.2, for 70 it returns 66; for 60, 60 itself; for 1, `None` / `null`.

## 14.5 AVL trees: automatic balance

1. **Is it an AVL tree?** Write `is_avl(root)` / `IsAvl(root)`.

    **Takes:** the root of a binary tree.\
    **Returns:** `True` / `true` if it's a search tree and, at every node, the heights of the two sides differ by at most one.\
    **Example:** the tree in figure 14.2 is a search tree, but it isn't AVL.

2. **The skinniest AVL tree.** How many nodes does an AVL tree of height h have, at the least? Write `min_avl_nodes(h)` / `MinAvlNodes(h)` with the recurrence N(h) = 1 + N(h − 1) + N(h − 2).

    **Takes:** a height h ≥ 0.\
    **Returns:** the minimum number of nodes.\
    **Example:** for heights 1 to 7 it gives 1, 2, 4, 7, 12, 20, and 33.\
    **Think about it:** which sequence from chapter 3 does it resemble? What does that say about the height of an AVL tree with n nodes?

## 14.7 End-of-chapter challenges

1. **The boss in common.** If the tree were an organization chart, who would be the closest boss that two people share? Write `lowest_common_ancestor(root, a, b)` / `LowestCommonAncestor(root, a, b)`.

    **Takes:** the root of a search tree and two values that are in it.\
    **Returns:** the value of the lowest common ancestor. A node can be its own ancestor.\
    **Rule:** take advantage of the tree's order; there's no need to search for both paths.\
    **Example:** in figure 14.2, for 2 and 54 it returns 42; for 66 and 73, 66 itself.

2. **A balanced tree from a list.** Write `balanced_from_sorted(values)` / `BalancedFromSorted(values)`.

    **Takes:** a sorted list.\
    **Returns:** the root of a search tree with those values and the smallest possible height.\
    **Example:** with 1 to 7 you get a tree of height 3 whose preorder is \[4, 2, 1, 3, 6, 5, 7\].

3. **Mirror.** Write `mirror(root)` / `Mirror(root)`.

    **Takes:** the root of a binary tree.\
    **Does:** swaps the left and right children of every node; it returns nothing.\
    **Think about it:** what happens to the inorder of a search tree after mirroring it?
