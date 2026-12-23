namespace Dsa.Chapter09.Tests;

public class NodeTests
{
    [Fact]
    // the "try it yourself" example in section 9.2
    public void NodesByHand()
    {
        var c = new Node<string>("fridge");
        var b = new Node<string>("sofa", c);
        var a = new Node<string>("door", b);
        Assert.Equal("fridge", a.Next!.Next!.Data);
    }
}

public class SinglyLinkedListTests
{
    [Fact]
    public void AddAndIterate()
    {
        var items = new SinglyLinkedList<int>();
        items.AddLast(2);
        items.AddFirst(1);
        items.AddLast(3);
        Assert.Equal([1, 2, 3], items);
        Assert.Equal(3, items.Count);
    }

    [Fact]
    // the example in section 9.3
    public void CollectionExpressionAndIndexer()
    {
        SinglyLinkedList<string> pets = ["pirate", "spotty"];
        Assert.Equal(2, pets.Count);
        Assert.True(pets.Contains("pirate"));
        Assert.Equal("spotty", pets[1]);
        Assert.Equal("[pirate -> spotty]", pets.ToString());
    }

    [Fact]
    public void InsertInTheMiddle()
    {
        SinglyLinkedList<int> items = [1, 3];
        items.Insert(1, 2);
        Assert.Equal([1, 2, 3], items);
    }

    [Fact]
    public void RemoveUpdatesTail()
    {
        SinglyLinkedList<int> items = [1, 2, 3];
        Assert.True(items.Remove(3));
        items.AddLast(4);
        Assert.Equal([1, 2, 4], items);
        Assert.False(items.Remove(99));
    }

    [Fact]
    public void RemoveLastUntilEmpty()
    {
        SinglyLinkedList<int> items = [1, 2];
        Assert.Equal(2, items.RemoveLast());
        Assert.Equal(1, items.RemoveLast());
        Assert.True(items.IsEmpty);
        Assert.Throws<InvalidOperationException>(() =>
            items.RemoveLast()
        );
    }

    [Fact]
    public void IndexOf()
    {
        SinglyLinkedList<string> pets = ["pirate", "spotty"];
        Assert.Equal(1, pets.IndexOf("spotty"));
        Assert.False(pets.Contains("rex"));
    }

    [Fact]
    public void IndexerOutOfRange()
    {
        SinglyLinkedList<int> items = [1];
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            items[5]
        );
    }
}

public class DoublyLinkedListTests
{
    [Fact]
    public void BothDirections()
    {
        DoublyLinkedList<int> items = [1, 2, 3];
        Assert.Equal([3, 2, 1], items.Backwards());
    }

    [Fact]
    public void RemoveEndsAndMiddle()
    {
        DoublyLinkedList<int> items = [1, 2, 3, 4];
        Assert.Equal(4, items.RemoveLast());
        Assert.Equal(1, items.RemoveFirst());
        Assert.True(items.Remove(2));
        Assert.Equal([3], items);
        Assert.Equal([3], items.Backwards());
    }
}

public class CircularLinkedListTests
{
    [Fact]
    public void OrderRotationAndRemoval()
    {
        var circle = new CircularLinkedList<int>([1, 2, 3]);
        circle.AddFirst(0);
        Assert.Equal([0, 1, 2, 3], circle);
        Assert.Equal(3, circle.RemoveAt(3));
        Assert.Equal([0, 1, 2], circle);
        circle.Rotate();
        Assert.Equal([1, 2, 0], circle);
    }
}

public class BuiltInCollectionsTests
{
    [Fact]
    public void LinkedListExampleFromSection96()
    {
        var line = new LinkedList<string>(["Ana", "Luis"]);
        line.AddFirst("Sofía");
        line.RemoveFirst();
        Assert.Equal(["Ana", "Luis"], line);
    }
}
