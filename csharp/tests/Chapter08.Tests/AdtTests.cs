namespace Dsa.Chapter08.Tests;

public class AdtTests
{
    public static TheoryData<string> Kinds =>
        ["fixed", "dynamic"];

    private static IListAdt<int> Make(string kind) =>
        kind == "fixed"
            ? new FixedList<int>(10)
            : new DynamicArray<int>();

    [Theory]
    [MemberData(nameof(Kinds))]
    public void BothImplementationsKeepTheSamePromises(
        string kind
    )
    {
        var items = Make(kind);
        Assert.True(items.IsEmpty);
        foreach (int value in new[] { 10, 20, 30, 40 })
            items.Add(value);
        Assert.Equal(4, items.Size);
        Assert.Equal(30, items.Get(2));
        Assert.Equal(20, items.RemoveAt(1));
        Assert.Equal(
            [10, 30, 40],
            Enumerable.Range(0, items.Size).Select(items.Get)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            items.Get(3)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            items.RemoveAt(-1)
        );
    }

    [Fact]
    public void FixedListFillsUp()
    {
        var items = new FixedList<string>(2);
        items.Add("a");
        items.Add("b");
        Assert.True(items.IsFull);
        Assert.Throws<InvalidOperationException>(() =>
            items.Add("c")
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FixedList<int>(0)
        );
    }

    [Fact]
    public void DynamicArrayDoublesAndCopiesLessThan2N()
    {
        var items = new DynamicArray<int>();
        var capacities = new List<int>();
        for (int i = 0; i < 17; i++)
        {
            items.Add(i);
            capacities.Add(items.Capacity);
        }
        Assert.Equal([1, 2, 4, 4, 8], capacities.Take(5));
        Assert.Equal(32, items.Capacity);
        foreach (int n in new[] { 10, 100, 1000, 5000 })
        {
            var array = new DynamicArray<int>();
            for (int i = 0; i < n; i++)
                array.Add(i);
            Assert.True(array.Copies < 2 * n);
        }
    }

    [Fact]
    public void FractionInvariantAndOperations()
    {
        Assert.Equal("3/4", new Fraction(6, 8).ToString());
        Assert.Equal("1/2", new Fraction(-1, -2).ToString());
        Assert.Equal("0/1", new Fraction(0, 5).ToString());
        Assert.Equal(
            new Fraction(1),
            new Fraction(1, 2) + new Fraction(1, 2)
        );
        Assert.Equal(
            new Fraction(1, 2),
            new Fraction(2, 3) * new Fraction(3, 4)
        );
        Assert.Single(
            new HashSet<Fraction>
            {
                new(1, 2),
                new(2, 4),
                new(3, 6),
            }
        );
        Assert.Throws<DivideByZeroException>(() =>
            new Fraction(1, 0)
        );
    }
}
