// Usage snippets that appear in chapter 14 of the book.
using Dsa.Chapter14;

var family = new TreeNode<string>(
    "Rosa",
    new TreeNode<string>(
        "Ana",
        new("Luis"),
        new("Sofía"),
        new("Marta")
    ),
    new TreeNode<string>("Carlos")
);
Console.WriteLine(
    $"{Trees.Height(family)} {Trees.Weight(family)} "
        + $"{Trees.Degree(family)}"
);
// 3 6 3

var root = new BinaryNode<string>(
    "A",
    new("B", new("D"), new("E")),
    new("C", null, new("F"))
);
Console.WriteLine(
    $"{string.Concat(BinaryTree.Preorder(root))} "
        + $"{string.Concat(BinaryTree.Inorder(root))}"
);
// ABDECF DBEACF
Console.WriteLine(
    $"{string.Concat(BinaryTree.Postorder(root))} "
        + $"{string.Concat(BinaryTree.LevelOrder(root))}"
);
// DEBFCA ABCDEF

var bst = new BinarySearchTree<int>();
int[] bstKeys = [60, 75, 66, 85, 42, 14, 73, 72, 2, 54];
foreach (int n in bstKeys)
    bst.Insert(n);
Console.WriteLine(string.Join(", ", bst.ToList()));
// 2, 14, 42, 54, 60, 66, 72, 73, 75, 85
Console.WriteLine(
    $"{bst.Contains(73)} {bst.Contains(70)} {bst.Minimum()} "
        + $"{bst.Maximum()}"
);
// True False 2 85
bst.Remove(60);
Console.WriteLine(
    $"{bst.Root?.Value} "
        + $"{string.Join(", ", BinaryTree.Preorder(bst.Root))}"
);
// 66 66, 42, 14, 2, 54, 75, 73, 72, 85

var avl = new AvlTree<int>();
int[] avlKeys = [4, 59, 54, 8, 9, 52, 48, 43, 22, 41, 40, 55];
foreach (int n in avlKeys)
    avl.Insert(n);
Console.WriteLine(string.Join(", ", avl.Rotations[..4]));
// double left at 4, left at 4, double right at 54, right at 52
Console.WriteLine(string.Join(", ", avl.Rotations[4..]));
// right at 54, double right at 43, double left at 9, left at 48
Console.WriteLine(
    $"{string.Join(", ", avl.Preorder())} {avl.Height}"
);
// 41, 9, 8, 4, 22, 40, 54, 48, 43, 52, 59, 55 4
