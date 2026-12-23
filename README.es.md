# Estructuras de datos y algoritmos: código de referencia

[English](README.md) | **Español**

Código completo, pruebas, ejercicios y soluciones de los libros:

- **Estructuras de datos y algoritmos con Python**
- **Estructuras de datos y algoritmos con C#**
- **Understanding Data Structures and Algorithms with Python** (edición en inglés del libro de Python)

Los libros están pensados para desarrolladores junior que quieren entender cómo funcionan por dentro las estructuras de datos que usan todos los días. El libro de Python está en español y en inglés, y el de C# en español; el código está en inglés, como se escribe en la industria, y sigue las convenciones de cada lenguaje.

Cada fragmento de código que aparece en el libro está copiado de este repositorio y tiene pruebas.

## Contenido

| Capítulo | Tema | Python | C# | Ejercicios |
| --- | --- | --- | --- | --- |
| 1 | Tu caja de herramientas | [`python/src/dsa/chapter01`](python/src/dsa/chapter01) | [`csharp/src/Chapter01`](csharp/src/Chapter01) | [`exercises/chapter-01.md`](exercises/chapter-01.md) |
| 2 | Qué es un algoritmo y cómo medirlo | [`python/src/dsa/chapter02`](python/src/dsa/chapter02) | [`csharp/src/Chapter02`](csharp/src/Chapter02) | [`exercises/chapter-02.md`](exercises/chapter-02.md) |
| 3 | Recursión | [`python/src/dsa/chapter03`](python/src/dsa/chapter03) | [`csharp/src/Chapter03`](csharp/src/Chapter03) | [`exercises/chapter-03.md`](exercises/chapter-03.md) |
| 4 | Algoritmos voraces y backtracking | [`python/src/dsa/chapter04`](python/src/dsa/chapter04) | [`csharp/src/Chapter04`](csharp/src/Chapter04) | [`exercises/chapter-04.md`](exercises/chapter-04.md) |
| 5 | Divide y vencerás | [`python/src/dsa/chapter05`](python/src/dsa/chapter05) | [`csharp/src/Chapter05`](csharp/src/Chapter05) | [`exercises/chapter-05.md`](exercises/chapter-05.md) |
| 6 | Programación dinámica | [`python/src/dsa/chapter06`](python/src/dsa/chapter06) | [`csharp/src/Chapter06`](csharp/src/Chapter06) | [`exercises/chapter-06.md`](exercises/chapter-06.md) |
| 7 | Algoritmos probabilísticos | [`python/src/dsa/chapter07`](python/src/dsa/chapter07) | [`csharp/src/Chapter07`](csharp/src/Chapter07) | [`exercises/chapter-07.md`](exercises/chapter-07.md) |
| 8 | Tipos de datos abstractos | [`python/src/dsa/chapter08`](python/src/dsa/chapter08) | [`csharp/src/Chapter08`](csharp/src/Chapter08) | [`exercises/chapter-08.md`](exercises/chapter-08.md) |
| 9 | Listas enlazadas | [`python/src/dsa/chapter09`](python/src/dsa/chapter09) | [`csharp/src/Chapter09`](csharp/src/Chapter09) | [`exercises/chapter-09.md`](exercises/chapter-09.md) |
| 10 | Pilas y colas | [`python/src/dsa/chapter10`](python/src/dsa/chapter10) | [`csharp/src/Chapter10`](csharp/src/Chapter10) | [`exercises/chapter-10.md`](exercises/chapter-10.md) |
| 11 | Ordenamiento elemental | [`python/src/dsa/chapter11`](python/src/dsa/chapter11) | [`csharp/src/Chapter11`](csharp/src/Chapter11) | [`exercises/chapter-11.md`](exercises/chapter-11.md) |
| 12 | Ordenamiento eficiente y colas de prioridad | [`python/src/dsa/chapter12`](python/src/dsa/chapter12) | [`csharp/src/Chapter12`](csharp/src/Chapter12) | [`exercises/chapter-12.md`](exercises/chapter-12.md) |
| 13 | Búsqueda y tablas hash | [`python/src/dsa/chapter13`](python/src/dsa/chapter13) | [`csharp/src/Chapter13`](csharp/src/Chapter13) | [`exercises/chapter-13.md`](exercises/chapter-13.md) |
| 14 | Árboles binarios, de búsqueda y AVL | [`python/src/dsa/chapter14`](python/src/dsa/chapter14) | [`csharp/src/Chapter14`](csharp/src/Chapter14) | [`exercises/chapter-14.md`](exercises/chapter-14.md) |
| 15 | Grafos | [`python/src/dsa/chapter15`](python/src/dsa/chapter15) | [`csharp/src/Chapter15`](csharp/src/Chapter15) | [`exercises/chapter-15.md`](exercises/chapter-15.md) |
| 16 | Cadenas, compresión y criptografía | [`python/src/dsa/chapter16`](python/src/dsa/chapter16) | [`csharp/src/Chapter16`](csharp/src/Chapter16) | [`exercises/chapter-16.md`](exercises/chapter-16.md) |
| A | Proyecto final guiado: la clínica de nutrición | [`python/src/dsa/appendix_a`](python/src/dsa/appendix_a) | [`csharp/src/AppendixA`](csharp/src/AppendixA) | [`exercises/appendix-a.md`](exercises/appendix-a.md) |

Los enunciados en inglés están en [`exercises/en/`](exercises/en).

## Requisitos

- Python 3.12 o superior
- .NET SDK 10

## Cómo ejecutar las pruebas

### Python

```bash
cd python
python -m venv .venv
source .venv/bin/activate        # En Windows: .venv\Scripts\activate
pip install pytest
pytest
```

Con [uv](https://docs.astral.sh/uv/): `cd python && uv run --group dev pytest`.

Para ver los ejemplos de un capítulo: `PYTHONPATH=src python examples/chapter01_examples.py` (cambia el número de capítulo). En los capítulos 3, 13 y 16, la edición en inglés usa algunos textos distintos; esas versiones están en `examples/en/`.

### C#

```bash
cd csharp
dotnet test
```

Para ver los ejemplos de un capítulo: `dotnet run --project examples/Chapter01.Examples` (cambia el número de capítulo).

## Estructura del repositorio

```text
python/
  src/dsa/chapterNN/              código del capítulo
  src/dsa/chapterNN/solutions/    soluciones de los ejercicios
  tests/chapterNN/                pruebas con pytest
  examples/                       ejemplos de uso que aparecen en el libro
  examples/en/                    los que cambian en la edición en inglés
csharp/
  src/ChapterNN/                  código del capítulo
  src/ChapterNN/Solutions/        soluciones de los ejercicios
  tests/ChapterNN.Tests/          pruebas con xUnit
  examples/ChapterNN.Examples/    ejemplos de uso que aparecen en el libro
exercises/                        enunciados de los ejercicios
  en/                             enunciados en inglés
```

## Licencia

El código (`python/` y `csharp/`) se publica bajo la licencia MIT (ver [LICENSE](LICENSE)). Los enunciados de [`exercises/`](exercises) forman parte de los libros y conservan todos los derechos reservados (ver [exercises/LICENSE.md](exercises/LICENSE.md)). El resto del texto de los libros no está en este repositorio.

Este es un proyecto independiente. No está afiliado, patrocinado ni aprobado por Microsoft Corporation ni por la Python Software Foundation.
