namespace Dsa.Chapter14.Tests;

public class TreeTests
{
    [Fact]
    public void GeneralTreeMeasures()
    {
        Assert.Equal(0, Trees.Height<int>(null));
        var leaf = new TreeNode<int>(1);
        Assert.Equal(
            (1, 1, 0),
            (
                Trees.Height(leaf),
                Trees.Weight(leaf),
                Trees.Degree(leaf)
            )
        );
    }

    [Fact]
    public void BstAgreesWithASortedSet()
    {
        var rng = new Random(14);
        var tree = new BinarySearchTree<int>();
        var model = new SortedSet<int>();
        for (int step = 0; step < 2000; step++)
        {
            int v = rng.Next(201);
            if (model.Contains(v) && rng.NextDouble() < 0.5)
            {
                tree.Remove(v);
                model.Remove(v);
            }
            else
            {
                tree.Insert(v);
                model.Add(v);
            }
            Assert.Equal(model.Count, tree.Size);
        }
        Assert.Equal(model, tree.ToList());
        for (int v = -1; v < 202; v++)
            Assert.Equal(model.Contains(v), tree.Contains(v));
        Assert.Throws<KeyNotFoundException>(() =>
            tree.Remove(-1)
        );
        Assert.Throws<InvalidOperationException>(() =>
            new BinarySearchTree<int>().Minimum()
        );
    }

    private static int CheckAvl(AvlNode<int>? node)
    {
        if (node is null)
            return 0;
        int lh = CheckAvl(node.Left),
            rh = CheckAvl(node.Right);
        Assert.Equal(1 + Math.Max(lh, rh), node.Height);
        Assert.InRange(lh - rh, -1, 1);
        if (node.Left is not null)
            Assert.True(node.Left.Value < node.Value);
        if (node.Right is not null)
            Assert.True(node.Value < node.Right.Value);
        return node.Height;
    }

    [Fact]
    public void AvlStaysBalanced()
    {
        var tree = new AvlTree<int>();
        for (int v = 1; v <= 1024; v++)
            tree.Insert(v);
        Assert.Equal(tree.Height, CheckAvl(tree.Root));
        Assert.True(tree.Height <= 1.45 * Math.Log2(1026));
        tree.Insert(5);
        Assert.Equal(1024, tree.Preorder().Count);
        var rng = new Random(2);
        var other = new AvlTree<int>();
        for (int i = 0; i < 500; i++)
            other.Insert(rng.Next(10_001));
        CheckAvl(other.Root);
        Assert.Empty(new AvlTree<int>().Preorder());
    }

    [Fact]
    public void TraversalsBuildASingleList()
    {
        // each node adds its value once, so a chain keeps all
        BinaryNode<int>? chain = null;
        for (int value = 0; value < 500; value++)
            chain = new BinaryNode<int>(value, chain);
        var expected = Enumerable.Range(0, 500);
        Assert.Equal(expected, BinaryTree.Inorder(chain));
        Assert.Equal(expected, BinaryTree.Postorder(chain));
        Assert.Equal(
            expected.Reverse(),
            BinaryTree.Preorder(chain)
        );
        Assert.Empty(BinaryTree.Inorder<int>(null));
    }
}
