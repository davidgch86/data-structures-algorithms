# Capítulo 7: Algoritmos probabilísticos — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter07/solutions/`](../python/src/dsa/chapter07/solutions/)
- Código en C#: [`csharp/src/Chapter07/Solutions/`](../csharp/src/Chapter07/Solutions/)

## 7.1 El azar como herramienta

1. **Dos dados.** Escribe `two_dice_counts(rolls, rng)` / `TwoDiceCounts(rolls, rng)`, que lance dos dados muchas veces y cuente cuántas veces sale cada suma.

    **Recibe:** cuántos lanzamientos hacer y el generador de números al azar.\
    **Devuelve:** un diccionario que va de cada suma, de 2 a 12, a cuántas veces salió.\
    **Ejemplo:** con 36 000 lanzamientos, el 7 sale unas 6000 veces y el 2 y el 12, unas 1000.\
    **Para pensar:** ¿por qué el 7 sale más que las demás sumas?

2. **Barajar sin favoritos.** Escribe `fisher_yates(values, rng)` / `FisherYates(values, rng)`, que desordene una lista al azar de modo que todos los órdenes sean igual de probables.

    **Recibe:** una lista y el generador.\
    **Devuelve:** una copia desordenada; la lista original no cambia.\
    **Pista:** recorre la lista de atrás hacia adelante e intercambia cada posición i con una posición al azar entre 0 e i, incluida la i.

## 7.2 Algoritmos numéricos: estimar π a dardazos

1. **Áreas al azar.** Escribe `estimate_integral(f, a, b, samples, rng)` / `EstimateIntegral(f, a, b, samples, rng)`, que estime el área bajo una función entre a y b.

    **Recibe:** la función, los límites a y b, cuántos puntos al azar usar y el generador.\
    **Devuelve:** el promedio de f en los puntos al azar, multiplicado por el ancho (b − a).\
    **Ejemplo:** para x² entre 0 y 3, con 100 000 puntos, da cerca de 9, que es el área exacta.

2. **¿Cuánto baja el error?** Escribe `pi_errors(sizes, rng)` / `PiErrors(sizes, rng)`, que mida qué tan lejos queda `estimate_pi` / `EstimatePi` del valor real de π.

    **Recibe:** una lista de cantidades de dardos y el generador.\
    **Devuelve:** una lista con el error, en valor absoluto, para cada cantidad.\
    **Respuesta esperada:** cuánto baja el error, más o menos, al multiplicar los dardos por 100. Prueba con 100, 10 000 y 1 000 000.

## 7.3 Algoritmos de Montecarlo: ¿este número es primo?

1. **La prueba de Fermat.** Escribe `fermat_test(n, rounds, rng)` / `FermatTest(n, rounds, rng)`, una prueba de primalidad más simple que Miller–Rabin: n es probablemente primo si aⁿ⁻¹ mod n = 1 para varios a al azar.

    **Recibe:** el número, cuántas rondas hacer y el generador.\
    **Devuelve:** `True` / `true` si n pasó todas las rondas.\
    **Ejemplo:** 97 la pasa siempre, porque es primo.\
    **Para comprobar:** que los **números de Carmichael**, como 561 = 3 · 11 · 17, a veces la engañan, y que Miller–Rabin no.

2. **¿Está bien multiplicada?** Escribe `freivalds(a, b, c, rounds, rng)` / `Freivalds(a, b, c, rounds, rng)`, que revise si el producto de las matrices a y b es c sin multiplicarlas.

    **Recibe:** tres matrices cuadradas, cuántas rondas hacer y el generador.\
    **Devuelve:** `False` / `false` si encontró una prueba de que a · b no es c, y `True` / `true` si no la encontró.\
    **Ejemplo:** con a = \[\[1, 2\], \[3, 4\]\] y b = \[\[5, 6\], \[7, 8\]\], la matriz \[\[19, 22\], \[43, 50\]\] da `True` / `true`; si cambias el 50 por 51, `False` / `false` casi siempre.\
    **Pista:** en cada ronda, multiplica los dos lados por un vector de ceros y unos al azar: a · (b · v) contra c · v. Cada ronda cuesta O(n²), contra O(n³) de multiplicar las matrices.

## 7.4 Algoritmos de Las Vegas: las n reinas al azar

1. **¿Cuántos intentos hacen falta?** Escribe `average_attempts(n, trials, rng)` / `AverageAttempts(n, trials, rng)`, que corra `solve_queens` / `SolveQueens` varias veces.

    **Recibe:** el tamaño del tablero, cuántas veces correrlo y el generador.\
    **Devuelve:** el promedio de intentos que necesitó.\
    **Respuesta esperada:** el promedio para 8, 10 y 12 reinas, y cómo crece. Para 8 reinas sale alrededor de 7.

2. **Encontrar el repetido.** Escribe `find_repeated(values, rng)` / `FindRepeated(values, rng)` para una lista donde la mitad de los valores son iguales.

    **Recibe:** la lista y el generador.\
    **Devuelve:** el valor repetido, escogiendo pares de posiciones distintas al azar hasta que dos coincidan.\
    **Ejemplo:** para \[1, 2, 1, 3, 1, 4, 1, 5\] devuelve 1.\
    **Para pensar:** ¿cuántos intentos hacen falta en promedio?

## 7.5 El pivote aleatorio: encontrar la mediana

1. **La mediana.** Escribe `median(values, rng)` / `Median(values, rng)` con quickselect.

    **Recibe:** una lista de números y el generador.\
    **Devuelve:** el valor del medio; si la cantidad de valores es par, el promedio de los dos del medio.\
    **Ejemplo:** para \[7, 1, 5\] devuelve 5; para \[7, 1, 5, 3\], 4.

2. **Quicksort al azar.** Escribe `randomized_quicksort(values, rng)` / `RandomizedQuicksort(values, rng)`.

    **Recibe:** una lista y el generador.\
    **Devuelve:** una lista nueva, ordenada.\
    **Ejemplo:** \[5, 1, 4, 1, 3\] da \[1, 1, 3, 4, 5\].\
    **Pista:** separa los valores en menores, iguales y mayores que un pivote al azar, ordena los menores y los mayores con recursión y júntalos.

## 7.6 Desafíos del final del capítulo

1. **Dos pasteles el mismo día.** En una oficina se celebra cada cumpleaños. Escribe `birthday_probability(people, trials, rng)` / `BirthdayProbability(people, trials, rng)`.

    **Recibe:** cuántas personas hay en el grupo, cuántos grupos simular y el generador.\
    **Devuelve:** la parte de los grupos simulados donde al menos dos personas cumplen el mismo día, un número entre 0 y 1.\
    **Respuesta esperada:** desde qué tamaño de grupo es más probable que pase que que no pase. Anota tu apuesta antes de correrlo.

2. **Ganadores de una rifa sin lista.** Los participantes van pasando de uno en uno, nadie sabe cuántos serán y no puedes guardarlos a todos. Escribe `reservoir_sample(stream, k, rng)` / `ReservoirSample(stream, k, rng)`.

    **Recibe:** la secuencia de participantes, que solo se puede recorrer una vez, cuántos ganadores escoger y el generador.\
    **Devuelve:** una lista con k ganadores, donde cada participante tuvo la misma oportunidad.\
    **Pista:** guarda los primeros k. Al participante número i (contando desde 1) déjalo entrar con probabilidad k / i, en lugar de uno de los guardados escogido al azar.

3. **La caja del premio.** En una feria hay tres cajas cerradas y solo una tiene premio. Eliges una; el encargado, que sabe dónde está el premio, abre otra que está vacía y te deja cambiar de caja. Es el famoso problema de Monty Hall. Escribe `monty_hall(trials, switch, rng)` / `MontyHall(trials, switchDoor, rng)`.

    **Recibe:** cuántas partidas simular, si el jugador siempre cambia de caja o siempre se queda, y el generador.\
    **Devuelve:** la parte de las partidas que gana, entre 0 y 1.\
    **Respuesta esperada:** qué conviene, quedarse o cambiar, y con qué probabilidad se gana en cada caso.
