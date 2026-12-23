# Capítulo 11: Ordenamiento elemental — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter11/solutions/`](../python/src/dsa/chapter11/solutions/)
- Código en C#: [`csharp/src/Chapter11/Solutions/`](../csharp/src/Chapter11/Solutions/)

## 11.1 Qué significa ordenar

1. **¿Ya está ordenada?** Escribe `is_sorted(items)` / `IsSorted(items)`.

    **Recibe:** una lista.\
    **Devuelve:** `True` / `true` si ningún valor es menor que el anterior.\
    **Regla:** a lo sumo n − 1 comparaciones.\
    **Ejemplo:** \[1, 2, 2, 5\] devuelve `True` / `true`; \[3, 1\] devuelve `False` / `false`.

2. **Contar el desorden.** Una **inversión** es un par de posiciones i < j con `items[j] < items[i]`. Escribe `count_inversions(items)` / `CountInversions(items)`.

    **Recibe:** una lista.\
    **Devuelve:** cuántas inversiones tiene.\
    **Ejemplo:** \[3, 1, 2\] tiene 2: el par (3, 1) y el par (3, 2).\
    **Respuesta esperada:** cuántas tiene una lista ordenada y cuántas una al revés de n elementos.

## 11.2 Burbuja, burbuja mejorada y hundimiento

1. **De mayor a menor.** Escribe `sinking_sort_descending(items)` / `SinkingSortDescending(items)`.

    **Recibe:** una lista, que ordena en su lugar de mayor a menor.\
    **Ejemplo:** \[3, 1, 2\] queda \[3, 2, 1\].\
    **Para pensar:** ¿qué es lo único que tienes que cambiar del hundimiento?

2. **Ordenamiento por sacudida.** El *cocktail sort* alterna una pasada de hundimiento, de izquierda a derecha, y una de burbuja, de derecha a izquierda. Para cuando una vuelta completa no cambia nada. Escribe `cocktail_sort(items)` / `CocktailSort(items)`.

    **Recibe:** una lista, que ordena en su lugar.\
    **Devuelve:** las comparaciones y los movimientos, como los métodos de la sección.\
    **Respuesta esperada:** una lista con la que haga menos comparaciones que la burbuja mejorada. Prueba con listas donde el mayor esté al inicio.

## 11.3 Selección: con intercambio y con conteo

1. **Solo los k menores.** Escribe `smallest_k(items, k)` / `SmallestK(items, k)`.

    **Recibe:** una lista y un número k.\
    **Devuelve:** una lista nueva con los k menores, en orden.\
    **Regla:** haz solo las primeras k pasadas de la selección.\
    **Ejemplo:** con \[7, 2, 9, 4, 1\] y k = 3 devuelve \[1, 2, 4\].\
    **Para pensar:** ¿cuánto cuesta, en función de n y de k?

2. **Lugares en un ranking.** Escribe `ranks(items)` / `Ranks(items)`, con la idea del conteo.

    **Recibe:** una lista de notas.\
    **Devuelve:** el lugar de cada nota, en el mismo orden: 1 es la más alta y las notas iguales comparten el mejor lugar.\
    **Ejemplo:** \[70, 95, 80, 95\] devuelve \[4, 1, 3, 1\].\
    **Pista:** el lugar de una nota es uno más que la cantidad de notas mayores que ella.

## 11.4 Inserción

1. **Agregar sin desordenar.** Escribe `insert_sorted(items, value)` / `InsertSorted(items, value)`: un solo paso de la inserción.

    **Recibe:** una lista ya ordenada y un valor.\
    **Hace:** agrega el valor en su lugar; no devuelve nada.\
    **Ejemplo:** en \[1, 3, 5\], agregar 4 deja \[1, 3, 4, 5\].

2. **Inserción binaria.** La inserción binaria busca el lugar de cada elemento con búsqueda binaria (capítulo 5) en vez de compararlo uno por uno. Escribe `binary_insertion_sort(items)` / `BinaryInsertionSort(items)`.

    **Recibe:** una lista, que ordena en su lugar.\
    **Devuelve:** cuántas comparaciones hizo.\
    **Ejemplo:** \[5, 2, 4, 1, 3\] queda ordenada con 7 comparaciones.\
    **Para pensar:** si compara tan poco, ¿por qué el método sigue siendo O(n²)?

## 11.5 Comparar los métodos

1. **El mejor y el peor caso.** Escribe `best_and_worst(sort, n)` / `BestAndWorst(sort, n)`.

    **Recibe:** uno de los métodos del capítulo y un tamaño n.\
    **Devuelve:** dos números: las comparaciones con la lista 0, 1, …, n − 1 ya ordenada, y con una lista de n elementos al revés.\
    **Ejemplo:** con n = 10, la inserción da 9 y 45; la selección, 45 y 45.\
    **Para comprobar:** pruébala con cada método y compara con la tabla 11.1.

2. **¿Quién mueve menos?** Escribe `fewest_moves(n, seed)` / `FewestMoves(n, seed)`.

    **Recibe:** un tamaño y una semilla para el generador de números aleatorios.\
    **Hace:** genera una lista aleatoria de n valores sin repetidos y la ordena con cada método, usando una copia para cada uno.\
    **Devuelve:** el nombre del método que hizo menos movimientos, con los nombres de la tabla de medición.\
    **Para pensar:** ¿te sorprende cuál gana? Compáralo con quién hace menos comparaciones.

## 11.6 Ordenar en tu lenguaje

1. **Por nota y por nombre.** Con estudiantes que tienen nombre y nota, escribe `by_grade_then_name(students)` / `ByGradeThenName(students)`.

    **Recibe:** una lista de estudiantes.\
    **Devuelve:** una lista nueva con las notas más altas primero y, con la misma nota, en orden alfabético.\
    **Ejemplo:** con Luis 85, Ana 90 y Beto 85 devuelve Ana, Beto, Luis.

2. **Por nota, respetando la llegada.** Escribe `by_grade_keeping_order(students)` / `ByGradeKeepingOrder(students)`.

    **Devuelve:** una lista nueva con las notas de mayor a menor y, con la misma nota, en el orden en que venían.\
    **Ejemplo:** con la misma lista devuelve Ana, Luis, Beto.\
    **Para pensar:** ¿qué propiedad del ordenamiento de tu lenguaje lo hace posible?

## 11.7 Desafíos del final del capítulo

1. **El estante de libros.** Ordenas un estante caminando frente a él. Si el libro que tienes delante va bien con el de su izquierda, das un paso a la derecha; si no, los cambias de lugar y das un paso a la izquierda. Escribe `gnome_sort(items)` / `GnomeSort(items)`, conocido como *gnome sort*.

    **Recibe:** una lista, que ordena en su lugar.\
    **Ejemplo:** \[3, 1, 2\] queda \[1, 2, 3\].\
    **Para pensar:** ¿a qué método de este capítulo se parece?

2. **Pares e impares.** Escribe `odd_even_sort(items)` / `OddEvenSort(items)`.

    **Recibe:** una lista, que ordena en su lugar.\
    **Regla:** compara e intercambia los pares de posiciones (1, 2), (3, 4)… y después (0, 1), (2, 3)…, y repite hasta que una vuelta no cambie nada.\
    **Para pensar:** las comparaciones de cada fase no dependen unas de otras, así que se podrían hacer en paralelo.

3. **Casilleros cambiados.** Cada mochila tiene un número distinto, pero quedaron en desorden. En cada movimiento intercambias dos mochilas cualesquiera, no necesariamente vecinas. Escribe `min_swaps_to_sort(items)` / `MinSwapsToSort(items)`.

    **Recibe:** una lista de enteros distintos.\
    **Devuelve:** el mínimo de intercambios para dejarla ordenada.\
    **Ejemplo:** \[4, 3, 2, 1\] devuelve 2; \[2, 3, 1\] también devuelve 2.\
    **Pista:** sigue a dónde tiene que ir cada mochila. Se forman ciclos, y un ciclo de k mochilas se arregla con k − 1 intercambios.
