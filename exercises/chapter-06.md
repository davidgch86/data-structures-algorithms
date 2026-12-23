# Capítulo 6: Programación dinámica — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter06/solutions/`](../python/src/dsa/chapter06/solutions/)
- Código en C#: [`csharp/src/Chapter06/Solutions/`](../csharp/src/Chapter06/Solutions/)

## 6.1 Recordar en lugar de recalcular: la memoización

1. **La rana y las piedras.** Una rana cruza un río saltando de piedra en piedra. En cada salto avanza una piedra o dos. Escribe `climb_stairs(n)` / `ClimbStairs(n)` con memoización.

    **Recibe:** el número de la piedra a la que quiere llegar.\
    **Devuelve:** de cuántas maneras distintas puede llegar.\
    **Ejemplo:** a la piedra 1 llega de una sola manera; a la 5, de 8.\
    **Pista:** piensa desde dónde pudo dar el último salto.

2. **Tribonacci.** Escribe `tribonacci(n)` / `Tribonacci(n)` con memoización. Es como Fibonacci, pero cada valor es la suma de los **tres** anteriores: 0, 0, 1, 1, 2, 4, 7, 13…

    **Recibe:** la posición n, contando desde 0.\
    **Devuelve:** el valor en esa posición.\
    **Ejemplo:** tribonacci(7) = 13.

## 6.2 Llenar una tabla: la tabulación

1. **La rana, con tabla.** Escribe `climb_stairs_table(n)` / `ClimbStairsTable(n)`: el problema de la rana otra vez, ahora llenando una tabla de abajo hacia arriba, sin recursión.

    **Recibe y devuelve:** lo mismo que `climb_stairs` / `ClimbStairs`.\
    **Ejemplo:** para 5 devuelve 8.

2. **Puestos de café.** Vas a poner puestos de café en una calle y conoces la ganancia esperada de cada cuadra, pero el permiso prohíbe poner puestos en dos cuadras seguidas. Escribe `max_non_adjacent_sum(values)` / `MaxNonAdjacentSum(values)`.

    **Recibe:** la ganancia de cada cuadra, en orden; todas son 0 o más.\
    **Devuelve:** la mayor ganancia total posible.\
    **Ejemplo:** para \[4, 10, 3, 1, 8\] devuelve 18 (10 + 8).\
    **Pista:** en cada cuadra, o pones puesto y sumas lo mejor de dos cuadras atrás, o no pones y te quedas con lo mejor de la anterior. Alcanza con dos variables, como en `fibonacci_two_values` / `FibonacciTwoValues`.

## 6.3 La receta de cuatro pasos: el vuelto, otra vez

1. **¿De cuántas formas se paga?** Una máquina de café acepta varias monedas. Escribe `coin_ways(amount, coins)` / `CoinWays(amount, coins)`.

    **Recibe:** el monto y la lista de monedas.\
    **Devuelve:** cuántas combinaciones distintas de monedas pagan justo el monto, sin que importe el orden en que se meten.\
    **Ejemplo:** para pagar 100 con monedas de 10, 25 y 50 hay 6 combinaciones.\
    **Pista:** recorre las monedas en el ciclo de afuera y los montos en el de adentro; así no cuentas 25 + 50 y 50 + 25 como dos combinaciones.

2. **Las monedas, no solo cuántas.** Escribe `min_coins_list(amount, coins)` / `MinCoinsList(amount, coins)`.

    **Recibe:** el monto y la lista de monedas.\
    **Devuelve:** una lista con las monedas de la mejor forma de pagar, o `None` / `null` si no se puede.\
    **Ejemplo:** 6 con monedas de 4, 3 y 1 da \[3, 3\]; 7 con monedas de 2 y 4, `None` / `null`.\
    **Pista:** guarda en otra tabla qué moneda usaste por última vez para cada monto, y reconstruye desde el final.

## 6.4 Caminos en una cuadrícula

1. **Calles cerradas.** El mensajero del capítulo 3 encontró calles cerradas. Escribe `grid_paths_blocked(grid)` / `GridPathsBlocked(grid)`, que cuente sus rutas avanzando solo hacia la derecha o hacia abajo.

    **Recibe:** la cuadrícula, donde 0 es una esquina libre y 1 una por la que no se puede pasar.\
    **Devuelve:** cuántas rutas van de la esquina superior izquierda a la inferior derecha.\
    **Ejemplo:** en una cuadrícula de 3 × 3 con la esquina del centro cerrada hay 2 rutas.

2. **El peaje más barato.** Ahora cada esquina cobra un peaje. Escribe `min_path_sum(grid)` / `MinPathSum(grid)`.

    **Recibe:** la cuadrícula con el peaje de cada esquina.\
    **Devuelve:** el total más bajo que puede pagar el mensajero para cruzarla, contando la esquina de salida y la de llegada.\
    **Ejemplo:** con las filas \[1, 3, 1\], \[1, 5, 1\] y \[4, 2, 1\] devuelve 7.

## 6.5 La mochila 0/1, ahora exacta

1. **Una sola fila.** Escribe `knapsack_one_row(weights, values, capacity)` / `KnapsackOneRow(weights, values, capacity)`, que calcule el mejor valor de la mochila 0/1 guardando una sola fila de la tabla.

    **Recibe:** la lista de pesos (enteros), la de valores y la capacidad.\
    **Devuelve:** el mejor valor posible.\
    **Ejemplo:** con las herramientas de esta sección (pesos 8, 15 y 25; valores 56, 90 y 125) y capacidad 40 devuelve 215, igual que `knapsack` / `Knapsack`.\
    **Pista:** recorre la capacidad de mayor a menor, para no usar la misma herramienta dos veces.

2. **Herramientas sin límite.** Escribe `unbounded_knapsack(weights, values, capacity)` / `UnboundedKnapsack(weights, values, capacity)`: la misma mochila, pero cada herramienta se puede llevar todas las veces que quieras.

    **Recibe y devuelve:** lo mismo que el ejercicio anterior.\
    **Ejemplo:** con las mismas herramientas y capacidad 40 devuelve 280: cinco taladros.

## 6.6 La subsecuencia común más larga

1. **Solo el largo, con dos filas.** Escribe `lcs_length(a, b)` / `LcsLength(a, b)`, que calcule el largo de la subsecuencia común más larga guardando solo dos filas de la tabla.

    **Recibe:** dos textos.\
    **Devuelve:** el largo de la subsecuencia común más larga.\
    **Ejemplo:** para `GATTACA` y `TACCAGA` devuelve 4.

2. **Letras seguidas.** Escribe `longest_common_substring(a, b)` / `LongestCommonSubstring(a, b)`: ahora las letras tienen que estar **seguidas** en los dos textos.

    **Recibe:** dos textos.\
    **Devuelve:** el tramo más largo que aparece en los dos.\
    **Ejemplo:** para `CARPINTERO` y `PINTORESCO` devuelve `PINT`.\
    **Para pensar:** ¿qué cambia en la recurrencia cuando las letras no coinciden?

## 6.7 La secuencia de serpiente

1. **La serpiente, de arriba hacia abajo.** Escribe `longest_snake_length(grid)` / `LongestSnakeLength(grid)`, con una función recursiva y memoización que calcule la serpiente más larga que **empieza** en cada casilla.

    **Recibe:** la matriz de números.\
    **Devuelve:** el largo de la serpiente más larga, contando sus casillas.\
    **Ejemplo:** para la matriz de esta sección devuelve 8, el mismo largo que encuentra la versión con tabla.

Solución y pruebas en el repositorio: `solutions/section7.py` y `Solutions/Section7.cs`.

## 6.9 Desafíos del final del capítulo

1. **¿Qué quisiste escribir?** Un teclado de teléfono sugiere la palabra que está a menos correcciones de la que escribiste. Escribe `edit_distance(a, b)` / `EditDistance(a, b)`.

    **Recibe:** dos textos.\
    **Devuelve:** el mínimo de correcciones para pasar de a a b, donde cada corrección agrega, quita o cambia una letra.\
    **Ejemplo:** de `casa` a `calle` son 3.\
    **Pista:** si las últimas letras coinciden, no cuestan nada; si no, prueba las tres correcciones y quédate con la más barata.

2. **La mejor racha con pausas.** Una corredora anota sus kilómetros de cada día y quiere elegir la mayor cantidad de días, en orden y sin que tengan que ser seguidos, de modo que cada día elegido supere al anterior. Escribe `longest_increasing_subsequence(values)` / `LongestIncreasingSubsequence(values)`.

    **Recibe:** la lista de kilómetros.\
    **Devuelve:** cuántos días tiene la mejor selección.\
    **Ejemplo:** para \[7, 2, 8, 4, 5, 1, 9, 6\] devuelve 4 (2, 4, 5, 9).\
    **Pista:** para cada día, calcula la racha más larga que **termina** en él.

3. **Monedas canónicas, en serio.** Escribe `first_greedy_failure_dp(coins, limit)` / `FirstGreedyFailureDp(coins, limit)`: la versión con programación dinámica del ejercicio del capítulo 4.

    **Recibe y devuelve:** lo mismo que `first_greedy_failure` / `FirstGreedyFailure`.\
    **Ejemplo:** con \[1, 7, 10\] y límite 100 devuelve 14.\
    **Respuesta esperada:** si el sistema de monedas y billetes de Costa Rica es canónico hasta ₡100 000.
