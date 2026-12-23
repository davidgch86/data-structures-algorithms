# Capítulo 9: Listas enlazadas — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Python: [`python/src/dsa/chapter09/solutions/`](../python/src/dsa/chapter09/solutions/)
- C#: [`csharp/src/Chapter09/Solutions/`](../csharp/src/Chapter09/Solutions/)

Cada solución tiene pruebas en `python/tests/chapter09/test_solutions.py` y `csharp/tests/Chapter09.Tests/SolutionsTests.cs`. Una buena forma de practicar es borrar el cuerpo de una solución y escribirla de nuevo hasta que las pruebas pasen.

## 9.2 El nodo: la tarjeta de la pista

1. **Armar nodos a mano.** Escribe `build_chain(items)` / `BuildChain(items)`, sin usar ninguna clase de lista.

    **Recibe:** una colección de valores.\
    **Devuelve:** el primer nodo de una serie de nodos enlazados con esos valores, en el mismo orden, o `None` / `null` si la colección está vacía.\
    **Ejemplo:** con `a`, `b`, `c` devuelve el nodo `a`, que apunta a `b`, que apunta a `c`.

2. **Contar nodos.** Escribe `chain_length(head)` / `ChainLength(head)`.

    **Recibe:** el primer nodo, o `None` / `null`.\
    **Devuelve:** cuántos nodos hay siguiendo los enlaces.\
    **Ejemplo:** con los nodos del ejercicio anterior devuelve 3; sin nodos, 0.

3. **Mostrar nodos.** Escribe `chain_to_string(head)` / `ChainToString(head)`.

    **Recibe:** el primer nodo, o `None` / `null`.\
    **Devuelve:** un texto con los valores separados por `" -> "`.\
    **Ejemplo:** `"a -> b -> c"`; sin nodos, `"(empty)"`.

## 9.3 La lista simple, paso a paso

1. **El bus de vuelta.** Una lista guarda las paradas de un bus de ida. Escribe `reverse(items)` / `Reverse(items)`, que la convierta en el recorrido de vuelta.

    **Recibe:** una `SinglyLinkedList`.\
    **Hace:** invierte la lista en su lugar; no devuelve nada.\
    **Reglas:** O(n) y sin crear nodos nuevos. Al terminar, `head` / `Head` y `tail` / `Tail` deben quedar bien.\
    **Ejemplo:** 1, 2, 3, 4, 5 queda como 5, 4, 3, 2, 1.\
    **Pista:** recorre la lista con tres referencias: el nodo anterior, el actual y el siguiente.

2. **Un pedazo de la lista.** Escribe `sublist(items, start, end)` / `Sublist(items, start, end)`.

    **Recibe:** una lista y dos posiciones.\
    **Devuelve:** una lista nueva con los elementos desde `start` (incluido) hasta `end` (excluido). La original no cambia.\
    **Ejemplo:** en `a`, `b`, `c`, `d`, `e`, con 1 y 3 devuelve `b`, `c`.

3. **Quitar todas las copias.** Escribe `remove_all(items, item)` / `RemoveAll(items, item)`.

    **Recibe:** una lista y un valor.\
    **Devuelve:** cuántas copias del valor eliminó.\
    **Ejemplo:** en 1, 2, 1, 1, quitar el 1 devuelve 3 y deja solo el 2.\
    **Ojo:** las copias pueden estar al inicio, seguidas o al final.

4. **El de en medio.** Escribe `middle(items)` / `Middle(items)`.

    **Recibe:** una lista que no esté vacía.\
    **Devuelve:** el elemento de la mitad. Si el largo es par, el segundo de los dos del centro.\
    **Regla:** un solo recorrido, sin preguntar antes el largo.\
    **Ejemplo:** en 1, 2, 3, 4, 5 devuelve 3; en 1, 2, 3, 4 también devuelve 3.\
    **Pista:** usa dos referencias; cuando la que avanza el doble llega al final, ¿dónde va la otra?

## 9.4 La lista doble: poder mirar hacia atrás

1. **Historial del navegador.** Escribe la clase `BrowserHistory`.

    **Se crea con:** la página de inicio.\
    **Debe tener:** `visit(url)` / `Visit(url)`; `back()` / `Back()` y `forward()` / `Forward()`, que se mueven una página y devuelven la página actual (si no hay a dónde ir, se quedan donde están), y `current` / `Current`.\
    **Regla:** visitar una página nueva borra las páginas a las que se podía ir hacia adelante.\
    **Ejemplo:** desde `inicio` se visita `a` y luego `b`. Tres veces `back` devuelven `a`, `inicio` e `inicio`; `forward` devuelve `a`. Si ahora se visita `c`, `forward` se queda en `c`.\
    **Pista:** una lista doble encaja bien, porque se mueve en los dos sentidos.

2. **La lista doble con centinela.** Escribe `SentinelDoublyLinkedList`: una lista doble que siempre tiene un nodo centinela, sin datos, que hace de inicio y de fin a la vez.

    **Debe tener:** `add_first`, `add_last`, `remove_first` y `remove_last` / `AddFirst`, `AddLast`, `RemoveFirst` y `RemoveLast`, el largo y el recorrido.\
    **Para comparar:** cuenta cuántos `if` necesitas al desenlazar un nodo, frente a la lista doble de esta sección.

3. **¿Se lee igual al revés?** Escribe `is_palindrome(items)` / `IsPalindrome(items)`.

    **Recibe:** una lista doble.\
    **Devuelve:** `True` / `true` si se lee igual en los dos sentidos.\
    **Regla:** avanza desde los dos extremos hacia el centro, sin copiar la lista.\
    **Ejemplo:** con las letras de `reconocer` devuelve `True` / `true`; con `abc`, `False` / `false`.

## 9.5 La lista circular: turnos que nunca terminan

1. **Todas las salidas de Josefo.** Escribe `elimination_order(n, k)` / `EliminationOrder(n, k)`.

    **Recibe:** cuántas personas hay en el círculo (numeradas desde 1) y cada cuántas sale una.\
    **Devuelve:** la lista completa de salidas, en orden, y no solo quién queda.\
    **Ejemplo:** para n = 9 y k = 4 devuelve `[4, 8, 3, 9, 6, 5, 7, 2, 1]`.

2. **Turnos de un procesador.** Escribe `round_robin(tasks, quantum)` / `RoundRobin(tasks, quantum)`, un planificador por turnos.

    **Recibe:** un diccionario con el nombre de cada tarea y el tiempo que necesita (Python) / una colección de pares con el nombre de cada tarea y el tiempo que necesita (C#), y cuánto tiempo recibe cada tarea por turno.\
    **Hace:** atiende las tareas en orden; la que no termina en su turno vuelve al final del círculo.\
    **Devuelve:** los nombres de las tareas en el orden en que terminan.\
    **Ejemplo:** con A = 5, B = 2, C = 4 y turnos de 2 devuelve B, C, A.

3. **Un círculo de dos sentidos.** Escribe `CircularDoublyLinkedList`, una lista circular doblemente enlazada.

    **Debe tener:** `insert_first` / `InsertFirst`, `insert_last` / `InsertLast`, `remove_at(index)` / `RemoveAt(index)`, que devuelve el elemento quitado, y recorrido en los dos sentidos.\
    **Ejemplo:** con 1, 2, 3, insertar 0 al inicio da 0, 1, 2, 3; al revés, 3, 2, 1, 0. Quitar la posición 1 devuelve 1.

## 9.6 Cuánto cuesta cada cosa, y qué usar en el trabajo

1. **Medirlo uno mismo.** Escribe `measure_front_insertions(n)` / `MeasureFrontInsertions(n)`.

    **Recibe:** cuántos elementos agregar.\
    **Devuelve:** dos tiempos en segundos: cuánto tardó agregar n elementos **al inicio** de un arreglo dinámico (`list` / `List<T>`) y de una lista enlazada (`deque` / `LinkedList<T>`).\
    **Prueba con:** 1 000, 10 000 y 100 000.\
    **Respuesta esperada:** el arreglo se vuelve mucho más lento a medida que n crece, porque cada inserción al inicio corre todos los elementos, O(n); en la lista enlazada cada inserción cuesta O(1). Como referencia, en una computadora de prueba con 100 000 elementos la `list` tardó cerca de 1,2 segundos y la `deque` menos de 0,01.

Solución y pruebas en el repositorio: `solutions/section6.py` y `Solutions/Section6.cs`.

## 9.8 Desafíos del final del capítulo

1. **Mascotas.** Con un registro `Pet` (id, nombre, especie y dueño), carga varias mascotas en una `SinglyLinkedList` y escribe tres funciones:

    - `find_by_name(pets, name)` / `FindByName(pets, name)`: devuelve la mascota con ese nombre, o `None` / `null`.
    - `position_of_owner(pets, owner)` / `PositionOfOwner(pets, owner)`: devuelve la posición de la primera mascota de esa persona, o −1. Por ejemplo, la de la mascota de Leticia.
    - `sorted_by_id(pets, descending)` / `SortedById(pets, descending)`: devuelve una lista nueva ordenada por id, ascendente o descendente.

2. **Detectar un ciclo.** Un error al enlazar nodos dejó una serie que quizá nunca termina, porque algún nodo apunta a uno anterior. Escribe `has_cycle(head)` / `HasCycle(head)`.

    **Recibe:** el primer nodo.\
    **Devuelve:** `True` / `true` si hay un ciclo.\
    **Reglas:** solo dos referencias y memoria O(1); nada de guardar los nodos ya vistos.\
    **Pista:** busca el algoritmo de «la tortuga y la liebre». Donald Knuth lo atribuyó a Robert W. Floyd, aunque su origen exacto no está claro.

3. **Menú en consola.** Escribe `run_menu` / `RunMenu`, un programa donde el usuario elige operaciones sobre una lista (agregar, buscar, eliminar, contar y mostrar) hasta escoger «salir».

    **Recibe:** la forma de leer y la forma de escribir, para que en las pruebas se puedan reemplazar la entrada y la salida.\
    **Para comprobar:** prueba el menú sin teclado, con una lista de respuestas preparadas.
