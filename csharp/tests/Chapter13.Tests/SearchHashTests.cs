namespace Dsa.Chapter13.Tests;

public class SearchHashTests
{
    [Fact]
    public void SearchesAgreeWithTheLibrary()
    {
        var rng = new Random(13);
        foreach (int n in new[] { 0, 1, 2, 9, 100 })
        {
            int[] items =
            [
                .. Enumerable
                    .Range(0, n)
                    .Select(_ => rng.Next(51))
                    .Order(),
            ];
            for (int target = -1; target < 52; target++)
            {
                int i = Searching.BinarySearch(items, target);
                Assert.True(
                    i == -1
                        ? !items.Contains(target)
                        : items[i] == target
                );
                Assert.Equal(
                    Array.IndexOf(items, target),
                    Searching.LinearSearch(items, target)
                );
                int lb = Searching.LowerBound(items, target);
                Assert.True(
                    lb == items.Length || items[lb] >= target
                );
                Assert.True(lb == 0 || items[lb - 1] < target);
            }
        }
    }

    [Fact]
    public void PolynomialHashMatchesFormula()
    {
        Assert.Equal(
            97 * 31 + 98,
            Hashing.PolynomialHash("ab", 1_000_000_000)
        );
        Assert.InRange(
            Hashing.PolynomialHash("anything", 7),
            0,
            6
        );
    }

    [Fact]
    public void TablesAgreeWithDictionary()
    {
        var rng = new Random(1);
        var chained = new HashTable<int, double>();
        var probing = new LinearProbingTable<int, double>();
        var model = new Dictionary<int, double>();
        for (int step = 0; step < 2000; step++)
        {
            int key = rng.Next(301);
            double value = rng.NextDouble();
            chained.Put(key, value);
            probing.Put(key, value);
            model[key] = value;
        }
        Assert.Equal(model.Count, chained.Size);
        Assert.Equal(model.Count, probing.Size);
        for (int key = -5; key < 310; key++)
        {
            Assert.Equal(
                model.ContainsKey(key),
                chained.Contains(key)
            );
            Assert.Equal(
                model.ContainsKey(key),
                probing.Contains(key)
            );
            if (model.TryGetValue(key, out double expected))
            {
                Assert.Equal(expected, chained.Get(key));
                Assert.Equal(expected, probing.Get(key));
            }
            else
            {
                Assert.Throws<KeyNotFoundException>(() =>
                    chained.Get(key)
                );
                Assert.Throws<KeyNotFoundException>(() =>
                    probing.Get(key)
                );
            }
        }
    }

    [Fact]
    public void ChainingRemovesAndResizes()
    {
        var table = new HashTable<string, int>(2);
        string[] words =
        [
            "one",
            "two",
            "three",
            "four",
            "five",
            "six",
        ];
        foreach (string word in words)
            table.Put(word, word.Length);
        Assert.True(table.LoadFactor <= 0.75);
        Assert.Equal(words.Order(), table.Keys().Order());
        table.Remove("two");
        Assert.False(table.Contains("two"));
        Assert.Equal(5, table.Size);
        Assert.Throws<KeyNotFoundException>(() =>
            table.Remove("two")
        );
    }
}
