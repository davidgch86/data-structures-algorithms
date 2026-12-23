# Capítulo 5: Divide y vencerás — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter05/solutions/`](../python/src/dsa/chapter05/solutions/)
- Código en C#: [`csharp/src/Chapter05/Solutions/`](../csharp/src/Chapter05/Solutions/)
- Preguntas sin código: [`chapter-05-answers.md`](chapter-05-answers.md)

## 5.1 Dividir, conquistar y combinar

1. **Menor y mayor por mitades.** Escribe `min_max(values)` / `MinMax(values)`, que encuentre a la vez el menor y el mayor dividiendo la lista en mitades, como `max_value` / `MaxValue`.

    **Recibe:** una lista de enteros.\
    **Devuelve:** el par (menor, mayor).\
    **Errores:** si la lista está vacía, lanza una excepción.\
    **Ejemplo:** para \[7, 2, 9, 4\] devuelve (2, 9).\
    **Pista:** combina las respuestas de las dos mitades: el menor de los dos menores y el mayor de los dos mayores.

2. **Sumar por mitades.** Escribe `sum_halves(values)` / `SumHalves(values)`, que sume una lista partiéndola en dos mitades.

    **Recibe:** una lista de enteros.\
    **Devuelve:** la suma; para una lista vacía, 0.\
    **Ejemplo:** para \[4, 8, 9\] devuelve 21.

## 5.2 La búsqueda binaria, ahora recursiva

1. **La primera copia.** Escribe `first_occurrence(values, target)` / `FirstOccurrence(values, target)`, una búsqueda binaria recursiva que encuentre la **primera** copia de un valor.

    **Recibe:** una lista ordenada que puede tener repetidos, y el valor buscado.\
    **Devuelve:** la posición de la primera copia, o −1 si no está.\
    **Ejemplo:** en \[1, 2, 2, 2, 3\], el 2 está primero en la posición 1; el 5 da −1.\
    **Pista:** cuando el del medio es igual, no te detengas: puede haber otra copia a la izquierda.

2. **Raíz cuadrada entera.** Escribe `integer_sqrt(n)` / `IntegerSqrt(n)`, que busque la raíz con búsqueda binaria entre 0 y n, sin usar la raíz de la biblioteca.

    **Recibe:** un entero n ≥ 0.\
    **Devuelve:** el mayor r tal que r × r ≤ n.\
    **Ejemplo:** para 17 devuelve 4; para 16, también 4.

## 5.3 La potencia rápida

1. **Potencia con residuo.** Escribe `power_mod(base, exponent, modulus)` / `PowerMod(baseValue, exponent, modulus)`, que calcule el residuo de bᵉ entre m con la potencia rápida, aplicando el residuo en cada paso para que los números nunca crezcan.

    **Recibe:** la base, el exponente (≥ 0) y el módulo.\
    **Devuelve:** bᵉ mod m.\
    **Ejemplo:** 3²⁰⁰ mod 7 da 2.\
    **Para comprobar:** compara tus resultados con `pow(base, exponent, modulus)` (Python) / `BigInteger.ModPow` (C#).

2. **Contar multiplicaciones.** Escribe `multiplications(exponent)` / `Multiplications(exponent)`, que diga cuántas multiplicaciones hace `fast_power` / `FastPower` para un exponente.

    **Recibe:** el exponente.\
    **Devuelve:** la cantidad de multiplicaciones.\
    **Ejemplo:** para 10 devuelve 6.\
    **Respuesta esperada:** cuántas son para 1024, y cómo se compara con las 1023 de multiplicar una por una.

## 5.4 Las torres de Hanói

1. **Contar los movimientos.** Escribe `hanoi_count(n)` / `HanoiCount(n)`, que calcule cuántos movimientos hacen falta usando la recurrencia M(n) = 2 M(n − 1) + 1, sin generar la lista.

    **Recibe:** la cantidad de discos.\
    **Devuelve:** la cantidad de movimientos.\
    **Ejemplo:** para 3 devuelve 7.\
    **Para pensar:** ¿cuántos años tardarías en mover 64 discos a un movimiento por segundo?

2. **¿Es una solución válida?** Escribe `is_valid_solution(n, moves)` / `IsValidSolution(n, moves)`, que revise una lista de movimientos simulando los postes con tres pilas.

    **Recibe:** la cantidad de discos y la lista de movimientos, cada uno un par (de, a) con los postes `"A"`, `"B"` y `"C"`.\
    **Devuelve:** `True` / `true` si ningún disco queda nunca sobre uno más pequeño y al final todos están en C.\
    **Ejemplo:** lo que devuelve `hanoi(2, "A", "C", "B")` / `Hanoi(2, "A", "C", "B")` es válido; mover dos veces de A a C, no.

## 5.5 El ordenamiento por mezcla

1. **Ordenar por una clave.** Escribe `merge_sort_by(values, key)` / `MergeSortBy(values, key)`, un merge sort que compare `key(value)` en lugar de los valores.

    **Recibe:** una lista y una función que da la clave de cada elemento.\
    **Devuelve:** una lista nueva, ordenada por clave. Los elementos con la misma clave conservan su orden original.\
    **Ejemplo:** `sol`, `luna`, `mar`, `cielo` ordenadas por largo dan `sol`, `mar`, `luna`, `cielo`: `sol` sigue antes que `mar`.

2. **Mezclar tres.** Escribe `merge_three(a, b, c)` / `MergeThree(a, b, c)`, que mezcle tres listas ordenadas usando `merge` / `Merge` dos veces.

    **Recibe:** tres listas ordenadas.\
    **Devuelve:** una sola lista ordenada con todos sus elementos.\
    **Ejemplo:** \[1, 4\], \[2, 5\] y \[3, 6\] dan \[1, 2, 3, 4, 5, 6\].

## 5.6 Cuando los subproblemas se repiten

1. **Fibonacci con memoria.** Escribe `fibonacci_memo(n)` / `FibonacciMemo(n)`, un Fibonacci recursivo que guarde cada resultado en un diccionario y lo reutilice.

    **Recibe:** n.\
    **Devuelve:** el n-ésimo número de Fibonacci.\
    **Ejemplo:** fib(90) = 2 880 067 194 370 816 120, y debe salir al instante.

2. **¿Cuántas veces se repite?** Escribe `repeated_subproblems(n)` / `RepeatedSubproblems(n)`, que cuente cuántas veces se llama la versión **sin** memoria con cada argumento.

    **Recibe:** n.\
    **Devuelve:** un diccionario que va de cada argumento a cuántas veces se llamó con él.\
    **Ejemplo:** para 5: el 5 y el 4 una vez, el 3 dos veces, el 2 tres, el 1 cinco y el 0 tres.\
    **Para pensar:** ¿qué secuencia forman esos conteos?

## 5.7 El teorema maestro, sin miedo

1. **Aplicar el teorema.** *(Sin código.)* Usa el teorema maestro para resolver: (a) T(n) = 4 T(n / 2) + n; (b) T(n) = 2 T(n / 2) + n²; (c) T(n) = T(n / 2) + n.

    **Respuesta esperada:** para cada una, los valores de a, b y d, cuál de los tres casos aplica y la O final.

2. **Partir en tercios.** *(Sin código.)* Un algoritmo parte el problema en tres tercios, resuelve los tres y combina en tiempo lineal.

    **Respuesta esperada:** su recurrencia y su costo en notación O.

Respuestas en el repositorio: `exercises/chapter-05-answers.md`.

## 5.8 El subarreglo de suma máxima

1. **¿Dónde está el mejor periodo?** Escribe `max_subarray_range(values)` / `MaxSubarrayRange(values)`, que además de la suma diga dónde empieza y dónde termina el mejor periodo.

    **Recibe:** una lista de enteros con al menos un valor.\
    **Devuelve:** (inicio, fin, suma), donde el periodo va desde la posición inicio hasta antes de fin, como un *slice*.\
    **Ejemplo:** para las ventas de esta sección devuelve (2, 6, 9): de la posición 2 a la 5, 6 − 2 + 4 + 1 = 9.\
    **Pista:** cada mitad y el cruce devuelven también sus límites; quédate con los del mejor.

Solución y pruebas en el repositorio: `solutions/section8.py` y `Solutions/Section8.cs`.

## 5.9 Desafíos del final del capítulo

1. **Karatsuba.** Escribe `karatsuba(x, y)` / `Karatsuba(x, y)`, que multiplique dos enteros con solo tres productos recursivos.

    **Recibe:** dos enteros no negativos.\
    **Devuelve:** su producto.\
    **Ejemplo:** 1234 por 5678 da 7 006 652.\
    **Pista:** parte cada número en mitad alta y baja (x = a · 10ᵐ + b, y = c · 10ᵐ + d) y calcula a · c, b · d y (a + b)(c + d). El término del medio, a · d + b · c, sale de restar los dos primeros al tercero.

2. **Contar inversiones.** Una inversión es un par de posiciones i < j con values\[i\] > values\[j\]. Escribe `count_inversions(values)` / `CountInversions(values)`, que las cuente en O(n log n) modificando `merge_sort` / `MergeSort`. Sirve, por ejemplo, para medir qué tan parecidos son dos rankings.

    **Recibe:** una lista de enteros.\
    **Devuelve:** la cantidad de inversiones.\
    **Ejemplo:** \[3, 1, 2\] tiene 2; \[4, 3, 2, 1\], 6.\
    **Pista:** cuando al mezclar pasa primero un elemento de la mitad derecha, salta por encima de todos los que quedan en la izquierda.

3. **Kadane.** Escribe `kadane(values)` / `Kadane(values)`, el subarreglo de suma máxima en O(n).

    **Recibe:** una lista de enteros con al menos un valor.\
    **Devuelve:** la mayor suma de un periodo no vacío.\
    **Ejemplo:** para las ventas de la sección 5.8 devuelve 9, igual que `max_subarray` / `MaxSubarray`.\
    **Pista:** recorre la lista una vez llevando la mejor suma que termina en la posición actual: o extiendes el periodo anterior, o empiezas uno nuevo.
