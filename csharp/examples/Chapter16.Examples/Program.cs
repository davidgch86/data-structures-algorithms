// Usage snippets that appear in chapter 16 of the book.
using Dsa.Chapter16;

string text = "abracadabra";
var naive = Searching.NaiveSearch(text, "abra");
var kmp = Searching.KmpSearch(text, "abra");
Console.WriteLine(
    $"{string.Join(", ", naive)} | {string.Join(", ", kmp)}"
);
// 0, 7 | 0, 7
Console.WriteLine(
    string.Join(", ", Searching.PrefixTable("abacabab"))
);
// 0, 0, 1, 0, 1, 2, 3, 2

string code = Compression.RleEncode("GGGGGAAACCTTTTTT");
string back = Compression.RleDecode(code);
bool same = back == "GGGGGAAACCTTTTTT";
Console.WriteLine($"{code} {same}");
// 5G3A2C6T True

var root = Compression.HuffmanTree(text);
var codes = Compression.HuffmanCodes(root);
Console.WriteLine(
    string.Join(
        ", ",
        codes
            .OrderBy(p => p.Value, StringComparer.Ordinal)
            .Select(p => $"{p.Key}={p.Value}")
    )
);
// a=0, c=100, d=101, b=110, r=111
string bits = Compression.HuffmanEncode(text, codes);
Console.WriteLine(
    $"{bits.Length} {8 * text.Length} "
        + $"{Compression.HuffmanDecode(bits, root)}"
);
// 23 88 abracadabra

string secret = Ciphers.Caesar("Ataque al amanecer", 3);
Console.WriteLine($"{secret} | {Ciphers.Caesar(secret, -3)}");
// Dwdtxh do dpdqhfhu | Ataque al amanecer
string hidden = Ciphers.Vigenere("Ataque al amanecer", "LIMON");
Console.WriteLine(
    $"{hidden} | "
        + $"{Ciphers.Vigenere(hidden, "LIMON", decrypt: true)}"
);
// Lbmehp ix ozlvqqrc | Ataque al amanecer
