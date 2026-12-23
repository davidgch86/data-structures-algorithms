# Capítulo 15: Grafos — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter15/solutions/`](../python/src/dsa/chapter15/solutions/)
- Código en C#: [`csharp/src/Chapter15/Solutions/`](../csharp/src/Chapter15/Solutions/)

## 15.1 Qué es un grafo y cómo se guarda

1. **¿Cuántas llegan?** Escribe `in_degrees(graph)` / `InDegrees(graph)`.

    **Recibe:** un grafo dirigido.\
    **Devuelve:** un diccionario con cada vértice y cuántas aristas llegan a él. Los vértices a los que no llega ninguna aparecen con 0.\
    **Ejemplo:** con las aristas A→B, A→C, B→C y C→D devuelve A: 0, B: 1, C: 2 y D: 1.

2. **Todo al revés.** Escribe `reverse(graph)` / `Reverse(graph)`.

    **Recibe:** un grafo dirigido, que no cambia.\
    **Devuelve:** un grafo nuevo con los mismos vértices y todas las aristas apuntando al revés, con sus pesos.\
    **Ejemplo:** con el grafo del ejercicio anterior, los vecinos de C en el grafo invertido son A y B.

## 15.2 Recorridos: en profundidad y en anchura

1. **Contar pedazos.** Escribe `count_components(graph)` / `CountComponents(graph)`.

    **Recibe:** un grafo no dirigido.\
    **Devuelve:** cuántos pedazos tiene: grupos de vértices conectados entre sí, pero no con los demás.\
    **Ejemplo:** con las aristas 1–2, 2–3 y 4–5, más el vértice 6 suelto, devuelve 3.\
    **Pista:** lanza un recorrido desde cada vértice que todavía no hayas visitado.

2. **¿Hay un ciclo?** Escribe `has_cycle(graph)` / `HasCycle(graph)`.

    **Recibe:** un grafo no dirigido.\
    **Devuelve:** `True` / `true` si tiene un ciclo.\
    **Ejemplo:** el grafo del ejercicio anterior no tiene; si se agrega la arista 3–1, sí.\
    **Pista:** durante el recorrido, si encuentras un vecino ya visitado que no es el vértice del que vienes, hay un ciclo.

## 15.3 Aplicaciones de los recorridos

1. **¿En qué orden llevo los cursos?** Escribe `topological_sort(graph)` / `TopologicalSort(graph)` con el algoritmo de Kahn.

    **Recibe:** un grafo dirigido, donde una arista de A a B significa «A va antes que B».\
    **Devuelve:** una lista con todos los vértices en un orden que respeta todas las aristas.\
    **Errores:** si el grafo tiene un ciclo, lanza una excepción.\
    **Ejemplo:** con Programación I → Programación II → Estructuras de datos → Algoritmos, y Matemática discreta → Estructuras de datos, devuelve Programación I, Matemática discreta, Programación II, Estructuras de datos, Algoritmos.\
    **Para probar:** usa algunos cursos de tu carrera y sus requisitos.

2. **¿Dos colores alcanzan?** Escribe `is_bipartite(graph)` / `IsBipartite(graph)`.

    **Recibe:** un grafo no dirigido.\
    **Devuelve:** `True` / `true` si sus vértices se pueden pintar con dos colores de modo que ninguna arista una dos del mismo color.\
    **Ejemplo:** un ciclo de cuatro vértices sí; un triángulo, no.\
    **Pista:** recorre en anchura y pinta a cada vecino del color contrario.

## 15.4 El camino más corto: Dijkstra

1. **Dijkstra con matriz.** Escribe `dijkstra_matrix(matrix, source)` / `DijkstraMatrix(matrix, source)`, la versión clásica que busca al más cercano recorriendo todos los vértices.

    **Recibe:** una matriz de adyacencia, donde 0 significa que no hay arista, y el vértice de salida.\
    **Devuelve:** la lista de distancias más cortas desde la salida; infinito si un vértice no se alcanza.\
    **Ejemplo:** con las aristas 0→1 de peso 4, 0→2 de peso 7 y 1→2 de peso 1, desde 0 devuelve \[0, 4, 5\].\
    **Para pensar:** ¿cuánto cuesta? ¿Cuándo conviene más que la versión con cola de prioridad?

2. **Con pesos negativos.** Dijkstra no sirve con pesos negativos; el del libro los rechaza con una excepción. Escribe `bellman_ford(n, edges, source)` / `BellmanFord(n, edges, source)`.

    **Recibe:** la cantidad de vértices, numerados desde 0, una lista de aristas (origen, destino, peso) y el vértice de salida.\
    **Devuelve:** la lista de distancias más cortas.\
    **Errores:** si hay un ciclo de peso negativo, lanza una excepción.\
    **Ejemplo:** con 0→1 de peso 4, 0→2 de peso 2 y 2→1 de peso −3, desde 0 devuelve \[0, −1, 2\].\
    **Pista:** relaja todas las aristas n − 1 veces. Si después todavía se puede mejorar alguna distancia, hay un ciclo negativo.

## 15.5 Árbol de expansión mínima: Kruskal y Prim

1. **Agrupar ciudades.** Si detienes Kruskal cuando quedan k grupos, obtienes k grupos de vértices cercanos entre sí (*clustering*). Escribe `kruskal_clusters(graph, k)` / `KruskalClusters(graph, k)`.

    **Recibe:** un grafo no dirigido con pesos y la cantidad de grupos.\
    **Devuelve:** el peso de la arista más barata que une dos grupos distintos, es decir, qué tan separados quedaron.\
    **Ejemplo:** con el mapa de carreteras de este capítulo, para 2 grupos devuelve 140 y para 3 grupos, 135.

2. **Bosques desde el aire.** Un dron tomó una foto de una finca y marcó con `#` las casillas con árboles. Dos casillas son del mismo bosque si se tocan arriba, abajo o a los lados. Escribe `count_islands(grid)` / `CountIslands(grid)`.

    **Recibe:** una lista de filas de texto con `#` y `.`.\
    **Devuelve:** cuántos bosques hay.\
    **Regla:** usa un conjunto disjunto.\
    **Ejemplo:** con las filas `##..`, `#..#`, `...#` y `#...` devuelve 3.

## 15.7 Desafíos del final del capítulo

1. **De la pala a la mesa.** Cambiando una letra por vez, y pasando solo por palabras de una lista, puedes ir de «pala» a «mesa» en tres cambios: pala, pasa, masa, mesa. Escribe `word_ladder(start, goal, words)` / `WordLadder(start, goal, words)`.

    **Recibe:** la palabra de inicio, la de llegada y la lista de palabras permitidas.\
    **Devuelve:** el mínimo de cambios, o −1 si no se puede.\
    **Ejemplo:** de `pala` a `mesa` con `pasa`, `masa`, `mesa`, `pela` y `mala` devuelve 3; solo con `pasa`, −1.\
    **Pista:** cada palabra es un vértice, y no hace falta construir el grafo completo.

2. **Todas las distancias.** Escribe `floyd_warshall(matrix)` / `FloydWarshall(matrix)`. Es programación dinámica (capítulo 6).

    **Recibe:** una matriz con el peso de cada arista, 0 en la diagonal e infinito donde no hay arista.\
    **Devuelve:** una matriz nueva con la distancia más corta entre cada par de vértices.\
    **Ejemplo:** con 0→1 de peso 4, 1→2 de peso 1 y 2→0 de peso 2, la distancia de 0 a 2 es 5 y la de 1 a 0 es 3.\
    **Pista:** permite, uno por uno, a cada vértice como parada intermedia.

3. **El caballo con prisa.** Escribe `knight_moves(n, start, goal)` / `KnightMoves(n, start, goal)`.

    **Recibe:** el tamaño n de un tablero vacío de n × n, y las casillas de salida y de llegada como (fila, columna).\
    **Devuelve:** el mínimo de jugadas de un caballo de ajedrez, o −1 si no puede llegar.\
    **Ejemplo:** en un tablero de 8 × 8, de (0, 0) a (7, 7) son 6 jugadas; en uno de 3 × 3, el centro es inalcanzable.\
    **Pista:** cada casilla es un vértice y cada jugada una arista.
