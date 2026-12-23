# Capítulo 2: Qué es un algoritmo y cómo medirlo — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter02/solutions/`](../python/src/dsa/chapter02/solutions/)
- Código en C#: [`csharp/src/Chapter02/Solutions/`](../csharp/src/Chapter02/Solutions/)
- Preguntas de análisis (sin código): [`chapter-02-answers.md`](chapter-02-answers.md)

## 2.1 Qué es un algoritmo

1. **El menor y el mayor.** Escribe `find_min_max(values)` / `FindMinMax(values)`, que encuentre los dos extremos de una lista recorriéndola una sola vez.

    **Recibe:** una lista de enteros con al menos un valor.\
    **Devuelve:** un par (menor, mayor).\
    **Ejemplo:** para \[7, 2, 9, 4\] devuelve (2, 9).

2. **El segundo mayor.** Escribe `second_largest(values)` / `SecondLargest(values)`, que encuentre el segundo valor más grande sin ordenar la lista.

    **Recibe:** una lista de enteros.\
    **Devuelve:** el segundo valor distinto más grande.\
    **Errores:** si no hay al menos dos valores distintos, lanza una excepción.\
    **Ejemplo:** para \[9, 9, 4\] devuelve 4, porque el 9 repetido cuenta una sola vez; para \[5, 5\] lanza una excepción.\
    **Pista:** recorre la lista una vez recordando dos valores, el mayor y el segundo.

## 2.2 El cronómetro: útil, pero no basta

1. **Medir la búsqueda lineal.** Escribe `measure_linear_search(sizes)` / `MeasureLinearSearch(sizes)`, que mida con `time_it` / `TimeIt` la búsqueda lineal en su peor caso: buscar un valor que no está.

    **Recibe:** una lista de tamaños.\
    **Devuelve:** una lista de pares (tamaño, segundos), uno por tamaño.\
    **Para probar:** usa 10 000, 100 000 y 1 000 000.\
    **Respuesta esperada:** si al multiplicar el tamaño por 10 el tiempo también se multiplica, más o menos, por 10. Tus segundos van a ser distintos a los de otra computadora; lo que importa es la razón.

Solución y pruebas en el repositorio: `solutions/section2.py` y `Solutions/Section2.cs`.

## 2.3 Contar pasos en lugar de segundos

1. **Contar las comparaciones de pares.** Escribe `count_pair_checks(n)` / `CountPairChecks(n)`, que ejecute dos ciclos anidados como los de `has_duplicates` / `HasDuplicates` y cuente cuántas veces se ejecuta el ciclo de adentro. Escribe también `pair_checks_formula(n)` / `PairChecksFormula(n)`, que calcule lo mismo con la fórmula n(n − 1) / 2.

    **Reciben:** el tamaño n.\
    **Devuelven:** la cantidad de comparaciones: una contándolas, la otra con la fórmula.\
    **Ejemplo:** para 5, las dos devuelven 10.\
    **Para comprobar:** que den lo mismo para todos los n de 0 a 100.

2. **¿Cuántas vueltas da?** Escribe `digit_loop_steps(n)` / `DigitLoopSteps(n)`, que cuente cuántas veces se repite el ciclo `while n > 0: n //= 10` / `while (n > 0) n /= 10;`.

    **Recibe:** un entero no negativo.\
    **Devuelve:** la cantidad de vueltas.\
    **Ejemplo:** para 4096 devuelve 4; para 0, 0.\
    **Para pensar:** ¿qué relación tiene el resultado con la cantidad de dígitos de n?

## 2.5 La notación O grande

1. **Simplificar.** *(Sin código.)* Escribe la O de cada expresión: 7n + 20; 3n² + 5n + 1; 100; n + n log n; 2ⁿ + n¹⁰; n(n + 1) / 2.

    **Respuesta esperada:** una O por expresión, quitando las constantes y quedándote solo con el término que más crece.

2. **Con la definición.** Demuestra que 2n² + 3n es O(n²) encontrando una constante c y un n₀ que cumplan la definición. Después comprueba tu respuesta con `find_n0(f, g, c)` / `FindN0(f, g, c)`.

    **Respuesta esperada:** los valores de c y n₀, y por qué 2n² + 3n ≤ c · n² para todo n desde n₀.\
    **La función recibe:** f, g y c; **devuelve:** el menor n₀ a partir del cual f(n) ≤ c · g(n), o `None` / `null` si no lo encuentra.\
    **Ejemplo:** con c = 3, `find_n0` / `FindN0` devuelve 3.

3. **¿Verdadero o falso?** *(Sin código.)* (a) n es O(n²). (b) n² es O(n log n). (c) 1000 es O(1). (d) log n es O(n).

    **Respuesta esperada:** verdadero o falso en cada caso, con una frase que lo explique.

## 2.6 Un mapa de las velocidades de crecimiento

1. **Duplicar hasta llegar.** Escribe `doubling_steps(target)` / `DoublingSteps(target)`, que cuente cuántas veces hay que duplicar el número 1 para llegar a `target` o pasarlo.

    **Recibe:** un entero positivo.\
    **Devuelve:** la cantidad de duplicaciones.\
    **Ejemplo:** para 1000 devuelve 10, porque 2¹⁰ = 1024.\
    **Para pensar:** ¿qué relación tiene con `halving_steps` / `HalvingSteps`? ¿Cuántas veces hay que duplicar para pasar de un millón?

2. **Todos los subconjuntos.** Escribe `all_subsets(items)` / `AllSubsets(items)`.

    **Recibe:** una lista.\
    **Devuelve:** una lista con todos sus subconjuntos, cada uno como lista, empezando por el vacío.\
    **Ejemplo:** para \[1, 2, 3\] devuelve 8 subconjuntos: \[\], \[1\], \[2\], \[1, 2\], \[3\], \[1, 3\], \[2, 3\] y \[1, 2, 3\].\
    **Pista:** empieza con una lista que solo tiene el subconjunto vacío. Por cada elemento nuevo, copia todos los subconjuntos que ya tienes y agrégale el elemento a cada copia.\
    **Para pensar:** ¿por qué el resultado tiene 2ⁿ subconjuntos?

3. **Ordenar velocidades.** *(Sin código.)* Ordena de menor a mayor crecimiento: n², log n, 2ⁿ, 1, n!, n log n, n, n³, √n.

    **Respuesta esperada:** la lista ordenada.\
    **Pista:** compáralas con un n grande, como un millón, o ubícalas en la figura de esta sección.

## 2.8 Cómo analizar código: una receta

1. **La O de cada fragmento.** *(Sin código.)* Calcula la O de estos fragmentos, donde n es el tamaño de los datos:

    (a) un ciclo de 0 a n que hace `total += i`;\
    (b) un ciclo de 0 a 100 que no depende de n;\
    (c) dos ciclos anidados, cada uno de 0 a n;\
    (d) un ciclo que hace `i *= 2` mientras `i < n`, empezando en 1;\
    (e) un ciclo de 0 a n que dentro llama a `binary_search` / `BinarySearch` sobre una lista de n elementos;\
    (f) un ciclo de 0 a n seguido de otro ciclo de 0 a n.

    **Respuesta esperada:** una O por fragmento, con la receta de esta sección.

2. **Lista contra conjunto.** Escribe las dos versiones de `common_elements` / `CommonElements` de esta sección, una con lista y otra con conjunto, y mídelas con `time_it` / `TimeIt`.

    **Reciben:** dos listas de enteros.\
    **Devuelven:** la lista de elementos de la primera que también están en la segunda.\
    **Ejemplo:** con \[1, 2, 3, 4\] y \[3, 4, 5\] devuelven \[3, 4\].\
    **Respuesta esperada:** con listas de 10 000 elementos, cuántas veces más rápida es la versión con conjunto.

3. **Dos que sumen.** Escribe `has_pair_with_sum(sorted_items, target)` / `HasPairWithSum(sortedItems, target)`. La solución obvia, con dos ciclos, es O(n²); la tuya debe ser O(n).

    **Recibe:** una lista **ordenada** de enteros y un valor objetivo.\
    **Devuelve:** `True` / `true` si hay dos elementos, en posiciones distintas, que sumen el objetivo.\
    **Ejemplo:** con \[1, 3, 5, 8, 11\], para 13 devuelve `True` / `true` (5 + 8) y para 10, `False` / `false`.\
    **Pista:** pon un dedo en cada extremo de la lista. Si la suma se pasa, mueve el de la derecha; si se queda corta, el de la izquierda.

## 2.9 Medir para confirmar: la prueba del doble

1. **La prueba del doble en acción.** Escribe `compare_duplicate_checks(start, rounds)` / `CompareDuplicateChecks(start, rounds)`, que use `doubling_ratios` / `DoublingRatios` con `has_duplicates` / `HasDuplicates` y con `has_duplicates_fast` / `HasDuplicatesFast`.

    **Recibe:** el tamaño inicial y cuántas veces duplicarlo.\
    **Devuelve:** un diccionario que va del nombre de cada función a su lista de razones T(2n) / T(n).\
    **Respuesta esperada:** si las razones se acercan a 4 en la versión O(n²) y a 2 en la O(n).\
    **Para pensar:** prueba también con la función de ordenar de tu lenguaje. ¿Qué razón esperas para O(n log n)?

Solución en el repositorio: `solutions/section9.py` y `Solutions/Section9.cs`.

## 2.10 Desafíos del final del capítulo

1. **Tabla de tiempos.** Escribe `timing_table(algorithms, sizes)` / `TimingTable(algorithms, sizes)`, que mida varios algoritmos con varios tamaños.

    **Recibe:** un diccionario que va del nombre de cada algoritmo a la función, y una lista de al menos cinco tamaños.\
    **Devuelve:** una lista con una fila por tamaño. Cada fila es un diccionario con el tamaño, en la clave `"n"`, y los segundos de cada algoritmo, bajo su nombre.\
    **Después:** imprímela con columnas alineadas y, si te animas, grafícala.

2. **¿Cuándo gana el lineal?** Un algoritmo hace 100n pasos y otro n². Escribe `crossover(f, g)` / `Crossover(f, g)`, que encuentre a partir de qué n una función supera a la otra para siempre.

    **Recibe:** dos funciones de n, f y g.\
    **Devuelve:** el menor n a partir del cual f(n) > g(n) y se mantiene así.\
    **Respuesta esperada:** desde qué n el cuadrático hace más pasos que el lineal, y desde qué n 2ⁿ supera a n³.\
    **Pista:** recorre n desde 1 y recuerda el último n donde f no superaba a g.

3. **El análisis completo.** Toma `has_pair_with_sum` / `HasPairWithSum` y haz lo que haría un buen ingeniero.

    **Respuesta esperada:** (a) una frase que diga qué hace; (b) cuántas operaciones básicas hace en el peor caso; (c) su O, y (d) la prueba del doble que la confirma.
