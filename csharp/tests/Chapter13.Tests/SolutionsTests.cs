using Dsa.Chapter13.Solutions;

namespace Dsa.Chapter13.Tests;

public class SolutionsTests
{
    [Fact]
    public void Section1Works()
    {
        Assert.Equal(
            [0, 2, 4],
            Section1.FindAll([1, 2, 1, 3, 1], 1)
        );
        List<int> items = [4, 8, 15];
        Assert.Equal(1, Section1.SentinelSearch(items, 8));
        Assert.Equal(-1, Section1.SentinelSearch(items, 9));
        Assert.Equal([4, 8, 15], items);
    }

    [Fact]
    public void Section2Works()
    {
        Assert.Equal(
            3,
            Section2.CountOccurrences([1, 3, 3, 3, 7], 3)
        );
        Assert.Equal(
            0,
            Section2.CountOccurrences([1, 3, 7], 4)
        );
        Assert.Equal(
            [0, 1, 1, 2, 3, 4, 1_000_000],
            new long[]
            {
                0,
                1,
                3,
                4,
                15,
                16,
                1_000_000_000_000,
            }.Select(Section2.IntegerSqrt)
        );
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Section2.IntegerSqrt(-1)
        );
    }

    [Fact]
    public void Section3Works()
    {
        string[] names = ["Ana", "Luis", "Sofía", "Marta"];
        Assert.Equal(2, Section3.BucketCounts(names, 8)[3]);
        Assert.Equal(
            ("Luis", "Marta"),
            Section3.FirstCollision(names, 8)
        );
        Assert.Null(Section3.FirstCollision(["Ana"], 8));
    }

    [Fact]
    public void Section4Works()
    {
        var counts = Section4.WordFrequencies(
            "the cat and The dog"
        );
        Assert.Equal(2, counts.Get("the"));
        Assert.Equal(
            (1, 3),
            Section4.TwoSum([250, 400, 125, 600, 375], 1000)
        );
        Assert.Equal((0, 1), Section4.TwoSum([3, 3], 6));
        Assert.Null(Section4.TwoSum([1, 2], 7));
    }

    [Fact]
    public void Section5Works()
    {
        var rng = new Random(4);
        var table = new RemovableProbingTable<int, int>(8);
        var model = new Dictionary<int, int>();
        for (int step = 0; step < 3000; step++)
        {
            int key = rng.Next(61);
            if (
                rng.NextDouble() < 0.4
                && model.ContainsKey(key)
            )
            {
                table.Remove(key);
                model.Remove(key);
            }
            else
            {
                table.Put(key, 2 * key);
                model[key] = 2 * key;
            }
            Assert.Equal(model.Count, table.Size);
        }
        for (int key = 0; key <= 60; key++)
            Assert.Equal(
                model.ContainsKey(key),
                table.Contains(key)
            );
        Assert.Throws<KeyNotFoundException>(() =>
            table.Remove(1000)
        );
        Assert.Equal(
            1.5,
            Section5.AverageProbes([0, 64, 128, 192], 64)
        );
    }

    [Fact]
    public void Section6Works()
    {
        var groups = Section6.GroupAnagrams([
            "roma",
            "amor",
            "mora",
            "sol",
            "los",
            "mar",
        ]);
        Assert.Equal(
            ["3", "2", "1"],
            groups.Select(g => g.Count.ToString())
        );
        Assert.Equal(
            ["Luis"],
            Section6.CommonMembers(
                ["Ana", "Luis"],
                ["Luis", "Sofía"]
            )
        );
    }

    [Fact]
    public void ChallengesWork()
    {
        var cache = new LruCache(2);
        cache.Put("a", "1");
        cache.Put("b", "2");
        Assert.Equal("1", cache.Get("a"));
        // forgets b, the least recently used
        cache.Put("c", "3");
        Assert.Null(cache.Get("b"));
        Assert.Equal("1", cache.Get("a"));
        Assert.Equal(
            4,
            Challenges.LongestConsecutive([
                58,
                12,
                60,
                11,
                59,
                13,
                57,
                30,
            ])
        );
        Assert.True(
            Challenges.HasZeroSumSlice([5, 3, -7, 4, 2])
        );
        Assert.False(Challenges.HasZeroSumSlice([1, 2, 3]));
    }

    [Fact]
    public void CountOccurrencesOfTheLargestInt()
    {
        Assert.Equal(
            1,
            Section2.CountOccurrences(
                [1, int.MaxValue],
                int.MaxValue
            )
        );
    }

    [Fact]
    public void LruCacheRejectsZeroCapacity() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new LruCache(0)
        );
}
