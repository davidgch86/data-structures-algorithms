using Dsa.Chapter08.Solutions;

namespace Dsa.Chapter08.Tests;

public class SolutionsTests
{
    [Fact]
    public void BoundedCounterWorks()
    {
        var counter = new BoundedCounter(2);
        Assert.True(counter.Increment());
        Assert.True(counter.Increment());
        Assert.False(counter.Increment());
        Assert.Equal(2, counter.Value);
        counter.Reset();
        Assert.Equal(0, counter.Value);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BoundedCounter(-1)
        );
    }

    [Fact]
    public void FunctionsThatOnlyUseTheAdt()
    {
        foreach (
            IListAdt<int> items in new IListAdt<int>[]
            {
                new FixedList<int>(10),
                new DynamicArray<int>(),
            }
        )
        {
            foreach (int value in new[] { 1, 2, 1, 3, 1 })
                items.Add(value);
            Assert.Equal(3, Section2.IndexOf(items, 3));
            Assert.Equal(-1, Section2.IndexOf(items, 9));
            Assert.Equal(3, Section2.RemoveAll(items, 1));
            Assert.Equal(
                [2, 3],
                Enumerable
                    .Range(0, items.Size)
                    .Select(items.Get)
            );
        }
    }

    [Fact]
    public void InsertableFixedListWorks()
    {
        var items = new InsertableFixedList<string>(4);
        items.Add("b");
        items.Insert(0, "a");
        items.Insert(2, "d");
        items.Insert(2, "c");
        Assert.Equal(
            ["a", "b", "c", "d"],
            Enumerable.Range(0, items.Size).Select(items.Get)
        );
        Assert.Throws<InvalidOperationException>(() =>
            items.Insert(0, "z")
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new InsertableFixedList<string>(3).Insert(1, "x")
        );
    }

    [Fact]
    public void GrowthCosts()
    {
        Assert.Equal(
            499_500,
            Section4.CopiesGrowingByOne(1000)
        );
        var items = new ShrinkingArray<int>();
        for (int i = 0; i < 64; i++)
            items.Add(i);
        Assert.Equal(64, items.Capacity);
        while (items.Size > 3)
            items.RemoveAt(0);
        Assert.True(items.Capacity <= 16);
        Assert.Equal(
            [61, 62, 63],
            Enumerable.Range(0, 3).Select(items.Get)
        );
    }

    [Fact]
    public void FractionHelpers()
    {
        Assert.Equal(
            new Fraction(1, 6),
            Section5.Subtract(new(1, 2), new(1, 3))
        );
        Assert.Equal(
            new Fraction(2, 3),
            Section5.Divide(new(1, 2), new(3, 4))
        );
        Assert.Throws<DivideByZeroException>(() =>
            Section5.Divide(new(1), new(0))
        );
        Assert.Equal(
            new Fraction(25, 12),
            Section5.Harmonic(4)
        );
    }

    [Fact]
    public void ReadOnlyListViewWorks()
    {
        var items = new DynamicArray<char>();
        foreach (char c in "abcab")
            items.Add(c);
        var view = new ReadOnlyListView<char>(items);
        Assert.Equal(5, view.Count);
        Assert.Equal('c', view[2]);
        Assert.Equal("abcab", new string([.. view]));
        Assert.Equal(2, view.Count(c => c == 'a'));
    }

    [Fact]
    public void PolynomialWorks()
    {
        var p = new Polynomial([1, 0, 3]);
        var q = new Polynomial([-1, 2]);
        Assert.Equal(2, p.Degree);
        Assert.Equal(-1, new Polynomial([0, 0]).Degree);
        Assert.Equal(13, p.Evaluate(2));
        Assert.Equal(new Polynomial([0, 2, 3]), p + q);
        Assert.Equal(new Polynomial([-1, 2, -3, 6]), p * q);
    }

    [Fact]
    public void ClockTimeWorks()
    {
        Assert.Equal(
            "00:15",
            new ClockTime(23, 45).AddMinutes(30).ToString()
        );
        Assert.Equal(
            "07:55",
            new ClockTime(8, 5).AddMinutes(-10).ToString()
        );
        Assert.Throws<ArgumentException>(() =>
            new ClockTime(24, 0)
        );
    }

    [Fact]
    public void HarmonicIsExactOrFails()
    {
        Assert.Equal(
            new Fraction(55835135, 15519504),
            Section5.Harmonic(20)
        );
        // never a wrong result: an error
        Assert.Throws<OverflowException>(() =>
            Section5.Harmonic(100)
        );
    }
}
