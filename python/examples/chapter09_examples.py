"""Usage examples shown in chapter 9.

Run from the python/ folder:  PYTHONPATH=src python
examples/chapter09_examples.py
"""

from collections import deque

from dsa.chapter09 import Node, SinglyLinkedList

# Section 9.2: nodes by hand
c = Node("fridge")
b = Node("sofa", c)
a = Node("door", b)
print(a.next.next.data)
# fridge

# Section 9.3: a list that feels like a real list
pets = SinglyLinkedList(["pirate", "spotty"])
print(len(pets))
# 2
print("pirate" in pets)
# True

# Section 9.6: the built-in alternative
line = deque(["Ana", "Luis"])
line.appendleft("Sofía")  # O(1)
line.popleft()  # O(1)
print(list(line))
# ['Ana', 'Luis']
