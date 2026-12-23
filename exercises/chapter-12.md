# Capítulo 12: Ordenamiento eficiente y colas de prioridad — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter12/solutions/`](../python/src/dsa/chapter12/solutions/)
- Código en C#: [`csharp/src/Chapter12/Solutions/`](../csharp/src/Chapter12/Solutions/)

## 12.1 Shell sort: inserción con saltos

1. **Probar otros saltos.** Escribe `shell_sort_with_gaps(items, gaps)` / `ShellSortWithGaps(items, gaps)` y `shell_gaps(n)` / `ShellGaps(n)`.

    **`shell_sort_with_gaps` / `ShellSortWithGaps` recibe:** una lista, que ordena en su lugar, y cualquier secuencia de saltos que termine en 1. **Devuelve:** cuántas comparaciones hizo.\
    **`shell_gaps` / `ShellGaps` devuelve:** la secuencia original de Shell para n elementos: n/2, n/4, …, 1, con división entera.\
    **Ejemplo:** `shell_gaps(10)` / `ShellGaps(10)` devuelve \[5, 2, 1\].\
    **Para comparar:** ordena la misma lista aleatoria de 100 elementos con la secuencia de Shell y con la de esta sección. ¿Cuál compara menos?

2. **¿Está h-ordenada?** Una lista está **h-ordenada** si cada elemento es mayor o igual que el que está h posiciones antes. Escribe `is_h_sorted(items, h)` / `IsHSorted(items, h)`.

    **Recibe:** una lista y un salto h.\
    **Devuelve:** `True` / `true` si está h-ordenada.\
    **Ejemplo:** \[1, 0, 2, 1, 3\] está 2-ordenada, aunque no esté ordenada; \[3, 1, 2\] no lo está.

## 12.2 Merge sort: dividir, ordenar y mezclar

1. **Merge sort sin recursión.** Escribe `bottom_up_merge_sort(items)` / `BottomUpMergeSort(items)`.

    **Recibe:** una lista, que ordena en su lugar.\
    **Regla:** sin recursión; mezcla pedazos de tamaño 1, luego de 2, de 4, de 8…, hasta cubrir la lista.\
    **Ejemplo:** \[5, 2, 4, 1, 3\] queda \[1, 2, 3, 4, 5\].\
    **Pista:** la mezcla de la sección sirve tal cual; solo cambia quién decide qué pedazos mezclar.

2. **Tramos ya ordenados.** Escribe `natural_runs(items)` / `NaturalRuns(items)`. Es la idea con la que arranca Timsort, el ordenamiento de Python.

    **Recibe:** una lista.\
    **Devuelve:** la lista partida en sus tramos ordenados más largos, de izquierda a derecha.\
    **Ejemplo:** \[3, 5, 8, 2, 4, 1, 6\] devuelve \[\[3, 5, 8\], \[2, 4\], \[1, 6\]\].

## 12.3 Quicksort: partir alrededor de un pivote

1. **Tres zonas.** Con muchos valores repetidos, la partición de esta sección se desperdicia. Escribe `three_way_partition(items, pivot)` / `ThreeWayPartition(items, pivot)`, el problema de la **bandera holandesa** de Dijkstra, y úsala en `three_way_quicksort(items)` / `ThreeWayQuicksort(items)`.

    **Recibe:** una lista y un valor pivote.\
    **Hace:** reacomoda la lista en tres zonas: los menores que el pivote, los iguales y los mayores.\
    **Devuelve:** dos posiciones, `lt` y `gt`: donde empiezan los iguales y donde empiezan los mayores.\
    **Ejemplo:** con \[3, 1, 3, 5, 3, 2\] y pivote 3 devuelve (2, 5): los menores ocupan las posiciones 0 y 1, los tres 3 van de la 2 a la 4, y el 5 queda en la 5.\
    **Para pensar:** en el quicksort de tres zonas, ¿por qué la zona del medio ya no se vuelve a ordenar?

## 12.4 El montículo y la cola de prioridad

1. **Los k mayores.** Escribe `k_largest(items, k)` / `KLargest(items, k)`.

    **Recibe:** una lista, quizá enorme, y un número k.\
    **Devuelve:** los k mayores, del mayor al menor.\
    **Regla:** usa un montículo de mínimos que nunca tenga más de k elementos.\
    **Ejemplo:** con \[7, 2, 9, 4, 1, 8\] y k = 3 devuelve \[9, 8, 7\].\
    **Para pensar:** ¿por qué cuesta O(n log k) y no O(n log n)?

2. **Unir listas ordenadas.** Varias sucursales mandan sus ventas ya ordenadas y quieres una sola lista. Escribe `merge_k_sorted(lists)` / `MergeKSorted(lists)`.

    **Recibe:** varias listas, cada una ordenada.\
    **Devuelve:** una sola lista ordenada con todos los valores.\
    **Regla:** en el montículo solo puede estar el primer elemento pendiente de cada lista.\
    **Ejemplo:** con \[1, 4, 9\], \[2, 3\] y \[5\] devuelve \[1, 2, 3, 4, 5, 9\].\
    **Pista:** guarda en el montículo, junto con el valor, de qué lista vino y en qué posición iba.

## 12.5 Heap sort

1. **¿Es un montículo?** Escribe `is_max_heap(items)` / `IsMaxHeap(items)`.

    **Recibe:** una lista que representa un árbol como en esta sección.\
    **Devuelve:** `True` / `true` si cada padre es mayor o igual que sus hijos.\
    **Ejemplo:** \[9, 5, 8, 1, 3\] sí lo es; \[5, 9, 8\] no.

2. **Heap sort sencillo.** Escribe `heap_sort_with_heap(items)` / `HeapSortWithHeap(items)` con la clase `BinaryHeap` de este capítulo.

    **Recibe:** una lista, que no cambia.\
    **Devuelve:** una lista nueva ordenada de menor a mayor.\
    **Ejemplo:** \[4, 1, 3\] devuelve \[1, 3, 4\].\
    **Para pensar:** ¿cuánta memoria extra usa, comparado con el heap sort en el lugar?

## 12.6 Radix sort: ordenar sin comparar

1. **Ordenar contando.** Escribe `counting_sort(items, max_value)` / `CountingSort(items, maxValue)`.

    **Recibe:** enteros entre 0 y el valor máximo, ambos incluidos.\
    **Devuelve:** una lista nueva con los mismos valores en orden.\
    **Regla:** sin comparar elementos: cuenta cuántas veces aparece cada valor y escríbelos en orden.\
    **Ejemplo:** con \[3, 0, 2, 3, 1\] y máximo 3 devuelve \[0, 1, 2, 3, 3\].\
    **Para pensar:** ¿cuándo conviene y cuándo no? Piensa en ordenar cinco números entre 0 y mil millones.

2. **Palabras letra por letra.** Escribe `radix_sort_words(words)` / `RadixSortWords(words)`.

    **Recibe:** palabras en minúscula, todas del mismo largo.\
    **Devuelve:** una lista nueva en orden alfabético.\
    **Regla:** ordena letra por letra, empezando por la última, con un método estable en cada paso.\
    **Ejemplo:** `sol`, `mar`, `luz`, `mal` queda `luz`, `mal`, `mar`, `sol`.

## 12.7 Elegir un método

1. **Los temas del día.** Quieres los temas más comentados del día. Escribe `top_k_frequent(words, k)` / `TopKFrequent(words, k)`.

    **Recibe:** una lista de palabras y un número k.\
    **Devuelve:** las k palabras que más se repiten, de mayor a menor frecuencia. Si dos empatan, va primero la que sigue el orden alfabético.\
    **Ejemplo:** con `la`, `de`, `la`, `casa`, `de`, `la`, `oro` y k = 2 devuelve `la`, `de`.

2. **La cola de trabajos, con lo que ya trae el lenguaje.** Escribe `schedule(tasks)` / `Schedule(tasks)`, que atienda la cola de trabajos del capítulo 10 con `heapq` (Python) / `PriorityQueue` (C#).

    **Recibe:** pares de nombre y prioridad.\
    **Devuelve:** los nombres en el orden en que se atienden: primero la prioridad mayor y, si empatan, el que llegó primero.\
    **Ejemplo:** con informe (2), alerta (5) y café (1) devuelve alerta, informe, café.\
    **Pista:** `heapq` saca primero el menor, así que guarda la prioridad cambiada de signo (Python) / `PriorityQueue` saca primero el menor, así que guarda la prioridad cambiada de signo (C#), junto con el orden de llegada para desempatar.

## 12.8 Desafíos del final del capítulo

1. **El salario del medio.** Llegan respuestas de una encuesta de salarios, una por una, y en cualquier momento alguien pregunta cuál es la mediana hasta ahora. Escribe `RunningMedian`.

    **Debe tener:** `add(value)` / `Add(value)` y `median()` / `Median()`. Con una cantidad par de datos, la mediana es el promedio de los dos del centro.\
    **Ejemplo:** después de 500 la mediana es 500; después de 300, 400; después de 800, 500; y después de 400, 450.\
    **Pista:** divide los datos en dos montículos, uno de máximos con la mitad más baja y uno de mínimos con la más alta, y mantenlos parejos.

2. **Mensajes casi en orden.** Por demoras de la red, cada mensaje llegó como mucho k lugares antes o después del que le tocaba. Escribe `sort_nearly_sorted(items, k)` / `SortNearlySorted(items, k)`.

    **Recibe:** los números de los mensajes en el orden en que llegaron, y k.\
    **Devuelve:** una lista nueva en orden.\
    **Regla:** O(n log k).\
    **Ejemplo:** con \[2, 1, 4, 3, 6, 5\] y k = 1 devuelve \[1, 2, 3, 4, 5, 6\].\
    **Pista:** ¿cuántos mensajes tienes que mirar para estar seguro de cuál va primero?

3. **Quicksort híbrido.** Escribe `hybrid_quicksort(items, cutoff)` / `HybridQuicksort(items, cutoff)`.

    **Recibe:** una lista, que ordena en su lugar, y un tamaño de corte.\
    **Regla:** funciona como el quicksort, pero cuando un pedazo tiene menos de `cutoff` elementos lo ordena por inserción.\
    **Para medir:** prueba con varios valores de `cutoff`, por ejemplo 4, 8, 16 y 32, y busca cuál es más rápido en tu computadora.
