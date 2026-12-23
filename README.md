# Data Structures and Algorithms: reference code

**English** | [Español](README.es.md)

Complete code, tests, exercises and solutions for the books:

- **Understanding Data Structures and Algorithms with Python** (English edition)
- **Estructuras de datos y algoritmos con Python** (Data Structures and Algorithms with Python)
- **Estructuras de datos y algoritmos con C#** (Data Structures and Algorithms with C#)

The books are written for junior developers who want to understand how the data structures they use every day work under the hood. The Python book is available in English and Spanish, and the C# book in Spanish; the code and its documentation are in English, as is standard in the industry, and follow each language's conventions.

Every code snippet in the books is copied from this repository and is covered by tests.

## Contents

| Chapter | Topic | Python | C# | Exercises | In Spanish |
| --- | --- | --- | --- | --- | --- |
| 1 | Your toolbox | [`python/src/dsa/chapter01`](python/src/dsa/chapter01) | [`csharp/src/Chapter01`](csharp/src/Chapter01) | [`exercises/en/chapter-01.md`](exercises/en/chapter-01.md) | [`chapter-01.md`](exercises/chapter-01.md) |
| 2 | What an algorithm is and how to measure it | [`python/src/dsa/chapter02`](python/src/dsa/chapter02) | [`csharp/src/Chapter02`](csharp/src/Chapter02) | [`exercises/en/chapter-02.md`](exercises/en/chapter-02.md) | [`chapter-02.md`](exercises/chapter-02.md) |
| 3 | Recursion | [`python/src/dsa/chapter03`](python/src/dsa/chapter03) | [`csharp/src/Chapter03`](csharp/src/Chapter03) | [`exercises/en/chapter-03.md`](exercises/en/chapter-03.md) | [`chapter-03.md`](exercises/chapter-03.md) |
| 4 | Greedy algorithms and backtracking | [`python/src/dsa/chapter04`](python/src/dsa/chapter04) | [`csharp/src/Chapter04`](csharp/src/Chapter04) | [`exercises/en/chapter-04.md`](exercises/en/chapter-04.md) | [`chapter-04.md`](exercises/chapter-04.md) |
| 5 | Divide and conquer | [`python/src/dsa/chapter05`](python/src/dsa/chapter05) | [`csharp/src/Chapter05`](csharp/src/Chapter05) | [`exercises/en/chapter-05.md`](exercises/en/chapter-05.md) | [`chapter-05.md`](exercises/chapter-05.md) |
| 6 | Dynamic programming | [`python/src/dsa/chapter06`](python/src/dsa/chapter06) | [`csharp/src/Chapter06`](csharp/src/Chapter06) | [`exercises/en/chapter-06.md`](exercises/en/chapter-06.md) | [`chapter-06.md`](exercises/chapter-06.md) |
| 7 | Probabilistic algorithms | [`python/src/dsa/chapter07`](python/src/dsa/chapter07) | [`csharp/src/Chapter07`](csharp/src/Chapter07) | [`exercises/en/chapter-07.md`](exercises/en/chapter-07.md) | [`chapter-07.md`](exercises/chapter-07.md) |
| 8 | Abstract data types | [`python/src/dsa/chapter08`](python/src/dsa/chapter08) | [`csharp/src/Chapter08`](csharp/src/Chapter08) | [`exercises/en/chapter-08.md`](exercises/en/chapter-08.md) | [`chapter-08.md`](exercises/chapter-08.md) |
| 9 | Linked lists | [`python/src/dsa/chapter09`](python/src/dsa/chapter09) | [`csharp/src/Chapter09`](csharp/src/Chapter09) | [`exercises/en/chapter-09.md`](exercises/en/chapter-09.md) | [`chapter-09.md`](exercises/chapter-09.md) |
| 10 | Stacks and queues | [`python/src/dsa/chapter10`](python/src/dsa/chapter10) | [`csharp/src/Chapter10`](csharp/src/Chapter10) | [`exercises/en/chapter-10.md`](exercises/en/chapter-10.md) | [`chapter-10.md`](exercises/chapter-10.md) |
| 11 | Elementary sorting | [`python/src/dsa/chapter11`](python/src/dsa/chapter11) | [`csharp/src/Chapter11`](csharp/src/Chapter11) | [`exercises/en/chapter-11.md`](exercises/en/chapter-11.md) | [`chapter-11.md`](exercises/chapter-11.md) |
| 12 | Efficient sorting and priority queues | [`python/src/dsa/chapter12`](python/src/dsa/chapter12) | [`csharp/src/Chapter12`](csharp/src/Chapter12) | [`exercises/en/chapter-12.md`](exercises/en/chapter-12.md) | [`chapter-12.md`](exercises/chapter-12.md) |
| 13 | Searching and hash tables | [`python/src/dsa/chapter13`](python/src/dsa/chapter13) | [`csharp/src/Chapter13`](csharp/src/Chapter13) | [`exercises/en/chapter-13.md`](exercises/en/chapter-13.md) | [`chapter-13.md`](exercises/chapter-13.md) |
| 14 | Binary trees, search trees and AVL trees | [`python/src/dsa/chapter14`](python/src/dsa/chapter14) | [`csharp/src/Chapter14`](csharp/src/Chapter14) | [`exercises/en/chapter-14.md`](exercises/en/chapter-14.md) | [`chapter-14.md`](exercises/chapter-14.md) |
| 15 | Graphs | [`python/src/dsa/chapter15`](python/src/dsa/chapter15) | [`csharp/src/Chapter15`](csharp/src/Chapter15) | [`exercises/en/chapter-15.md`](exercises/en/chapter-15.md) | [`chapter-15.md`](exercises/chapter-15.md) |
| 16 | Strings, compression and cryptography | [`python/src/dsa/chapter16`](python/src/dsa/chapter16) | [`csharp/src/Chapter16`](csharp/src/Chapter16) | [`exercises/en/chapter-16.md`](exercises/en/chapter-16.md) | [`chapter-16.md`](exercises/chapter-16.md) |
| A | Guided final project: the nutrition clinic | [`python/src/dsa/appendix_a`](python/src/dsa/appendix_a) | [`csharp/src/AppendixA`](csharp/src/AppendixA) | [`exercises/en/appendix-a.md`](exercises/en/appendix-a.md) | [`appendix-a.md`](exercises/appendix-a.md) |

## Requirements

- Python 3.12 or later
- .NET SDK 10

## Running the tests

### Python

```bash
cd python
python -m venv .venv
source .venv/bin/activate        # On Windows: .venv\Scripts\activate
pip install pytest
pytest
```

With [uv](https://docs.astral.sh/uv/): `cd python && uv run --group dev pytest`.

To run a chapter's examples: `PYTHONPATH=src python examples/chapter01_examples.py` (change the chapter number). In chapters 3, 13, and 16, the English edition uses a few different strings; those versions are in `examples/en/`.

### C#

```bash
cd csharp
dotnet test
```

To run a chapter's examples: `dotnet run --project examples/Chapter01.Examples` (change the chapter number).

## Repository layout

```text
python/
  src/dsa/chapterNN/              chapter code
  src/dsa/chapterNN/solutions/    exercise solutions
  tests/chapterNN/                pytest tests
  examples/                       usage examples shown in the book
  examples/en/                    the ones that differ in the English edition
csharp/
  src/ChapterNN/                  chapter code
  src/ChapterNN/Solutions/        exercise solutions
  tests/ChapterNN.Tests/          xUnit tests
  examples/ChapterNN.Examples/    usage examples shown in the book
exercises/                        exercise statements (in Spanish)
  en/                             exercise statements (in English)
```

## License

The code (`python/` and `csharp/`) is released under the MIT License (see [LICENSE](LICENSE)). The statements in [`exercises/`](exercises) are part of the books and all rights are reserved (see [exercises/LICENSE.md](exercises/LICENSE.md)). The rest of the text of the books is not in this repository.

This is an independent project. It is not affiliated with, sponsored or approved by Microsoft Corporation or the Python Software Foundation.
