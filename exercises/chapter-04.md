# Capítulo 4: Algoritmos voraces y backtracking — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter04/solutions/`](../python/src/dsa/chapter04/solutions/)
- Código en C#: [`csharp/src/Chapter04/Solutions/`](../csharp/src/Chapter04/Solutions/)
- Preguntas sin código: [`chapter-04-answers.md`](chapter-04-answers.md)

## 4.1 La idea voraz: lo mejor en cada paso

1. **El vuelto, moneda por moneda.** `greedy_change` / `GreedyChange` devuelve las monedas una por una, pero al cajero le sirve más saber cuántas entregar de cada tipo. Escribe `change_breakdown(amount, coins)` / `ChangeBreakdown(amount, coins)`, que use la regla voraz y agrupe el resultado.

    **Recibe:** el monto y la lista de monedas, de la mayor a la menor.\
    **Devuelve:** un diccionario que va de cada moneda a cuántas se entregan. Las monedas que no se usan no aparecen.\
    **Ejemplo:** `change_breakdown(1385, COLONES)` / `ChangeBreakdown(1385, Greedy.Colones)` da dos monedas de ₡500, tres de ₡100 y una de ₡50, de ₡25 y de ₡10.

2. **Buscar la falla a mano.** *(Sin código.)* Con monedas de 1, 7 y 10, la regla voraz no siempre entrega la menor cantidad de monedas. Prueba los montos uno por uno desde 1 y compara cuántas monedas da la regla voraz con cuántas bastarían.

    **Respuesta esperada:** el monto más pequeño donde la regla voraz usa monedas de más, con las dos formas de pagarlo.\
    **Pista:** los montos menores que 7 solo se pagan con monedas de 1, así que ahí no puede fallar.

## 4.2 Cuándo funciona: escoger reuniones

1. **Primero las más cortas.** Una regla voraz tentadora para escoger reuniones es tomar primero las más cortas. Escribe `select_shortest_first(meetings)` / `SelectShortestFirst(meetings)`, que recorra las reuniones de la más corta a la más larga y tome cada una que no choque con las ya escogidas. Después busca, con lápiz y papel, tres reuniones donde esta regla escoja menos que `select_meetings` / `SelectMeetings`.

    **Recibe:** una lista de reuniones (`Meeting`).\
    **Devuelve:** la lista de reuniones escogidas.\
    **Ejemplo:** con las cinco reuniones de esta sección escoge `standup`, `review` y `lunch`, igual que `select_meetings`. Tu contraejemplo debe dar un resultado distinto.\
    **Pista:** una reunión corta que se monta sobre dos largas que no chocan entre sí.

2. **¿Cuántos salones hacen falta?** Ahora todas las reuniones tienen que ocurrir, y dos reuniones que se cruzan necesitan salones distintos. Escribe `min_rooms(meetings)` / `MinRooms(meetings)`.

    **Recibe:** una lista de reuniones.\
    **Devuelve:** la menor cantidad de salones con la que caben todas.\
    **Ejemplo:** con las cinco reuniones de esta sección devuelve 2.\
    **Pista:** recorre las reuniones por hora de inicio y guarda, en una cola de prioridad (`heapq` / `PriorityQueue`), la hora en que se desocupa cada salón. Si el que se desocupa primero ya está libre, reutilízalo; si no, abre otro.

## 4.3 La mochila fraccionaria

1. **El plan de carga.** `fractional_knapsack` / `FractionalKnapsack` solo dice el valor total. Escribe `fractional_plan(items, capacity)` / `FractionalPlan(items, capacity)`, que diga además qué se lleva de cada herramienta.

    **Recibe:** la lista de herramientas (`Item`) y la capacidad de la mochila.\
    **Devuelve:** una lista de pares (nombre, fracción), en el orden en que se cargan. La fracción va de 0 a 1; las herramientas que no entran no aparecen.\
    **Ejemplo:** con las tres herramientas de esta sección y capacidad 40, se lleva todo el taladro (1), toda la sierra (1) y 0,68 de la caja de herramientas.

Solución y pruebas en el repositorio: `solutions/section3.py` y `Solutions/Section3.cs`.

## 4.4 Backtracking: probar, explorar y deshacer

1. **¿Cuándo falla la regla voraz?** Con monedas de 4, 3 y 1, la regla voraz paga 6 con tres monedas (4 + 1 + 1), pero bastan dos (3 + 3). Escribe `first_greedy_failure(coins, limit)` / `FirstGreedyFailure(coins, limit)`, que encuentre el primer monto donde pasa eso.

    **Recibe:** la lista de monedas, de la mayor a la menor, y el monto más alto que se va a revisar.\
    **Devuelve:** el primer monto entre 1 y `limit` donde la regla voraz usa más monedas que la mejor forma, o `None` / `null` si no hay ninguno.\
    **Ejemplo:** con \[4, 3, 1\] y límite 20 devuelve 6; con \[1, 7, 10\], 14; con monedas de 25, 10, 5 y 1 y límite 100, `None` / `null`.\
    **Pista:** recorre los montos desde 1 y compara la cantidad de monedas de `greedy_change` / `GreedyChange` con la de `min_coins` / `MinCoins`.

2. **Tarjetas de regalo.** Tienes varias tarjetas de regalo que no se pueden usar a medias, y quieres pagar un monto exacto. Cada tarjeta se usa una vez como máximo. Escribe `subset_sum(numbers, target)` / `SubsetSum(numbers, target)` con backtracking.

    **Recibe:** la lista con el saldo de cada tarjeta y el monto que hay que pagar.\
    **Devuelve:** una lista con las tarjetas que suman justo ese monto, o `None` / `null` si no hay forma.\
    **Ejemplo:** con 14, 6, 21, 9 y 11, para 26 devuelve \[6, 9, 11\]; para 28, `None` / `null`.\
    **Pista:** con cada tarjeta hay dos ramas, usarla o no. Si lo que falta por pagar llega a 0, terminaste; si se vuelve negativo o se acaban las tarjetas, esa rama no sirve.

## 4.5 La mochila 0/1 con backtracking

1. **¿Cuánto ahorra la poda?** Escribe `knapsack_nodes(items, capacity, prune)` / `KnapsackNodes(items, capacity, prune)`: la misma búsqueda de esta sección, pero en lugar de la mejor carga devuelve cuántas llamadas hizo. El parámetro `prune` enciende o apaga la poda con la mochila fraccionaria.

    **Recibe:** la lista de herramientas, la capacidad y si se poda o no.\
    **Devuelve:** la cantidad de llamadas recursivas.\
    **Ejemplo:** con las tres herramientas de la sección y capacidad 40, son 14 llamadas sin poda y 12 con poda. Pruébala después con diez herramientas inventadas: la diferencia crece mucho.\
    **Pista:** usa un contador que aumente al entrar a cada llamada.

Solución y pruebas en el repositorio: `solutions/section5.py` y `Solutions/Section5.cs`.

## 4.6 Las n reinas

1. **Todas las soluciones.** `n_queens` / `NQueens` se detiene en la primera solución. Escribe `count_n_queens(n)` / `CountNQueens(n)`, que las cuente todas.

    **Recibe:** el tamaño del tablero, n.\
    **Devuelve:** cuántas formas hay de poner n reinas sin que se ataquen.\
    **Ejemplo:** para 4 reinas hay 2; para 8, 92.\
    **Pista:** guarda las columnas y las diagonales ocupadas en conjuntos, para que revisar una casilla cueste O(1). En una diagonal, `row - col` es constante; en la otra, `row + col`.

2. **Dibujar el tablero.** Escribe `board_to_text(columns)` / `BoardToText(columns)`, que dibuje una solución como en la figura 4.2.

    **Recibe:** la lista de columnas, como la devuelve `n_queens` / `NQueens`: en la posición `row` está la columna de la reina de esa fila.\
    **Devuelve:** un texto con una línea por fila, una `Q` donde hay reina y un `.` en las demás casillas, separadas por espacios.\
    **Ejemplo:** para \[1, 3, 0, 2\], la primera línea es `. Q . .` y la última, `. . Q .`.

## 4.8 Desafíos del final del capítulo

1. **Sudoku.** Escribe `solve_sudoku(grid)` / `SolveSudoku(grid)`, que complete un sudoku con backtracking.

    **Recibe:** una cuadrícula de 9 × 9, donde 0 es una casilla vacía. La función la llena en el mismo lugar.\
    **Devuelve:** `True` / `true` si encontró una solución, o `False` / `false` si el sudoku no tiene.\
    **Pista:** busca la primera casilla vacía y prueba los dígitos del 1 al 9 que no se repitan en su fila, su columna ni su recuadro de 3 × 3. Si ninguno sirve, vuelve a dejarla en 0 y retrocede.

2. **Laberinto.** Escribe `solve_maze(maze)` / `SolveMaze(maze)`, que encuentre un camino de `S` a `E` moviéndose solo hacia arriba, abajo, la izquierda o la derecha.

    **Recibe:** el laberinto como una lista de líneas de texto, donde `#` es una pared y `.` un pasillo.\
    **Devuelve:** la lista de casillas (fila, columna) del camino, de `S` a `E`, o `None` / `null` si no hay salida.\
    **Ejemplo:** para `S.#`, `..#` y `#.E` devuelve (0, 0), (0, 1), (1, 1), (2, 1) y (2, 2).\
    **Pista:** marca las casillas visitadas para no dar vueltas en círculo, y quita del camino la casilla de la que te devuelves.

3. **Monedas y billetes de Costa Rica.** *(Sin código nuevo.)* Usa `first_greedy_failure` / `FirstGreedyFailure` para averiguar si el sistema de monedas y billetes de Costa Rica, de ₡5 a ₡50 000, es canónico.

    **Respuesta esperada:** si es canónico o no y, si no lo es, el primer monto donde falla.\
    **Pista:** con montos grandes, `min_coins` / `MinCoins` tarda mucho. Empieza con un límite pequeño; en el capítulo 6 vas a ver cómo hacerlo rápido.
