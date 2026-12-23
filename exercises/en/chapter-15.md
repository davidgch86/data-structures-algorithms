# Chapter 15: Graphs — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter15/solutions/`](../../python/src/dsa/chapter15/solutions/)
- C#: [`csharp/src/Chapter15/Solutions/`](../../csharp/src/Chapter15/Solutions/)

## 15.1 What a graph is and how it's stored

1. **How many arrive?** Write `in_degrees(graph)` / `InDegrees(graph)`.

    **Takes:** a directed graph.\
    **Returns:** a dictionary with each vertex and how many edges arrive at it. Vertices that no edge reaches appear with 0.\
    **Example:** with the edges A→B, A→C, B→C, and C→D it returns A: 0, B: 1, C: 2, and D: 1.

2. **Everything backwards.** Write `reverse(graph)` / `Reverse(graph)`.

    **Takes:** a directed graph, which doesn't change.\
    **Returns:** a new graph with the same vertices and every edge pointing the other way, with its weight.\
    **Example:** with the graph from the previous exercise, the neighbors of C in the reversed graph are A and B.

## 15.2 Traversals: depth-first and breadth-first

1. **Count the pieces.** Write `count_components(graph)` / `CountComponents(graph)`.

    **Takes:** an undirected graph.\
    **Returns:** how many pieces it has: groups of vertices connected to each other but not to the rest.\
    **Example:** with the edges 1–2, 2–3, and 4–5, plus the loose vertex 6, it returns 3.\
    **Hint:** start a traversal from every vertex you haven't visited yet.

2. **Is there a cycle?** Write `has_cycle(graph)` / `HasCycle(graph)`.

    **Takes:** an undirected graph.\
    **Returns:** `True` / `true` if it has a cycle.\
    **Example:** the graph from the previous exercise doesn't have one; if you add the edge 3–1, it does.\
    **Hint:** during the traversal, if you find an already visited neighbor that isn't the vertex you came from, there's a cycle.

## 15.3 Applications of the traversals

1. **In what order do I take the courses?** Write `topological_sort(graph)` / `TopologicalSort(graph)` with Kahn's algorithm.

    **Takes:** a directed graph, where an edge from A to B means "A comes before B."\
    **Returns:** a list with every vertex in an order that respects every edge.\
    **Errors:** if the graph has a cycle, it raises an exception.\
    **Example:** with Programming I → Programming II → Data Structures → Algorithms, and Discrete Math → Data Structures, it returns Programming I, Discrete Math, Programming II, Data Structures, Algorithms.\
    **To try:** use some courses from your own degree and their prerequisites.

2. **Are two colors enough?** Write `is_bipartite(graph)` / `IsBipartite(graph)`.

    **Takes:** an undirected graph.\
    **Returns:** `True` / `true` if its vertices can be painted with two colors so that no edge joins two of the same color.\
    **Example:** a cycle of four vertices can; a triangle can't.\
    **Hint:** traverse breadth-first and paint each neighbor the opposite color.

## 15.4 The shortest path: Dijkstra

1. **Dijkstra with a matrix.** Write `dijkstra_matrix(matrix, source)` / `DijkstraMatrix(matrix, source)`, the classic version that finds the closest vertex by scanning all of them.

    **Takes:** an adjacency matrix, where 0 means there's no edge, and the starting vertex.\
    **Returns:** the list of shortest distances from the start; infinity if a vertex can't be reached.\
    **Example:** with the edges 0→1 of weight 4, 0→2 of weight 7, and 1→2 of weight 1, from 0 it returns \[0, 4, 5\].\
    **Think about it:** what does it cost? When is it better than the priority queue version?

2. **With negative weights.** Dijkstra doesn't work with negative weights; the book's version rejects them with an exception. Write `bellman_ford(n, edges, source)` / `BellmanFord(n, edges, source)`.

    **Takes:** the number of vertices, numbered from 0, a list of edges (source, destination, weight), and the starting vertex.\
    **Returns:** the list of shortest distances.\
    **Errors:** if there's a cycle with negative weight, it raises an exception.\
    **Example:** with 0→1 of weight 4, 0→2 of weight 2, and 2→1 of weight −3, from 0 it returns \[0, −1, 2\].\
    **Hint:** relax every edge n − 1 times. If some distance can still be improved after that, there's a negative cycle.

## 15.5 Minimum spanning tree: Kruskal and Prim

1. **Group the cities.** If you stop Kruskal when k groups are left, you get k groups of vertices that are close to each other (*clustering*). Write `kruskal_clusters(graph, k)` / `KruskalClusters(graph, k)`.

    **Takes:** an undirected weighted graph and the number of groups.\
    **Returns:** the weight of the cheapest edge that joins two different groups, that is, how far apart they ended up.\
    **Example:** with this chapter's road map, for 2 groups it returns 140 and for 3 groups, 135.

2. **Forests from the air.** A drone took a photo of a farm and marked with `#` the squares with trees. Two squares belong to the same forest if they touch above, below, or on the sides. Write `count_islands(grid)` / `CountIslands(grid)`.

    **Takes:** a list of rows of text with `#` and `.`.\
    **Returns:** how many forests there are.\
    **Rule:** use a disjoint set.\
    **Example:** with the rows `##..`, `#..#`, `...#`, and `#...` it returns 3.

## 15.7 End-of-chapter challenges

1. **From cold to warm.** Changing one letter at a time, and going only through words in a list, you can get from "cold" to "warm" in four changes: cold, cord, card, ward, warm. Write `word_ladder(start, goal, words)` / `WordLadder(start, goal, words)`.

    **Takes:** the starting word, the goal word, and the list of allowed words.\
    **Returns:** the fewest changes, or −1 if it can't be done.\
    **Example:** from `cold` to `warm` with `cord`, `card`, `ward`, `warm`, `word`, and `corm` it returns 4; with only `cord`, −1.\
    **Hint:** each word is a vertex, and there's no need to build the whole graph.

2. **All the distances.** Write `floyd_warshall(matrix)` / `FloydWarshall(matrix)`. It's dynamic programming (chapter 6).

    **Takes:** a matrix with the weight of each edge, 0 on the diagonal, and infinity where there's no edge.\
    **Returns:** a new matrix with the shortest distance between every pair of vertices.\
    **Example:** with 0→1 of weight 4, 1→2 of weight 1, and 2→0 of weight 2, the distance from 0 to 2 is 5 and from 1 to 0 is 3.\
    **Hint:** allow, one by one, each vertex as an intermediate stop.

3. **The knight in a hurry.** Write `knight_moves(n, start, goal)` / `KnightMoves(n, start, goal)`.

    **Takes:** the size n of an empty n × n board, and the starting and ending squares as (row, column).\
    **Returns:** the fewest moves for a chess knight, or −1 if it can't get there.\
    **Example:** on an 8 × 8 board, from (0, 0) to (7, 7) takes 6 moves; on a 3 × 3 board, the center can't be reached.\
    **Hint:** each square is a vertex and each move an edge.
