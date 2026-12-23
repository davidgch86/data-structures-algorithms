import pytest

from dsa.chapter14.binary_tree import (
    BinaryNode,
    height,
    inorder,
    preorder,
)
from dsa.chapter14.bst import BinarySearchTree
from dsa.chapter14.solutions.challenges import (
    balanced_from_sorted,
    lowest_common_ancestor,
    mirror,
)
from dsa.chapter14.solutions.section1 import (
    count_leaves,
    level_of,
)
from dsa.chapter14.solutions.section2 import (
    height_iterative,
    preorder_iterative,
)
from dsa.chapter14.solutions.section3 import (
    closest_value,
    parent_of,
)
from dsa.chapter14.solutions.section4 import floor, is_bst
from dsa.chapter14.solutions.section5 import (
    is_avl,
    min_avl_nodes,
)
from dsa.chapter14.trees import TreeNode


def build(values):
    tree = BinarySearchTree()
    for v in values:
        tree.insert(v)
    return tree.root


SEQUENCE = [60, 75, 66, 85, 42, 14, 73, 72, 2, 54]
EXTRA = [10, 20, 6, 4, 3, 15, 5, 18, 12]


def test_section1():
    family = TreeNode(
        "Rosa",
        [
            TreeNode(
                "Ana", [TreeNode("Luis"), TreeNode("Sofía")]
            ),
            TreeNode("Carlos"),
        ],
    )
    assert count_leaves(family) == 3 and count_leaves(None) == 0
    assert (
        level_of(family, "Rosa") == 1
        and level_of(family, "Sofía") == 3
    )
    assert level_of(family, "Pedro") == 0


def test_section2():
    root = build(EXTRA)
    assert (
        preorder_iterative(root)
        == preorder(root)
        == [10, 6, 4, 3, 5, 20, 15, 12, 18]
    )
    assert height_iterative(root) == height(root) == 4
    assert (
        height_iterative(None) == 0
        and preorder_iterative(None) == []
    )


def test_section3():
    root = build(SEQUENCE)
    assert closest_value(root, 70) == 72
    assert closest_value(root, 50) == 54
    assert closest_value(root, 66) == 66
    # 42 and 54 are equally close to 48
    assert closest_value(root, 48) == 42
    for target in range(-5, 95):
        assert closest_value(root, target) == min(
            SEQUENCE, key=lambda v: (abs(v - target), v)
        )
    with pytest.raises(ValueError):
        closest_value(None, 1)
    assert (
        parent_of(root, 72) == 73 and parent_of(root, 42) == 60
    )
    assert (
        parent_of(root, 60) is None
        and parent_of(root, 61) is None
    )


def test_section4():
    root = build(SEQUENCE)
    assert is_bst(root)
    assert not is_bst(
        BinaryNode(10, BinaryNode(5, None, BinaryNode(12)))
    )
    assert (
        floor(root, 70) == 66
        and floor(root, 60) == 60
        and floor(root, 1) is None
    )


def test_section5():
    assert is_avl(balanced_from_sorted(list(range(20))))
    assert not is_avl(build([1, 2, 3]))
    assert [min_avl_nodes(h) for h in range(7)] == [
        0,
        1,
        2,
        4,
        7,
        12,
        20,
    ]


def test_challenges():
    root = build(SEQUENCE)
    assert lowest_common_ancestor(root, 2, 54) == 42
    assert lowest_common_ancestor(root, 72, 85) == 75
    assert lowest_common_ancestor(root, 14, 85) == 60
    balanced = balanced_from_sorted(list(range(15)))
    assert (
        inorder(balanced) == list(range(15))
        and height(balanced) == 4
    )
    assert balanced_from_sorted([]) is None
    mirror(balanced)
    assert inorder(balanced) == list(range(14, -1, -1))
