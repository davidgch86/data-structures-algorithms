using Dsa.Chapter09.Solutions;

namespace Dsa.Chapter09.Tests;

public class Section2Tests
{
    [Fact]
    public void BuildAndMeasureChain()
    {
        var head = Section2.BuildChain(["a", "b", "c"]);
        Assert.Equal(3, Section2.ChainLength(head));
        Assert.Equal(
            "a -> b -> c",
            Section2.ChainToString(head)
        );
    }

    [Fact]
    public void EmptyChain()
    {
        Assert.Null(Section2.BuildChain(Array.Empty<int>()));
        Assert.Equal(0, Section2.ChainLength<int>(null));
        Assert.Equal(
            "(empty)",
            Section2.ChainToString<int>(null)
        );
    }
}

public class Section3Tests
{
    [Fact]
    public void Reverse()
    {
        SinglyLinkedList<int> items = [1, 2, 3];
        Section3.Reverse(items);
        Assert.Equal([3, 2, 1], items);
        // the tail must be updated too
        items.AddLast(0);
        Assert.Equal([3, 2, 1, 0], items);
    }

    [Fact]
    public void ReverseEmpty()
    {
        var items = new SinglyLinkedList<int>();
        Section3.Reverse(items);
        Assert.Empty(items);
    }

    [Fact]
    public void Sublist()
    {
        SinglyLinkedList<char> letters =
        [
            'a',
            'b',
            'c',
            'd',
            'e',
        ];
        Assert.Equal(
            ['b', 'c', 'd'],
            Section3.Sublist(letters, 1, 4)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section3.Sublist<int>([1], 0, 5)
        );
    }

    [Fact]
    public void RemoveAll()
    {
        SinglyLinkedList<int> items = [1, 2, 1, 3, 1];
        Assert.Equal(3, Section3.RemoveAll(items, 1));
        Assert.Equal([2, 3], items);
    }

    [Theory]
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { 1, 2, 3 }, 2)]
    [InlineData(new[] { 1, 2, 3, 4 }, 3)]
    public void Middle(int[] values, int expected) =>
        Assert.Equal(
            expected,
            Section3.Middle(new SinglyLinkedList<int>(values))
        );
}

public class Section4Tests
{
    [Fact]
    public void BrowserHistoryBackAndForward()
    {
        var history = new BrowserHistory("home");
        history.Visit("news");
        history.Visit("sports");
        Assert.Equal("news", history.Back());
        Assert.Equal("home", history.Back());
        // nothing further back
        Assert.Equal("home", history.Back());
        Assert.Equal("news", history.Forward());
        // drops "sports"
        history.Visit("weather");
        Assert.Equal("weather", history.Forward());
        Assert.Equal("weather", history.Current);
    }

    [Fact]
    public void SentinelList()
    {
        var items = new SentinelDoublyLinkedList<int>([2, 3]);
        items.AddFirst(1);
        Assert.Equal([1, 2, 3], items);
        Assert.Equal(3, items.RemoveLast());
        Assert.Equal(1, items.RemoveFirst());
        Assert.Equal([2], items);
        items.RemoveFirst();
        Assert.Throws<InvalidOperationException>(() =>
            items.RemoveFirst()
        );
    }

    [Theory]
    [InlineData("oso", true)]
    [InlineData("anna", true)]
    [InlineData("sol", false)]
    [InlineData("", true)]
    public void IsPalindrome(string word, bool expected) =>
        Assert.Equal(
            expected,
            Section4.IsPalindrome(
                new DoublyLinkedList<char>(word)
            )
        );
}

public class Section5Tests
{
    [Fact]
    public void EliminationOrder() =>
        Assert.Equal(
            [4, 8, 3, 9, 6, 5, 7, 2, 1],
            Section5.EliminationOrder(9, 4)
        );

    [Fact]
    public void RoundRobin() =>
        Assert.Equal(
            ["B", "C", "A"],
            Section5.RoundRobin(
                [("A", 5), ("B", 2), ("C", 4)],
                2
            )
        );

    [Fact]
    public void CircularDoubly()
    {
        var items = new CircularDoublyLinkedList<int>([2, 3]);
        items.InsertFirst(1);
        items.InsertLast(4);
        Assert.Equal([1, 2, 3, 4], items);
        Assert.Equal([4, 3, 2, 1], items.Backwards());
        Assert.Equal(1, items.RemoveAt(0));
        Assert.Equal(4, items.RemoveAt(2));
        Assert.Equal([2, 3], items);
        Assert.Equal(
            "2 <-> 3 <-> (back to start)",
            items.ToString()
        );
    }
}

public class Section6Tests
{
    [Fact]
    public void MeasureReturnsTimes()
    {
        var (listTime, linkedListTime) =
            Section6.MeasureFrontInsertions(1_000);
        Assert.True(
            listTime >= TimeSpan.Zero
                && linkedListTime >= TimeSpan.Zero
        );
    }
}

public class ChallengesTests
{
    private static SinglyLinkedList<Pet> Pets() =>
        [
            new Pet(3, "Pirate", "dog", "Carlos"),
            new Pet(1, "Spotty", "cat", "Leticia"),
            new Pet(2, "Rex", "dog", "Ana"),
        ];

    [Fact]
    public void PetQueries()
    {
        var pets = Pets();
        Assert.NotNull(Challenges.FindByName(pets, "Pirate"));
        Assert.Null(Challenges.FindByName(pets, "Bobby"));
        Assert.Equal(
            1,
            Challenges.PositionOfOwner(pets, "Leticia")
        );
    }

    [Fact]
    public void PetsSorted()
    {
        Assert.Equal(
            [1, 2, 3],
            Challenges.SortedById(Pets()).Select(p => p.Id)
        );
        Assert.Equal(
            [3, 2, 1],
            Challenges
                .SortedById(Pets(), descending: true)
                .Select(p => p.Id)
        );
    }

    [Fact]
    public void HasCycle()
    {
        var c = new Node<int>(3);
        var b = new Node<int>(2, c);
        var a = new Node<int>(1, b);
        Assert.False(Challenges.HasCycle(a));
        c.Next = a;
        Assert.True(Challenges.HasCycle(a));
        Assert.False(Challenges.HasCycle<int>(null));
    }

    [Fact]
    public void Menu()
    {
        var input = new StringReader(
            string.Join(
                '\n',
                "1",
                "apple",
                "1",
                "pear",
                "4",
                "2",
                "pear",
                "3",
                "apple",
                "5",
                "9",
                "0"
            )
        );
        var output = new StringWriter();
        Challenges.RunMenu(input, output);
        var text = output.ToString();
        Assert.Contains("Count: 2", text);
        Assert.Contains("Position: 1", text);
        Assert.Contains("Removed", text);
        Assert.Contains("[pear]", text);
        Assert.Contains("Invalid option", text);
        Assert.EndsWith("Bye!" + Environment.NewLine, text);
    }

    [Fact]
    public void RoundRobinRejectsZeroQuantum() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Section5.RoundRobin([("a", 3)], 0)
        );
}
