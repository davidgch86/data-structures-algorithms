using Dsa.Chapter16.Solutions;

namespace Dsa.Chapter16.Tests;

public class SolutionsTests
{
    [Fact]
    public void Section1Works()
    {
        Assert.Equal(2, Section1.CountOverlapping("aaa", "aa"));
        Assert.True(
            Section1.IsPalindrome("Anita lava la tina")
        );
        Assert.True(
            Section1.IsPalindrome(
                "Dábale arroz a la zorra el abad"
            )
        );
        Assert.False(Section1.IsPalindrome("estructuras"));
    }

    [Fact]
    public void Section2Works()
    {
        Assert.Equal(3, Section2.ShortestPeriod("abcabcabc"));
        Assert.Equal(5, Section2.ShortestPeriod("abcab"));
        Assert.Equal("aba", Section2.LongestBorder("abacaba"));
    }

    [Fact]
    public void Section3Works()
    {
        Assert.Equal([4, 4, 2], Section3.RleBits("0000111100"));
        Assert.Equal([0, 2, 2], Section3.RleBits("1100"));
        Assert.Equal(
            2,
            Section3.RleRatio(
                "abc",
                Compression.RleEncode("abc")
            )
        );
    }

    [Fact]
    public void Section4Works()
    {
        var codes = Compression.HuffmanCodes(
            Compression.HuffmanTree("abracadabra")
        );
        Assert.Equal(
            23.0 / 11,
            Section4.AverageBits("abracadabra", codes),
            10
        );
        Assert.True(Section4.IsPrefixFree(codes.Values));
        Assert.False(Section4.IsPrefixFree(["0", "01"]));
    }

    [Fact]
    public void Section5Works()
    {
        Assert.Equal(
            "Hola",
            Section5.Rot13(Section5.Rot13("Hola"))
        );
        Assert.Equal("nop", Section5.Rot13("abc"));
        Assert.Equal(
            2.0 / 3,
            Section5.LetterFrequencies("aab!")['A'],
            10
        );
        Assert.Empty(Section5.LetterFrequencies("123"));
    }

    [Fact]
    public void ChallengesWork()
    {
        const string message =
            "En un lugar de la Mancha, de cuyo nombre no "
            + "quiero acordarme, no ha mucho tiempo "
            + "que vivia un hidalgo de los de lanza en "
            + "astillero, adarga antigua y rocin flaco";
        foreach (int shift in new[] { 1, 7, 13, 25 })
            Assert.Equal(
                shift,
                Challenges.BreakCaesar(
                    Ciphers.Caesar(message, shift)
                )
            );
        Assert.True(Challenges.IsRotation("lavida", "idalav"));
        Assert.False(Challenges.IsRotation("abc", "acb"));
        Assert.Equal(
            [0, 7],
            Challenges.RabinKarp("abracadabra", "abra")
        );
        Assert.Empty(Challenges.RabinKarp("ab", "abc"));
    }

    [Fact]
    public void RabinKarpFindsTheEmptyPatternEverywhere()
    {
        Assert.Equal(
            [0, 1, 2, 3],
            Challenges.RabinKarp("abc", "")
        );
    }
}
