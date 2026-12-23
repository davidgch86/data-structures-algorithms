namespace Dsa.Chapter10.Solutions;

/// <summary>Section 10.2: applications of the stack.</summary>
public static class Section2
{
    private static readonly Dictionary<string, int> Precedence =
        new()
        {
            ["+"] = 1,
            ["-"] = 1,
            ["*"] = 2,
            ["/"] = 2,
        };

    /// <summary>
    /// Shunting-yard for + - * / and parentheses; tokens
    /// separated by spaces.
    /// </summary>
    public static string InfixToPostfix(string expression)
    {
        var output = new List<string>();
        var operators = new LinkedStack<string>();
        foreach (
            string token in expression.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            if (token == "(")
                operators.Push(token);
            else if (token == ")")
            {
                while (operators.Peek() != "(")
                    output.Add(operators.Pop());
                // drop the "("
                operators.Pop();
            }
            else if (
                Precedence.TryGetValue(token, out int level)
            )
            {
                while (
                    !operators.IsEmpty
                    && operators.Peek() != "("
                    && Precedence[operators.Peek()] >= level
                )
                    output.Add(operators.Pop());
                operators.Push(token);
            }
            else
                output.Add(token);
        }
        while (!operators.IsEmpty)
        {
            if (operators.Peek() == "(")
                throw new ArgumentException(
                    "A ( is never closed."
                );
            output.Add(operators.Pop());
        }
        return string.Join(" ", output);
    }
}

/// <summary>
/// Typing with undo and redo, each kept in its own stack.
/// </summary>
public class TextEditor
{
    private readonly LinkedStack<string> undo = new();
    private LinkedStack<string> redo = new();

    public string Text { get; private set; } = "";

    public void Type(string words)
    {
        undo.Push(Text);
        // a new edit forgets the redo history
        redo = new LinkedStack<string>();
        Text += words;
    }

    public void Undo()
    {
        if (!undo.IsEmpty)
        {
            redo.Push(Text);
            Text = undo.Pop();
        }
    }

    public void Redo()
    {
        if (!redo.IsEmpty)
        {
            undo.Push(Text);
            Text = redo.Pop();
        }
    }
}
