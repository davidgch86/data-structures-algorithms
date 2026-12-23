# Capítulo 10: Pilas y colas — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter10/solutions/`](../python/src/dsa/chapter10/solutions/)
- Código en C#: [`csharp/src/Chapter10/Solutions/`](../csharp/src/Chapter10/Solutions/)

## 10.1 La pila: el último en entrar es el primero en salir

1. **Texto al revés.** Escribe `reverse_text(text)` / `ReverseText(text)` usando una pila.

    **Recibe:** un texto.\
    **Devuelve:** el texto al revés.\
    **Regla:** mete cada letra en la pila y después sácalas todas.\
    **Ejemplo:** `"pila"` devuelve `"alip"`.

2. **A binario con una pila.** Escribe `to_binary(n)` / `ToBinary(n)`.

    **Recibe:** un entero n ≥ 0.\
    **Devuelve:** el texto con sus dígitos en binario.\
    **Regla:** guarda en una pila los residuos de dividir entre 2 hasta que el número llegue a 0.\
    **Ejemplo:** 13 devuelve `"1101"`; 0 devuelve `"0"`.\
    **Para pensar:** ¿por qué la pila da los dígitos en el orden correcto?

## 10.2 Para qué sirve una pila

1. **De infija a posfija.** Escribe `infix_to_postfix(expression)` / `InfixToPostfix(expression)` con el algoritmo **shunting-yard** de Edsger Dijkstra.

    **Recibe:** una expresión con números, `+ - * /` y paréntesis, con las piezas separadas por espacios.\
    **Devuelve:** la misma expresión en notación posfija, también separada por espacios.\
    **Ejemplo:** `( 3 + 4 ) * 2` devuelve `3 4 + 2 *`; `3 + 4 * 2` devuelve `3 4 2 * +`.\
    **Pista:** los números pasan directo a la salida. Los operadores esperan en una pila; cuando llega uno nuevo, primero salen los que tienen precedencia mayor o igual. Un paréntesis que cierra saca todo hasta el que abre.

2. **Deshacer y rehacer.** Escribe la clase `TextEditor`, usando dos pilas: una de cosas para deshacer y otra de cosas para rehacer.

    **Debe tener:** `text` / `Text`, con el texto actual; `type(words)` / `Type(words)`, que agrega texto al final; `undo()` / `Undo()` y `redo()` / `Redo()`. Si no hay nada que deshacer o rehacer, no hacen nada.\
    **Regla:** escribir algo nuevo borra lo que se podía rehacer.\
    **Ejemplo:** se escribe `"hola"` y luego `" mundo"`; `undo` deja `"hola"`, y `redo` vuelve a `"hola mundo"`.

## 10.3 Pilas y recursión

1. **Dos pilas de platos.** En la cocina de un restaurante hay dos pilas de platos de colores. ¿Cuántos platos, contando desde arriba, son iguales en las dos antes de la primera diferencia? Escribe `matching_from_top(a, b)` / `MatchingFromTop(a, b)`.

    **Recibe:** dos pilas.\
    **Devuelve:** cuántos elementos seguidos coinciden desde el tope.\
    **Reglas:** de forma **recursiva**, y al terminar las dos pilas deben quedar como estaban.\
    **Ejemplo:** con los topes a la izquierda, \[verde, azul, rojo, blanco\] y \[verde, azul, blanco\] devuelve 2.\
    **Para pensar:** ¿qué responde si una de las pilas está vacía?

2. **Darle vuelta a la pila.** Los platos quedaron con el más viejo arriba y quieres darles vuelta sin usar otra mesa. Escribe `reverse_stack(stack)` / `ReverseStack(stack)`.

    **Recibe:** una pila.\
    **Hace:** la invierte en su lugar; no devuelve nada.\
    **Regla:** solo recursión, sin otra pila ni lista.\
    **Pista:** escribe primero una función auxiliar que ponga un elemento en el **fondo** de la pila.

## 10.4 La cola: el primero en entrar es el primero en salir

1. **¿Quién lava los platos?** Varios amigos se sientan en círculo y se pasan una esponja. Después de cierto número de pases, quien la tiene queda libre y sale del círculo; se repite hasta que queda una sola persona, que es la que lava. (Es una variante del juego de la papa caliente.) Escribe `hot_potato(names, passes)` / `HotPotato(names, passes)`.

    **Recibe:** los nombres en el orden del círculo y cuántos pases se hacen en cada ronda.\
    **Devuelve:** el nombre de quien queda al final.\
    **Ejemplo:** con Ana, Beto, Caro, Dani y Eli, y 3 pases por ronda, lava Ana.\
    **Pista:** usa una cola como círculo, donde pasar la esponja es sacar del frente y meter al final.

2. **Solo los últimos mensajes.** Escribe la clase `RecentMessages`, que guarda en una cola circular solo los últimos mensajes.

    **Se crea con:** cuántos mensajes caben.\
    **Debe tener:** `add(message)` / `Add(message)`, que descarta el más viejo cuando ya no hay espacio, y `all()` / `All()`, que devuelve los mensajes del más viejo al más nuevo.\
    **Ejemplo:** con espacio para 3, después de agregar `a`, `b`, `c`, `d` y `e`, `all` devuelve `c`, `d`, `e`.

## 10.5 Una cola de prioridad sencilla

1. **¿En qué orden se atienden?** Escribe `process_in_order(jobs)` / `ProcessInOrder(jobs)` usando la `JobQueue` de esta sección.

    **Recibe:** una lista de trabajos, cada uno con nombre y prioridad.\
    **Devuelve:** los nombres en el orden en que la cola los atiende.\
    **Ejemplo:** con informe (2), correo (5), café (1) y alerta (5) devuelve correo, alerta, informe, café. Correo y alerta empatan, y gana el que llegó primero.

2. **El número menor primero.** Escribe `LowestFirstQueue`: la misma idea, pero un número **menor** significa más urgente, como el número de ficha en una fila.

    **Debe tener:** `enqueue(job)` / `Enqueue(job)` y `dequeue()` / `Dequeue()`.\
    **Ejemplo:** si entran A (3), B (1) y C (2), el primero en salir es B.

## 10.6 Aplicación: el camino más corto en un laberinto

1. **El camino, no solo su largo.** Escribe `shortest_route(maze)` / `ShortestRoute(maze)`.

    **Recibe:** un laberinto como el de esta sección, con S, E, paredes `#` y pasillos `.`.\
    **Devuelve:** las casillas (fila, columna) de un camino más corto de la S a la E, las dos incluidas, o una lista vacía si no hay camino.\
    **Ejemplo:** con las filas `S.#`, `..#` y `#.E` devuelve (0, 0), (1, 0), (1, 1), (2, 1), (2, 2).\
    **Pista:** guarda de qué casilla viniste a cada una y, al llegar a la E, camina hacia atrás hasta la S.

Solución y pruebas en el repositorio: `solutions/section6.py` y `Solutions/Section6.cs`.

## 10.8 Desafíos del final del capítulo

1. **Una fila con dos bandejas.** Solo tienes dos pilas y necesitas atender en orden de llegada. Escribe `QueueWithTwoStacks`.

    **Debe tener:** `enqueue` / `Enqueue`, `dequeue` / `Dequeue` y el tamaño.\
    **Regla:** lo que llega se apila en una bandeja. Cuando hay que atender y la otra bandeja está vacía, se pasan todos los elementos a ella, y así quedan en el orden correcto.\
    **Para pensar:** ¿por qué cada operación cuesta O(1) amortizado, si a veces se mueven todos?

2. **El precio más bajo, siempre a mano.** Apilas cotizaciones y a veces retiras la última. Escribe `MinStack`, una pila de números.

    **Debe tener:** `push` / `Push`, `pop` / `Pop` y `min()` / `Min()`, que devuelve el menor de los que quedan, en O(1).\
    **Ejemplo:** después de apilar 5, 3 y 7, el mínimo es 3; si se sacan dos, el mínimo vuelve a ser 5.\
    **Pista:** guarda en otra pila cuál era el mínimo a cada altura.

3. **Pila espejo.** Escribe `mirror_stack(stack)` / `MirrorStack(stack)`.

    **Recibe:** una pila.\
    **Devuelve:** una pila nueva con los elementos al revés.\
    **Regla:** la original debe quedar como estaba.
