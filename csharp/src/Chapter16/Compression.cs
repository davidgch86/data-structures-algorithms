using System.Text;

namespace Dsa.Chapter16;

public sealed class HuffmanNode(
    int weight,
    char? symbol = null,
    HuffmanNode? left = null,
    HuffmanNode? right = null
)
{
    public int Weight { get; } = weight;
    // only leaves have a symbol
    public char? Symbol { get; } = symbol;
    public HuffmanNode? Left { get; } = left;
    public HuffmanNode? Right { get; } = right;
}
/// <summary>
/// Lossless compression: run-length encoding and Huffman
/// coding.
/// </summary>
public static class Compression
{
    /// <summary>
    /// Replace each run of a repeated letter by its length and
    /// the letter: "GGGAA" -> "3G2A". Digits are not allowed:
    /// the decoder would take them for lengths.
    /// </summary>
    public static string RleEncode(string text)
    {
        if (text.Any(char.IsAsciiDigit))
            throw new ArgumentException(
                "The text cannot contain digits."
            );
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; )
        {
            int run = 1;
            while (
                i + run < text.Length
                && text[i + run] == text[i]
            )
                run++;
            result.Append(run).Append(text[i]);
            i += run;
        }
        return result.ToString();
    }

    public static string RleDecode(string code)
    {
        var result = new StringBuilder();
        int count = 0;
        foreach (char ch in code)
        {
            if (char.IsAsciiDigit(ch))
                // runs can be longer than 9
                count = 10 * count + (ch - '0');
            else
            {
                if (count == 0)
                    throw new ArgumentException(
                        $"No count before '{ch}'."
                    );
                result.Append(ch, count);
                count = 0;
            }
        }
        return result.ToString();
    }
    /// <summary>
    /// Join the two lightest trees again and again until one
    /// tree is left.
    /// </summary>
    public static HuffmanNode HuffmanTree(string text)
    {
        if (text.Length == 0)
            throw new ArgumentException(
                "Cannot build a tree for an empty text."
            );
        // breaks ties the same way every time
        int order = 0;
        var heap =
            new PriorityQueue<
                HuffmanNode,
                (int Weight, int Order)
            >();
        foreach (
            var group in text.GroupBy(ch => ch)
                .OrderBy(g => g.Key)
        )
            heap.Enqueue(
                new HuffmanNode(group.Count(), group.Key),
                (group.Count(), order++)
            );
        while (heap.Count > 1)
        {
            // the two least frequent trees...
            var first = heap.Dequeue();
            var second = heap.Dequeue();
            int weight = first.Weight + second.Weight;
            heap.Enqueue(
                new HuffmanNode(weight, null, first, second),
                (weight, order++)
            );
            // ...become children of a new node
        }
        return heap.Dequeue();
    }
    /// <summary>
    /// Walk the binary trie: left adds a 0, right adds a 1; a
    /// leaf's path is its code.
    /// </summary>
    public static Dictionary<char, string> HuffmanCodes(
        HuffmanNode root
    )
    {
        var codes = new Dictionary<char, string>();

        void Walk(HuffmanNode node, string path)
        {
            if (node.Symbol is char symbol)
            {
                // a text with one symbol still needs a bit
                codes[symbol] = path.Length > 0 ? path : "0";
                return;
            }
            Walk(node.Left!, path + "0");
            Walk(node.Right!, path + "1");
        }

        Walk(root, "");
        return codes;
    }

    public static string HuffmanEncode(
        string text,
        Dictionary<char, string> codes
    ) => string.Concat(text.Select(ch => codes[ch]));
    /// <summary>
    /// Follow the bits down the trie; every time we reach a
    /// leaf, write its symbol and restart.
    /// </summary>
    public static string HuffmanDecode(
        string bits,
        HuffmanNode root
    )
    {
        if (root.Symbol is char only)
            return new string(only, bits.Length);
        var result = new StringBuilder();
        var node = root;
        foreach (char bit in bits)
        {
            node = bit == '0' ? node.Left! : node.Right!;
            if (node.Symbol is char symbol)
            {
                result.Append(symbol);
                node = root;
            }
        }
        return result.ToString();
    }
}
