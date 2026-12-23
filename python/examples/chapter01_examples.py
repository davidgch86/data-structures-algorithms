"""Usage snippets that appear in chapter 1 of the book."""

from dsa.chapter01.basics import average, grade_label
from dsa.chapter01.collections_tour import word_frequencies
from dsa.chapter01.sequences import even_numbers
from dsa.chapter01.shapes import (
    Circle,
    Pair,
    Rectangle,
    total_area,
)

name = "Ana"
age = 31
height = 1.68
is_student = True
print(f"{name} is {age} years old")
# Ana is 31 years old

print(average([4, 8, 9]))
# 7.0
print(grade_label(75))
# pass

guests = ["Ana", "Luis"]
guests.append("Sofía")
ages = {"Ana": 31, "Luis": 28}
ages["Sofía"] = 25
print(len(guests), ages["Luis"])
# 3 28
print("Luis" in guests)
# True

print(word_frequencies("to be or not to be")["be"])
# 2

shapes = [Rectangle(2, 3), Rectangle(1, 1)]
print(total_area(shapes))
# 7
print(round(Circle(1).area(), 2))
# 3.14
print(Pair("Ana", 31).swap())
# Pair(first=31, second='Ana')

for n in even_numbers(6):
    print(n, end=" ")  # 0 2 4 6
print()
