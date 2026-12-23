# Capítulo 1: Tu caja de herramientas — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Python: [`python/src/dsa/chapter01/solutions/`](../python/src/dsa/chapter01/solutions/)
- C#: [`csharp/src/Chapter01/Solutions/`](../csharp/src/Chapter01/Solutions/)

Cada solución tiene pruebas en `python/tests/chapter01/test_solutions.py` y `csharp/tests/Chapter01.Tests/SolutionsTests.cs`.

## 1.3 Valores, decisiones y ciclos

1. **FizzBuzz.** En una ronda de amigos se cuenta en voz alta, pero quien cae en un múltiplo de 3 dice «Fizz», en uno de 5 dice «Buzz» y en uno de los dos dice «FizzBuzz». Escribe `fizzbuzz(n)` / `FizzBuzz(n)`, que anote todo lo que se oye al contar del 1 al n.

    **Recibe:** un entero n, de 1 en adelante.\
    **Devuelve:** una lista de textos, en orden: el número escrito como texto, o la palabra que lo reemplaza.\
    **Ejemplo:** para 15, la lista empieza con `"1"`, `"2"`, `"Fizz"`, `"4"`, `"Buzz"` y termina con `"FizzBuzz"`.\
    **Pista:** revisa primero el caso de los múltiplos de 3 y de 5 a la vez; si no, nunca llegarías a decir «FizzBuzz».

2. **Sumar los dígitos.** Escribe `sum_digits(n)` / `SumDigits(n)`, que sume los dígitos de un número entero sin convertirlo a texto.

    **Recibe:** un entero.\
    **Devuelve:** la suma de sus dígitos.\
    **Ejemplo:** para 4096 devuelve 19, porque 4 + 0 + 9 + 6 = 19.\
    **Pista:** `n % 10` es el último dígito, y la división entera entre 10 lo quita. Repite hasta que el número llegue a 0.

3. **¿Año bisiesto?** Un sistema de planillas necesita saber si febrero tiene 29 días. Los años divisibles entre 4 son bisiestos, pero los que terminan un siglo (divisibles entre 100) solo lo son si también se dividen entre 400. Escribe `is_leap_year(year)` / `IsLeapYear(year)`.

    **Recibe:** el año, como entero.\
    **Devuelve:** `True` / `true` si es bisiesto y `False` / `false` si no.\
    **Ejemplo:** 2024 y 2000 son bisiestos; 1900 no.

## 1.4 Las colecciones que ya traen los lenguajes

1. **El plato más vendido.** Una cafetería anota cada plato que vende. Escribe `most_frequent(words)` / `MostFrequent(words)`, que diga cuál se vendió más.

    **Recibe:** la lista de palabras anotadas, con al menos una.\
    **Devuelve:** la palabra que más se repite. En un empate gana la que se anotó primero.\
    **Ejemplo:** para `arroz`, `café`, `arroz`, `pinto` y `café` devuelve `arroz`: empata con `café`, pero se anotó antes.\
    **Pista:** usa un diccionario para contar y después recorre la lista original para escoger la ganadora.

2. **Invitados repetidos.** A una lista de invitados le agregaron nombres dos veces. Escribe `dedupe_keep_order(items)` / `DedupeKeepOrder(items)`, que deje cada nombre una sola vez.

    **Recibe:** una lista de elementos, con o sin repetidos.\
    **Devuelve:** una lista nueva con cada elemento una vez, en el orden en que apareció por primera vez. A diferencia de `unique_sorted` / `UniqueSorted`, no la ordena.\
    **Ejemplo:** `Ana`, `Luis`, `Ana`, `Sofía`, `Luis` da `Ana`, `Luis`, `Sofía`.\
    **Pista:** usa un conjunto para recordar lo que ya viste.

3. **Invertir un diccionario.** Escribe `invert(mapping)` / `Invert(mapping)`, que dé vuelta un diccionario: los valores pasan a ser claves.

    **Recibe:** un diccionario.\
    **Devuelve:** un diccionario nuevo donde cada valor original apunta a la lista de claves que lo tenían, en el orden en que aparecieron.\
    **Ejemplo:** `{"Ana": "B", "Luis": "A", "Sofía": "B"}` da `{"B": ["Ana", "Sofía"], "A": ["Luis"]}`.

## 1.5 Clases, interfaces y genéricos

1. **Una figura nueva.** Crea la figura `Square` (cuadrado), que guarda su lado y calcula su área como las demás figuras de esta sección. Después pásala a `total_area` / `TotalArea` junto con otras figuras.

    **Lo que debe pasar:** `total_area` / `TotalArea` la acepta sin cambiar ni una línea de esa función.\
    **Ejemplo:** un cuadrado de lado 3 tiene área 9.

2. **El último, o uno por defecto.** Escribe la función genérica `last_or_default(items, default)` / `LastOrDefault(items, defaultValue)`, que sirva para listas de cualquier tipo.

    **Recibe:** una lista y un valor por defecto del mismo tipo que sus elementos.\
    **Devuelve:** el último elemento de la lista, o el valor por defecto si la lista está vacía.\
    **Ejemplo:** con \[3, 7, 9\] y 0 devuelve 9; con una lista vacía y 0 devuelve 0.

3. **Contador de la entrada.** En la entrada de un evento cuentan a la gente con un contador de clics. Escribe la clase `TallyCounter`, que empieza en 0.

    **Debe tener:** `click()` / `Click()`, que suma uno; `reset()` / `Reset()`, que vuelve a cero, y `count` / `Count`, que dice cuántos van.\
    **Regla:** nadie de afuera puede cambiar el conteo directamente; solo se puede leer.\
    **Ejemplo:** después de tres clics, `count` / `Count` vale 3; después de `reset()` / `Reset()`, vale 0.

## 1.6 Recorrer datos: iteradores

1. **Cuadrados perfectos.** Escribe el iterador `squares(limit)` / `Squares(limit)`, que vaya entregando los cuadrados perfectos.

    **Recibe:** un número límite.\
    **Entrega:** 1, 4, 9, 16… uno por uno, mientras no pasen de `limit`.\
    **Ejemplo:** para 30 entrega 1, 4, 9, 16 y 25.

2. **En grupos.** Escribe el iterador `chunked(items, size)` / `Chunked(items, size)`, que parta una secuencia en grupos.

    **Recibe:** una secuencia y el tamaño de cada grupo.\
    **Entrega:** listas de `size` elementos, en orden; la última puede quedar más corta.\
    **Ejemplo:** los números del 0 al 6 en grupos de 3 dan \[0, 1, 2\], \[3, 4, 5\] y \[6\].

## 1.7 Cuando algo sale mal: excepciones

1. **Leer una edad.** Escribe `parse_age(text)` / `ParseAge(text)`, que convierta lo que alguien escribió en un formulario en una edad.

    **Recibe:** un texto, que puede traer espacios alrededor.\
    **Devuelve:** la edad como entero.\
    **Errores:** si el texto no es un número, o si la edad no está entre 0 y 150, lanza una excepción con un mensaje claro.\
    **Ejemplo:** `" 42 "` da 42; `"abc"` y `"200"` lanzan una excepción.

2. **Transferir sin perder plata.** Escribe `transfer(source, target, amount)` / `Transfer(source, target, amount)`, que pase dinero de una cuenta a otra usando las operaciones de `BankAccount`.

    **Recibe:** la cuenta de origen, la de destino y el monto.\
    **Regla:** si la transferencia falla (por ejemplo, porque no hay saldo), ninguna de las dos cuentas cambia, y el error llega a quien llamó.\
    **Pista:** piensa en el orden de las dos operaciones: ¿cuál de ellas puede fallar?

## 1.8 Pruebas automáticas: tu red de seguridad

1. **Probar los años bisiestos.** Escribe al menos cuatro pruebas para tu función `is_leap_year` / `IsLeapYear` de la sección 1.3.

    **Qué probar:** un año divisible entre 4 (2024), uno divisible entre 100 pero no entre 400 (1900), uno divisible entre 400 (2000) y algunos años comunes.\
    **Después:** rompe la función a propósito, por ejemplo borrando la regla del 400, y comprueba que alguna prueba falle.\
    **Para pensar:** que pasen unas pocas pruebas no demuestra que la función sea correcta, solo que funciona en esos casos. Por eso conviene escoger bien los bordes.

Solución en el repositorio: `tests/chapter01/test_leap_year.py` y `Chapter01.Tests/LeapYearTests.cs`.

## 1.9 Desafíos del final del capítulo

1. **Boletas de notas.** Escribe un programa que imprima la boleta de un grupo de estudiantes.

    **Recibe:** una lista de estudiantes, cada uno con su nombre y sus notas.\
    **Muestra:** una línea por estudiante con su promedio y su resultado según `grade_label` / `GradeLabel`. Al final, cuántos estudiantes quedaron en cada resultado, contados con un diccionario.

2. **Tu primera colección.** Escribe la clase `Bag` (bolsa), que guarda elementos con repetidos y sabe cuántas veces está cada uno. Escribe sus pruebas antes que la clase.

    **Debe tener:** `add(item)` / `Add(item)`; `count(item)` / `Count(item)`, que dice cuántas veces está un elemento (0 si no está); el total de elementos, y poder recorrerse con `for` / `foreach`.\
    **Ejemplo:** después de agregar `a`, `b` y `a`, `a` está 2 veces, `c` 0 veces y el total es 3.

3. **Detective de errores.** Toma cualquier función de este capítulo, introdúcele un error pequeño (cambia un `>=` por `>`, o un `+= 1` por `+= 2`) y corre las pruebas.

    **Respuesta esperada:** si alguna prueba detectó el error. Si ninguna lo hizo, escribe la prueba que faltaba y comprueba que ahora sí falla.

Los desafíos no tienen una única solución, así que el repositorio no trae la respuesta: las pruebas que escribas son tu forma de saber si quedaron bien.
