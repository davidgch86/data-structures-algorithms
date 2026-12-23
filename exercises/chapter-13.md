# Capítulo 13: Búsqueda y tablas hash — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter13/solutions/`](../python/src/dsa/chapter13/solutions/)
- Código en C#: [`csharp/src/Chapter13/Solutions/`](../csharp/src/Chapter13/Solutions/)

## 13.1 Búsqueda secuencial

1. **Todas las apariciones.** Escribe `find_all(items, target)` / `FindAll(items, target)`.

    **Recibe:** una lista y un valor.\
    **Devuelve:** una lista con todas las posiciones donde aparece el valor; vacía si no aparece.\
    **Ejemplo:** en \[4, 7, 4, 1, 4\], el 4 está en \[0, 2, 4\].

2. **Búsqueda con centinela.** La búsqueda con centinela agrega el valor buscado al final de la lista; así el ciclo siempre lo encuentra y no necesita preguntar en cada paso si se acabó la lista. Escribe `sentinel_search(items, target)` / `SentinelSearch(items, target)`.

    **Recibe:** una lista y un valor.\
    **Devuelve:** la posición de la primera aparición, o −1 si no está.\
    **Regla:** al terminar, la lista debe quedar como estaba.\
    **Ejemplo:** en \[4, 7, 1\], el 1 está en la posición 2 y el 9 da −1.\
    **Pista:** si el ciclo se detuvo en la última casilla, ¿encontró el valor o encontró al centinela?

## 13.2 Búsqueda binaria

1. **Contar sin recorrer.** Escribe `count_occurrences(items, target)` / `CountOccurrences(items, target)`.

    **Recibe:** una lista ordenada y un valor.\
    **Devuelve:** cuántas veces aparece el valor.\
    **Regla:** O(log n), usando `lower_bound` / `LowerBound` dos veces.\
    **Ejemplo:** en \[1, 2, 2, 2, 5, 7\], el 2 aparece 3 veces; en \[1, 3\], 0.\
    **Pista:** ¿dónde empieza el valor y dónde empezaría el siguiente?

2. **Buscar una respuesta.** La búsqueda binaria también sirve para buscar una **respuesta**, no solo un elemento. Escribe `integer_sqrt(n)` / `IntegerSqrt(n)`.

    **Recibe:** un entero n ≥ 0.\
    **Devuelve:** el mayor entero r con r · r ≤ n.\
    **Regla:** búsqueda binaria entre 0 y n, sin usar la raíz de la biblioteca.\
    **Ejemplo:** 30 devuelve 5; 36 devuelve 6; 0 devuelve 0.

## 13.3 Funciones hash

1. **¿Cuántas en cada cubeta?** Escribe `bucket_counts(keys, buckets)` / `BucketCounts(keys, buckets)` con la función hash polinomial de esta sección.

    **Recibe:** una lista de claves de texto y cuántas cubetas hay.\
    **Devuelve:** una lista con cuántas claves caen en cada cubeta.\
    **Ejemplo:** con Ana, Luis, Sofía, Pedro, Marta, José y Elena en 4 cubetas devuelve \[2, 1, 1, 3\].\
    **Para probar:** usa los nombres de tus compañeros o de tu familia. ¿Quedan parejas las cubetas?

2. **El primer choque.** Escribe `first_collision(keys, buckets)` / `FirstCollision(keys, buckets)`.

    **Recibe:** lo mismo que el ejercicio anterior.\
    **Devuelve:** las dos primeras claves que caen en la misma cubeta, o `None` / `null` si ninguna choca.\
    **Ejemplo:** con los mismos nombres y 4 cubetas devuelve Ana y Pedro.

## 13.4 Tabla hash con encadenamiento

1. **Frecuencia de palabras.** Escribe `word_frequencies(text)` / `WordFrequencies(text)` usando la `HashTable` de esta sección.

    **Recibe:** un texto con palabras separadas por espacios.\
    **Devuelve:** una `HashTable` con cada palabra y cuántas veces aparece.\
    **Ejemplo:** en `"el sol y el mar y el cielo"`, `el` aparece 3 veces, `y` 2 y `sol` 1.

2. **Gastar la tarjeta de regalo.** Tienes una tarjeta de regalo y quieres gastarla completa en exactamente dos productos. Escribe `two_sum(numbers, target)` / `TwoSum(numbers, target)`.

    **Recibe:** los precios y el monto de la tarjeta.\
    **Devuelve:** las posiciones de dos precios que suman el monto, o `None` / `null` si no hay.\
    **Regla:** una sola pasada, O(n) en promedio.\
    **Ejemplo:** con \[250, 400, 125, 600, 375\] y 1000 devuelve (1, 3).\
    **Pista:** para cada precio, pregúntale a la tabla si ya viste el que lo completa.

## 13.5 Direccionamiento abierto

1. **Borrar sin romper la búsqueda.** Escribe la subclase `RemovableProbingTable`, que agrega `remove(key)` / `Remove(key)` a la tabla de esta sección.

    **Recibe:** la clave que se va a borrar. Si no está, lanza una excepción.\
    **Regla:** después de vaciar la casilla, saca y vuelve a insertar los elementos que siguen en el racimo, hasta la próxima casilla vacía.\
    **Para pensar:** ¿qué pasaría con las búsquedas si solo vaciaras la casilla?

2. **Medir los saltos.** Escribe `average_probes(keys, capacity)` / `AverageProbes(keys, capacity)`.

    **Recibe:** una lista de claves enteras y la capacidad de una tabla nueva.\
    **Devuelve:** cuántas casillas extra se visitaron, en promedio, por cada inserción.\
    **Ejemplo:** con capacidad 20, las claves 0 a 9 dan 0,0; las claves 0, 20, 40, …, 180, que caen todas en la misma casilla, dan 4,5.

## 13.6 Diccionarios y conjuntos de tu lenguaje

1. **Las mismas fichas.** En un juego de fichas de letras, «roma», «amor» y «mora» se arman con las mismas fichas. Escribe `group_anagrams(words)` / `GroupAnagrams(words)`.

    **Recibe:** una lista de palabras.\
    **Devuelve:** una lista de grupos, cada uno con las palabras que comparten fichas, en el orden en que aparecieron.\
    **Ejemplo:** con `roma`, `sal`, `amor`, `las`, `mora` y `sol` devuelve \[`roma`, `amor`, `mora`\], \[`sal`, `las`\] y \[`sol`\].\
    **Pista:** ordena las letras de cada palabra y usa el resultado como clave.

2. **Lo que tienen en común.** Escribe `common_members(first, second)` / `CommonMembers(first, second)` con conjuntos.

    **Recibe:** dos listas de nombres.\
    **Devuelve:** el conjunto de los que están en las dos.\
    **Ejemplo:** Ana, Luis, Sofía y Sofía, Pedro, Ana tienen en común a Ana y Sofía.\
    **Para pensar:** ¿por qué es O(n + m) y no O(n · m)?

## 13.7 Desafíos del final del capítulo

1. **La mesa de trabajo.** En tu mesa caben pocos documentos: cuando llega uno nuevo y no hay espacio, guardas el que llevas más tiempo sin tocar. Escribe `LRUCache` / `LruCache`, una caché **LRU** (*least recently used*) con capacidad fija.

    **Debe tener:** `get(key)` / `Get(key)`, que devuelve el valor o `None` / `null` y cuenta como tocarlo, y `put(key, value)` / `Put(key, value)`, que agrega o reemplaza y, si hace falta, descarta el más olvidado.\
    **Regla:** las dos operaciones en O(1).\
    **Ejemplo:** con capacidad 2 se guardan `a` y `b`; se lee `a`; al guardar `c` se descarta `b`, porque `a` se tocó más recientemente.\
    **Pista:** un diccionario más una lista doblemente enlazada (capítulo 9).

2. **Asientos juntos.** Te dan, en desorden, los números de los asientos libres de una fila y quieres sentar al grupo más grande posible sin separarlo. Escribe `longest_consecutive(numbers)` / `LongestConsecutive(numbers)`.

    **Recibe:** los números de asiento, sin orden.\
    **Devuelve:** cuántos asientos seguidos hay en el tramo más largo.\
    **Regla:** O(n); no ordenes la lista.\
    **Ejemplo:** con \[58, 12, 60, 11, 59, 13, 57, 30\] devuelve 4, del 57 al 60.\
    **Pista:** con un conjunto, ¿cómo sabes si un número es el inicio de un tramo?

3. **Días que se compensan.** Una lista tiene las ganancias y pérdidas de cada día. Escribe `has_zero_sum_slice(numbers)` / `HasZeroSumSlice(numbers)`.

    **Recibe:** la lista de ganancias (positivas) y pérdidas (negativas).\
    **Devuelve:** `True` / `true` si hay algún periodo de días seguidos en que lo ganado y lo perdido se cancelan exactamente.\
    **Ejemplo:** en \[5, 3, −7, 4, 2\] sí, porque 3 − 7 + 4 = 0; en \[1, 2, 3\], no.\
    **Pista:** compara las sumas acumuladas. ¿Qué significa que una se repita?
