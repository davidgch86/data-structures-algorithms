# Capítulo 3: Recursión — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter03/solutions/`](../python/src/dsa/chapter03/solutions/)
- Código en C#: [`csharp/src/Chapter03/Solutions/`](../csharp/src/Chapter03/Solutions/)

## 3.1 Las dos partes de toda función recursiva

1. **Sumar hasta n.** Escribe `sum_to(n)` / `SumTo(n)`, que sume los números de 1 a n de forma recursiva, sin ciclos.

    **Recibe:** un entero n ≥ 0.\
    **Devuelve:** 1 + 2 + … + n; para 0, devuelve 0.\
    **Ejemplo:** para 4 devuelve 10.\
    **Pista:** la suma hasta n es n más la suma hasta n − 1.

2. **Contar dígitos.** Escribe `count_digits(n)` / `CountDigits(n)`, que cuente los dígitos de un número de forma recursiva.

    **Recibe:** un entero.\
    **Devuelve:** cuántos dígitos tiene.\
    **Ejemplo:** para 4096 devuelve 4; para 7, 1.\
    **Pista:** un número menor que 10 tiene un dígito; si no, tiene uno más que el número sin su último dígito.

3. **Potencias.** Escribe `power(base, exponent)` / `Power(baseValue, exponent)`, que calcule una potencia de forma recursiva.

    **Recibe:** la base y un exponente entero no negativo.\
    **Devuelve:** la base elevada al exponente.\
    **Ejemplo:** 2 elevado a 10 da 1024.\
    **Pista:** b⁰ = 1, y b elevado a n es b por b elevado a n − 1.

## 3.2 Lo que pasa por dentro: la pila de llamadas

1. **Seguir la pila.** Escribe `sum_to_trace(n)` / `SumToTrace(n)`, que anote las llamadas de `sum_to` / `SumTo` igual que `factorial_trace` / `FactorialTrace`.

    **Recibe:** n.\
    **Devuelve:** la suma y una lista de líneas de texto: una cuando cada llamada llama a la siguiente y otra cuando devuelve su resultado, con dos espacios de sangría por nivel.\
    **Ejemplo:** para 3, la primera línea es `sum_to(3) calls sum_to(2)` / `SumTo(3) calls SumTo(2)` y la última, `sum_to(3) returns 6` / `SumTo(3) returns 6`.\
    **Para comparar:** dibuja a mano la pila para n = 3 y compárala con lo que devuelve tu función.

2. *(Solo Python.)* **¿Hasta dónde llega?** Escribe `max_depth_reached(limit)`, que se llame a sí misma hasta llegar a `limit` o hasta que Python lance `RecursionError`.

    **Recibe:** la profundidad que quieres intentar.\
    **Devuelve:** la profundidad que alcanzó.\
    **Respuesta esperada:** cuánto da con `limit = 100_000`. Con la configuración normal de Python, queda cerca de 1000.\
    **Pista:** atrapa `RecursionError` con `try` y `except`.

## 3.3 Cómo pensar de forma recursiva

1. **Al revés.** Escribe `reverse_string(text)` / `ReverseString(text)`, que invierta un texto de forma recursiva.

    **Recibe:** un texto.\
    **Devuelve:** el texto al revés.\
    **Ejemplo:** `"hola"` da `"aloh"`.\
    **Pista:** el texto al revés es el resto al revés seguido de la primera letra.

2. **Contar apariciones.** Escribe `count_occurrences(items, target)` / `CountOccurrences(items, target)`, que cuente de forma recursiva cuántas veces aparece un valor.

    **Recibe:** una lista y el valor buscado.\
    **Devuelve:** cuántas veces aparece.\
    **Ejemplo:** el 3 aparece 3 veces en \[3, 1, 3, 3\].

3. **Máximo común divisor.** Escribe `gcd(a, b)` / `Gcd(a, b)` con el algoritmo de Euclides: el MCD de a y b es el MCD de b y el residuo de a entre b, y el MCD de a y 0 es a. Es uno de los algoritmos más antiguos que se conocen: aparece en los *Elementos* de Euclides, hace más de dos mil años.

    **Recibe:** dos enteros.\
    **Devuelve:** su máximo común divisor, siempre positivo.\
    **Ejemplo:** para 48 y 18 devuelve 6.

## 3.4 Recursión indirecta y recursión múltiple

1. **Ceros y unos.** Escribe `binary_strings(length)` / `BinaryStrings(length)`, que genere todos los textos de ceros y unos de cierto largo.

    **Recibe:** el largo.\
    **Devuelve:** una lista con todos los textos de ese largo.\
    **Ejemplo:** para 2 devuelve `00`, `10`, `01` y `11`.\
    **Para pensar:** ¿cuántos hay de largo n?

2. **Rutas del mensajero.** Un mensajero sale de la esquina superior izquierda de un barrio en cuadrícula y tiene que llegar a la inferior derecha. Para no alejarse, solo avanza hacia la derecha o hacia abajo. Escribe `count_paths(rows, cols)` / `CountPaths(rows, cols)`.

    **Recibe:** la cantidad de filas y de columnas de esquinas.\
    **Devuelve:** cuántas rutas distintas tiene.\
    **Ejemplo:** con 2 filas y 3 columnas hay 3 rutas; con 3 y 3, 6.\
    **Pista:** a la última esquina llegó desde arriba o desde la izquierda.\
    **Para pensar:** ¿repite trabajo como Fibonacci?

## 3.6 Recursión de cola, ciclos y cuándo no usar recursión

1. **De recursión de cola a ciclo.** Escribe `sum_list_tail(values, index, accumulator)` / `SumListTail(values, index, accumulator)`, una suma recursiva de cola. Después tradúcela paso a paso a un ciclo en `sum_list_loop(values)` / `SumListLoop(values)`.

    **Reciben:** la lista de números (la versión de cola, además, la posición actual y lo acumulado, que empiezan en 0).\
    **Devuelven:** la suma de la lista.\
    **Ejemplo:** para \[4, 8, 9\], las dos devuelven 21.

2. **Multiplicación rusa con un ciclo.** Escribe `russian_multiply_iterative(a, b)` / `RussianMultiplyIterative(a, b)`, la misma multiplicación rusa de esta sección pero con un ciclo `while`.

    **Recibe:** dos enteros no negativos.\
    **Devuelve:** su producto.\
    **Ejemplo:** 13 por 24 da 312.

## 3.7 Desafíos del final del capítulo

1. **División por restas.** Escribe `divide_by_subtraction(dividend, divisor)` / `DivideBySubtraction(dividend, divisor)`, que haga la división entera usando solo restas y recursión.

    **Recibe:** dos enteros no negativos.\
    **Devuelve:** el cociente entero.\
    **Errores:** si el divisor es 0, lanza la excepción de división entre cero de tu lenguaje, y escribe una prueba que lo compruebe.\
    **Ejemplo:** 17 entre 5 da 3.

2. **Ordenar de mayor a menor.** Escribe `sort_descending(values)` / `SortDescending(values)` de forma recursiva: el resultado es el mayor elemento seguido de la lista ordenada del resto.

    **Recibe:** una lista de enteros.\
    **Devuelve:** una lista nueva, de mayor a menor.\
    **Ejemplo:** \[3, 9, 1, 7\] da \[9, 7, 3, 1\].\
    **Para pensar:** ¿cuál es su costo? En el capítulo 11 lo vas a reconocer como el ordenamiento por selección.

3. **Fotos de familia.** Quieres una foto con cada orden posible de las personas en la fila. Escribe `permutations(text)` / `Permutations(text)`, donde cada letra del texto es una persona.

    **Recibe:** un texto.\
    **Devuelve:** la lista de todos los órdenes posibles de sus letras.\
    **Ejemplo:** para `"abc"` son seis: `abc`, `acb`, `bac`, `bca`, `cab` y `cba`.\
    **Pista:** cada letra puede ir primero; detrás va cada orden posible de las demás.\
    **Para pensar:** ¿cuántas fotos hacen falta para n personas?
