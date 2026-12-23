# Capítulo 8: Tipos de datos abstractos — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter08/solutions/`](../python/src/dsa/chapter08/solutions/)
- Código en C#: [`csharp/src/Chapter08/Solutions/`](../csharp/src/Chapter08/Solutions/)

## 8.1 Qué es un TDA

1. **Un contador con límite.** Escribe la clase `BoundedCounter`: un contador que empieza en 0 y nunca pasa de un límite.

    **Se crea con:** el límite, que no puede ser negativo.\
    **Debe tener:** `increment()` / `Increment()`, que suma uno si hay espacio y devuelve `True` / `true` si lo hizo o `False` / `false` si ya estaba lleno; `reset()` / `Reset()`, que vuelve a 0, y `value` / `Value`, de solo lectura.\
    **Regla:** desde afuera de la clase nadie puede poner el contador en un valor fuera del rango.\
    **Ejemplo:** con límite 2, los dos primeros `increment` devuelven `True` / `true`, el tercero `False` / `false`, y el valor queda en 2.

Solución y pruebas en el repositorio: `solutions/section1.py` y `Solutions/Section1.cs`.

## 8.2 Escribir el contrato: el TDA Lista

1. **Funciones que solo conocen el contrato.** Escribe `index_of(items, target)` / `IndexOf(items, target)` y `remove_all(items, target)` / `RemoveAll(items, target)` usando **solo** las operaciones del TDA Lista.

    **Reciben:** una lista que cumpla el TDA y un valor.\
    **`index_of` / `IndexOf` devuelve:** la posición de la primera copia del valor, o −1 si no está.\
    **`remove_all` / `RemoveAll`:** quita todas las copias y devuelve cuántas quitó.\
    **Ejemplo:** en la lista `a`, `b`, `a`, `b`, la primera `b` está en la posición 1; quitar las `a` devuelve 2 y deja 2 elementos.\
    **Para comprobar:** pruébalas con las dos implementaciones de las secciones siguientes sin cambiar una línea.

## 8.3 Una implementación estática

1. **Insertar en medio.** Escribe `InsertableFixedList`, una subclase de `FixedList` con el método `insert(index, item)` / `Insert(index, item)`.

    **Recibe:** la posición donde va el elemento nuevo (de 0 al tamaño actual) y el elemento.\
    **Hace:** corre una casilla a la derecha los elementos desde `index` y pone el nuevo en el hueco. Si la lista está llena o la posición no es válida, lanza una excepción.\
    **Ejemplo:** en la lista `a`, `c`, insertar `b` en la posición 1 deja `a`, `b`, `c`.\
    **Para pensar:** ¿cuál es su costo?

Solución y pruebas en el repositorio: `solutions/section3.py` y `Solutions/Section3.cs`.

## 8.4 Una implementación dinámica: el arreglo que crece

1. **Crecer de a uno.** Escribe `copies_growing_by_one(n)` / `CopiesGrowingByOne(n)`, que cuente cuántas copias hace un arreglo que crece de a **una** casilla cada vez que se llena.

    **Recibe:** cuántos elementos se agregan.\
    **Devuelve:** el total de elementos copiados.\
    **Ejemplo:** para 1000 devuelve 499 500.\
    **Respuesta esperada:** cómo se compara con `DynamicArray`, que duplica su capacidad, para n = 1000 y n = 1 000 000.

2. **Un arreglo que se encoge.** Escribe `ShrinkingArray`, una subclase de `DynamicArray` que reduce su capacidad a la mitad cuando queda ocupada solo una cuarta parte.

    **Debe cambiar:** solo `remove_at` / `RemoveAt`; lo demás se hereda.\
    **Para pensar:** ¿por qué no conviene reducirla apenas queda a la mitad? Piensa en qué pasa si alguien agrega y quita un elemento una y otra vez justo en ese borde.

## 8.5 Invariantes: el TDA Fracción

1. **Restar y dividir.** Escribe `subtract(a, b)` / `Subtract(a, b)` y `divide(a, b)` / `Divide(a, b)` usando solo las operaciones públicas de `Fraction`.

    **Reciben:** dos fracciones.\
    **Devuelven:** una fracción nueva, simplificada.\
    **Errores:** dividir entre una fracción igual a 0 lanza una excepción.\
    **Ejemplo:** 1/2 − 1/3 = 1/6; 1/2 ÷ 1/4 = 2/1.\
    **Pista:** restar es sumar el opuesto, y dividir es multiplicar por la fracción dada vuelta.

2. **La serie armónica, exacta.** Escribe `harmonic(n)` / `Harmonic(n)`.

    **Recibe:** un entero n ≥ 1.\
    **Devuelve:** la suma 1/1 + 1/2 + … + 1/n como fracción exacta.\
    **Ejemplo:** para n = 4 devuelve 25/12.\
    **Ojo, en C#:** los denominadores crecen muy rápido. Con `long`, el resultado es exacto hasta n = 43, y desde n = 44 se lanza `OverflowException`.

## 8.6 Los TDA de tu lenguaje

1. **Un adaptador.** Escribe `SequenceView`, que hereda de `Sequence` (Python) / `ReadOnlyListView<T>`, que implementa `IReadOnlyList<T>` (C#): un adaptador que envuelve cualquier implementación de `ListADT` / `IListAdt<T>` para que funcione con las herramientas del lenguaje.

    **Se crea con:** una lista que cumpla el TDA.\
    **Debe permitir:** `len(view)`, `view[i]`, recorrerla con `for` y preguntar `x in view` (Python) / `view.Count`, `view[i]`, recorrerla con `foreach` y usar LINQ, como `view.Contains(x)` (C#).\
    **Pista:** solo hace falta traducir dos o tres operaciones; el resto lo da `Sequence` (Python) / la interfaz y LINQ (C#).

Solución y pruebas en el repositorio: `solutions/section6.py` y `Solutions/Section6.cs`.

## 8.7 Desafíos del final del capítulo

1. **Polinomios.** Escribe el TDA `Polynomial`.

    **Se crea con:** la lista de coeficientes, del término independiente hacia arriba: \[1, 0, 3\] es 1 + 3x². Por dentro no guarda ceros al final.\
    **Debe tener:** `degree` / `Degree`; `evaluate(x)` / `Evaluate(x)`, con la regla de Horner; suma, multiplicación e igualdad.\
    **Ejemplo:** 1 + 3x² tiene grado 2 y vale 13 en x = 2. Sumarle x da 1 + x + 3x².

2. **Hora del día.** Escribe el TDA `ClockTime`, de 00:00 a 23:59.

    **Se crea con:** las horas y los minutos.\
    **Debe tener:** `hours` / `Hours`, `minutes` / `Minutes` y `add_minutes(amount)` / `AddMinutes(amount)`, que devuelve una hora nueva y da la vuelta a la medianoche. Al convertirla a texto se ve como `HH:MM`.\
    **Ejemplo:** 23:50 más 20 minutos da `00:10`.\
    **Pista:** por dentro guarda un solo número, los minutos desde la medianoche, aunque por fuera muestre horas y minutos. Esa es la gracia del encapsulamiento.
