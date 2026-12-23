"""Section 10.2: applications of the stack."""

from dsa.chapter10.stacks import LinkedStack

PRECEDENCE = {"+": 1, "-": 1, "*": 2, "/": 2}


def infix_to_postfix(expression: str) -> str:
    """Shunting-yard for + - * / and parentheses; tokens
    separated by spaces.
    """
    output: list[str] = []
    operators: LinkedStack[str] = LinkedStack()
    for token in expression.split():
        if token == "(":
            operators.push(token)
        elif token == ")":
            while operators.peek() != "(":
                output.append(operators.pop())
            # drop the "("
            operators.pop()
        elif token in PRECEDENCE:
            while (
                not operators.is_empty()
                and operators.peek() != "("
                and PRECEDENCE[operators.peek()]
                >= PRECEDENCE[token]
            ):
                output.append(operators.pop())
            operators.push(token)
        else:
            output.append(token)
    while not operators.is_empty():
        if operators.peek() == "(":
            raise ValueError("a ( is never closed")
        output.append(operators.pop())
    return " ".join(output)


class TextEditor:
    """Typing with undo and redo, each kept in its own stack."""

    def __init__(self) -> None:
        self.text = ""
        self._undo: LinkedStack[str] = LinkedStack()
        self._redo: LinkedStack[str] = LinkedStack()

    def type(self, words: str) -> None:
        self._undo.push(self.text)
        # a new edit forgets the redo history
        self._redo = LinkedStack()
        self.text += words

    def undo(self) -> None:
        if not self._undo.is_empty():
            self._redo.push(self.text)
            self.text = self._undo.pop()

    def redo(self) -> None:
        if not self._redo.is_empty():
            self._undo.push(self.text)
            self.text = self._redo.pop()
