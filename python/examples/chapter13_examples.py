"""Every snippet of chapter 13 that prints something."""

from dsa.chapter13.hashing import (
    HashTable,
    LinearProbingTable,
    polynomial_hash,
)
from dsa.chapter13.searching import (
    binary_search,
    linear_search,
    lower_bound,
)

pets = ["Firulais", "Pirata", "Luna", "Toby", "Canela"]
print(
    linear_search(pets, "Pirata"),
    linear_search(pets, "Manchado"),
)
# 1 -1

evens = list(range(0, 2_000_000, 2))
print(binary_search(evens, 1_234_566), binary_search(evens, 7))
# 617283 -1
print(
    lower_bound([1, 3, 3, 3, 7], 3),
    lower_bound([1, 3, 3, 3, 7], 5),
)
# 1 4

print(
    [
        polynomial_hash(name, 8)
        for name in ["Ana", "Luis", "Sofía", "Marta"]
    ]
)
# [4, 3, 6, 3]

phones: HashTable[str, str] = HashTable()
phones.put("Ana", "8888-1111")
phones.put("Luis", "8888-2222")
phones.put("Ana", "8888-3333")
print(
    phones.get("Ana"), phones.size(), phones.contains("Sofía")
)
# 8888-3333 2 False

table: LinearProbingTable[int, str] = LinearProbingTable(16)
# 3, 19 and 35 all go to slot 3
for key in [3, 19, 35]:
    table.put(key, f"value {key}")
print(table.get(35), table.probes)
# value 35 5
