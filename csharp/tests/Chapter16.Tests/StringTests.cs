namespace Dsa.Chapter16.Tests;

public class StringTests
{
    private static List<int> Brute(
        string text,
        string pattern
    ) =>
        [
            .. Enumerable
                .Range(
                    0,
                    Math.Max(
                        0,
                        text.Length - pattern.Length + 1
                    )
                )
                .Where(i =>
                    text.Substring(i, pattern.Length) == pattern
                ),
        ];

    [Fact]
    public void SearchesAgree()
    {
        var rng = new Random(16);
        for (int round = 0; round < 300; round++)
        {
            string text = new([
                .. Enumerable
                    .Range(0, rng.Next(31))
                    .Select(_ => "ab"[rng.Next(2)]),
            ]);
            string pattern = new([
                .. Enumerable
                    .Range(0, rng.Next(1, 5))
                    .Select(_ => "ab"[rng.Next(2)]),
            ]);
            Assert.Equal(
                Brute(text, pattern),
                Searching.NaiveSearch(text, pattern)
            );
            Assert.Equal(
                Brute(text, pattern),
                Searching.KmpSearch(text, pattern)
            );
        }
    }

    [Fact]
    public void RleRoundTrips()
    {
        foreach (
            string text in new[]
            {
                "",
                "a",
                "aaaaaaaaaaaab",
                "abc",
                new string('x', 25),
            }
        )
            Assert.Equal(
                text,
                Compression.RleDecode(
                    Compression.RleEncode(text)
                )
            );
        Assert.Equal(
            "25x",
            Compression.RleEncode(new string('x', 25))
        );
    }

    [Fact]
    public void HuffmanRoundTrips()
    {
        var rng = new Random(1);
        for (int round = 0; round < 50; round++)
        {
            string text = new([
                .. Enumerable
                    .Range(0, rng.Next(1, 61))
                    .Select(_ => "aaaabbc d"[rng.Next(9)]),
            ]);
            var root = Compression.HuffmanTree(text);
            string bits = Compression.HuffmanEncode(
                text,
                Compression.HuffmanCodes(root)
            );
            Assert.Equal(
                text,
                Compression.HuffmanDecode(bits, root)
            );
            Assert.True(bits.Length <= 8 * text.Length);
        }
        var single = Compression.HuffmanTree("zzz");
        Assert.Equal(
            "zzz",
            Compression.HuffmanDecode(
                Compression.HuffmanEncode(
                    "zzz",
                    Compression.HuffmanCodes(single)
                ),
                single
            )
        );
        Assert.Throws<ArgumentException>(() =>
            Compression.HuffmanTree("")
        );
    }

    [Fact]
    public void CiphersWork()
    {
        Assert.Equal(
            "LXFOPVEFRNHR",
            Ciphers.Vigenere("ATTACKATDAWN", "LEMON")
        );
        Assert.Equal("abc", Ciphers.Caesar("xyz", 3));
        Assert.Equal(
            "¡Mtqf, Ñfsiú!",
            Ciphers.Caesar("¡Hola, Ñandú!", 5)
        );
        Assert.Equal(
            "Hola mundo",
            Ciphers.Vigenere(
                Ciphers.Vigenere("Hola mundo", "clave"),
                "clave",
                decrypt: true
            )
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("MI CLAVE")]
    [InlineData("NIÑO")]
    [InlineData("K3Y")]
    public void VigenereRejectsKeysOutsideTheAlphabet(
        string key
    )
    {
        Assert.Throws<ArgumentException>(() =>
            Ciphers.Vigenere("HOLA", key)
        );
    }

    [Fact]
    public void RleRejectsDigits()
    {
        Assert.Throws<ArgumentException>(() =>
            Compression.RleEncode("112")
        );
        Assert.Equal(
            "x²²",
            Compression.RleDecode(Compression.RleEncode("x²²"))
        );
    }

    [Fact]
    public void RleDecodeRejectsMissingCount() =>
        Assert.Throws<ArgumentException>(
            () => Compression.RleDecode("abc")
        );
}
