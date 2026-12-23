# Capítulo 2: respuestas de las preguntas de análisis

Las soluciones con código están en `python/src/dsa/chapter02/solutions/` y `csharp/src/Chapter02/Solutions/`, con sus pruebas. Aquí están las respuestas de las preguntas que no llevan código.

## 2.3, pregunta 2

`digit_loop_steps(n)` es igual a la cantidad de dígitos de n (y 0 para n = 0). Cada vuelta quita un dígito. Como la cantidad de dígitos de n es aproximadamente log₁₀ n, el ciclo es O(log n).

## 2.5 La notación O

**1.** 7n + 20 es O(n). 3n² + 5n + 1 es O(n²). 100 es O(1). n + n log n es O(n log n). 2ⁿ + n¹⁰ es O(2ⁿ): para n pequeño n¹⁰ es mayor, pero a partir de n = 59 la exponencial lo supera para siempre. n(n + 1) / 2 es O(n²).

**2.** Para n ≥ 1 se cumple 3n ≤ 3n², así que 2n² + 3n ≤ 2n² + 3n² = 5n². Con c = 5 y n₀ = 1 se cumple la definición. `find_n0(lambda n: 2*n*n + 3*n, lambda n: n*n, 5)` devuelve 1. Con c = 3 también funciona, a partir de n₀ = 3.

**3.** (a) Verdadero: n² es un techo para n, aunque no el más ajustado. (b) Falso: n² / (n log n) = n / log n crece sin límite, así que ninguna constante alcanza. (c) Verdadero: 1000 no depende de n; basta c = 1000. (d) Verdadero: log n crece más despacio que n.

## 2.6, pregunta 1

`doubling_steps(target)` es ⌈log₂ target⌉: duplicar desde 1 hasta pasar un número es lo mismo que partir ese número a la mitad hasta llegar a 1, pero al revés. Para pasar de un millón hay que duplicar 20 veces (2²⁰ = 1 048 576).

## 2.6, pregunta 2

Cada elemento nuevo duplica la cantidad de subconjuntos: los que ya había (sin el elemento) más una copia de cada uno con el elemento. Empezando con 1 (el vacío) y duplicando n veces, quedan 2ⁿ.

## 2.6, pregunta 3

1, log n, √n, n, n log n, n², n³, 2ⁿ, n!.

## 2.8, pregunta 1

(a) O(n). (b) O(1): siempre son 100 vueltas, sin importar n. (c) O(n²). (d) O(log n): i se duplica en cada vuelta. (e) O(n log n): n vueltas, cada una con una búsqueda binaria O(log n). (f) O(n): O(n) + O(n) = O(2n) = O(n).

## Desafío 3

(a) Busca dos elementos de una lista ordenada que sumen `target`, moviendo un índice desde cada extremo hacia el centro. (b) En el peor caso no hay tal pareja: cada vuelta hace una suma, una o dos comparaciones y mueve un índice, y hay a lo sumo n − 1 vueltas, porque los índices se acercan una posición por vuelta. Son unas 4n operaciones básicas. (c) O(n). (d) Con `doubling_ratios(lambda d: has_pair_with_sum(d, -1), 100_000, 4)` las razones se acercan a 2.
