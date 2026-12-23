# Capítulo 14: Árboles binarios, de búsqueda y AVL — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter14/solutions/`](../python/src/dsa/chapter14/solutions/)
- Código en C#: [`csharp/src/Chapter14/Solutions/`](../csharp/src/Chapter14/Solutions/)

## 14.1 El vocabulario de los árboles

1. **Contar hojas.** Escribe `count_leaves(node)` / `CountLeaves(node)`.

    **Recibe:** la raíz de un árbol general, o `None` / `null`.\
    **Devuelve:** cuántos nodos no tienen hijos.\
    **Ejemplo:** en el árbol de la familia de Rosa devuelve 4: Luis, Sofía, Marta y Carlos.

2. **¿En qué piso está?** Escribe `level_of(node, value)` / `LevelOf(node, value)`.

    **Recibe:** la raíz de un árbol general y un valor.\
    **Devuelve:** el nivel del primer nodo que tiene ese valor, contando la raíz como nivel 1, o 0 si no está.\
    **Ejemplo:** en la familia de Rosa, Rosa está en el nivel 1 y Sofía en el 3; Pedro da 0.

## 14.2 Árboles binarios y sus recorridos

1. **Preorden sin recursión.** Escribe `preorder_iterative(root)` / `PreorderIterative(root)`.

    **Recibe:** la raíz de un árbol binario.\
    **Devuelve:** la lista de valores en preorden, igual que la versión recursiva.\
    **Regla:** sin recursión, usando una pila (capítulo 10).\
    **Ejemplo:** con el árbol de búsqueda de la figura 14.2 devuelve \[60, 42, 14, 2, 54, 75, 66, 73, 72, 85\].\
    **Para pensar:** ¿en qué orden tienes que meter los hijos en la pila?

2. **Altura sin recursión.** Escribe `height_iterative(root)` / `HeightIterative(root)`.

    **Recibe:** la raíz de un árbol binario.\
    **Devuelve:** su altura, igual que la versión recursiva.\
    **Regla:** sin recursión; recorre el árbol nivel por nivel y cuenta los niveles.\
    **Ejemplo:** el árbol de la figura 14.2 tiene altura 5.

## 14.3 Árboles binarios de búsqueda

1. **El valor más cercano.** Escribe `closest_value(root, target)` / `ClosestValue(root, target)`.

    **Recibe:** la raíz de un árbol de búsqueda de enteros y un número.\
    **Devuelve:** el valor del árbol más cercano al número; en un empate, el menor. Si el árbol está vacío, lanza una excepción.\
    **Regla:** baja por una sola rama, sin recorrer todo el árbol.\
    **Ejemplo:** con el árbol de la figura 14.2, para 70 devuelve 72 y para 48 devuelve 42.

2. **¿Quién es el padre?** Escribe `parent_of(root, value)` / `ParentOf(root, value)` de forma **recursiva**.

    **Recibe:** la raíz de un árbol de búsqueda y un valor.\
    **Devuelve:** el valor del padre, o `None` / `null` si el valor es la raíz o no está.\
    **Ejemplo:** en la figura 14.2, el padre de 72 es 73; el de 60, la raíz, es `None` / `null`.

## 14.4 Borrar en un árbol de búsqueda

1. **¿Cumple la regla?** Escribe `is_bst(root)` / `IsBst(root)`.

    **Recibe:** la raíz de un árbol binario cualquiera.\
    **Devuelve:** `True` / `true` si cumple la regla de los árboles de búsqueda.\
    **Ejemplo:** el árbol de la figura 14.2 la cumple. Un árbol con raíz 10, hijo izquierdo 5 y, a la derecha de ese 5, un 12 no la cumple: cada nodo está bien con sus hijos, pero el 12 está a la izquierda del 10.\
    **Pista:** cada nodo debe estar entre los límites que le imponen **todos** sus ancestros. Pásalos como parámetros.

2. **El piso de un valor.** Escribe `floor(root, value)` / `Floor(root, value)`.

    **Recibe:** la raíz de un árbol de búsqueda y un valor.\
    **Devuelve:** el mayor valor del árbol que no pasa del valor dado, o `None` / `null` si no hay ninguno.\
    **Ejemplo:** en la figura 14.2, para 70 devuelve 66; para 60, el mismo 60; para 1, `None` / `null`.

## 14.5 Árboles AVL: equilibrio automático

1. **¿Es un AVL?** Escribe `is_avl(root)` / `IsAvl(root)`.

    **Recibe:** la raíz de un árbol binario.\
    **Devuelve:** `True` / `true` si es de búsqueda y, en todos sus nodos, las alturas de los dos lados difieren a lo sumo en uno.\
    **Ejemplo:** el árbol de la figura 14.2 es de búsqueda, pero no es AVL.

2. **El AVL más flaco.** ¿Cuántos nodos tiene, como mínimo, un árbol AVL de altura h? Escribe `min_avl_nodes(h)` / `MinAvlNodes(h)` con la recurrencia N(h) = 1 + N(h − 1) + N(h − 2).

    **Recibe:** una altura h ≥ 0.\
    **Devuelve:** el mínimo de nodos.\
    **Ejemplo:** para las alturas 1 a 7 da 1, 2, 4, 7, 12, 20 y 33.\
    **Para pensar:** ¿a qué sucesión del capítulo 3 se parece? ¿Qué dice eso de la altura de un AVL con n nodos?

## 14.7 Desafíos del final del capítulo

1. **El jefe en común.** Si el árbol fuera un organigrama, ¿quién sería el jefe más cercano que comparten dos personas? Escribe `lowest_common_ancestor(root, a, b)` / `LowestCommonAncestor(root, a, b)`.

    **Recibe:** la raíz de un árbol de búsqueda y dos valores que están en él.\
    **Devuelve:** el valor del ancestro común más bajo. Un nodo puede ser su propio ancestro.\
    **Regla:** aprovecha el orden del árbol; no hace falta buscar los dos caminos.\
    **Ejemplo:** en la figura 14.2, para 2 y 54 devuelve 42; para 66 y 73, el mismo 66.

2. **Árbol equilibrado a partir de una lista.** Escribe `balanced_from_sorted(values)` / `BalancedFromSorted(values)`.

    **Recibe:** una lista ordenada.\
    **Devuelve:** la raíz de un árbol de búsqueda con esos valores y la menor altura posible.\
    **Ejemplo:** con 1 a 7 se obtiene un árbol de altura 3 cuyo preorden es \[4, 2, 1, 3, 6, 5, 7\].

3. **Espejo.** Escribe `mirror(root)` / `Mirror(root)`.

    **Recibe:** la raíz de un árbol binario.\
    **Hace:** intercambia los hijos izquierdo y derecho de todos los nodos; no devuelve nada.\
    **Para pensar:** ¿qué le pasa al inorden de un árbol de búsqueda después del espejo?
