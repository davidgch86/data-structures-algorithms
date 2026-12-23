# Capítulo 16: Cadenas, compresión y criptografía — ejercicios

Cada sección del capítulo tiene sus ejercicios de práctica. Intenta resolverlos antes de mirar la solución.

Soluciones:

- Código en Python: [`python/src/dsa/chapter16/solutions/`](../python/src/dsa/chapter16/solutions/)
- Código en C#: [`csharp/src/Chapter16/Solutions/`](../csharp/src/Chapter16/Solutions/)

## 16.1 Cadenas y la búsqueda ingenua

1. **Apariciones que se traslapan.** Escribe `count_overlapping(text, pattern)` / `CountOverlapping(text, pattern)`.

    **Recibe:** un texto y un patrón que no está vacío.\
    **Devuelve:** cuántas veces aparece el patrón, aunque las apariciones se traslapen.\
    **Ejemplo:** `"aaa"` contiene dos veces `"aa"`, y `"banana"` contiene dos veces `"ana"`.

2. **Frases palíndromas.** Escribe `is_palindrome(phrase)` / `IsPalindrome(phrase)`.

    **Recibe:** una frase.\
    **Devuelve:** `True` / `true` si se lee igual en los dos sentidos, sin tomar en cuenta mayúsculas, espacios, signos ni tildes.\
    **Ejemplo:** «Dábale arroz a la zorra el abad» es un palíndromo; «hola», no.\
    **Pista:** primero deja solo las letras, en minúscula y sin tilde; después compara.

## 16.2 Knuth-Morris-Pratt: buscar sin retroceder

1. **El dibujo del papel tapiz.** Un papel tapiz repite el mismo dibujo una y otra vez. Escribe `shortest_period(text)` / `ShortestPeriod(text)`.

    **Recibe:** un texto que no está vacío.\
    **Devuelve:** el largo del pedazo más corto que, repetido un número entero de veces, forma todo el texto. Si no hay ninguno más corto, el largo del texto.\
    **Ejemplo:** `"solsolsol"` devuelve 3; `"solsolso"` devuelve 8.\
    **Pista:** usa el último valor de la tabla de prefijos de KMP.

2. **El borde más largo.** Escribe `longest_border(text)` / `LongestBorder(text)`.

    **Recibe:** un texto.\
    **Devuelve:** el borde más largo: el prefijo más largo, sin ser todo el texto, que también es sufijo. Si no hay, un texto vacío.\
    **Ejemplo:** `"abacaba"` devuelve `"aba"`; `"abc"`, `""`.

## 16.3 Compresión por longitud de racha

1. **Imágenes en blanco y negro.** Una fila de una imagen en blanco y negro es una cadena de 0 y 1. Escribe `rle_bits(row)` / `RleBits(row)`.

    **Recibe:** una cadena de 0 y 1.\
    **Devuelve:** solo los largos de las rachas, alternando, y empezando siempre por una racha de 0, que puede medir 0.\
    **Ejemplo:** `"0011100"` devuelve \[2, 3, 2\]; `"110"` devuelve \[0, 2, 1\].\
    **Para pensar:** ¿por qué no hace falta guardar si cada racha es de 0 o de 1?

2. **¿Ayudó o estorbó?** Escribe `rle_ratio(text, encoded)` / `RleRatio(text, encoded)`.

    **Recibe:** un texto y su versión comprimida con `rle_encode` / `RleEncode`.\
    **Devuelve:** el tamaño comprimido dividido entre el original. Menos de 1 significa que se achicó.\
    **Ejemplo:** `"aaaaaaaabbbb"` se comprime a `"8a4b"`, una razón de 1/3; `"abcd"` se convierte en `"1a1b1c1d"`, una razón de 2.\
    **Para probar:** busca tus propios textos donde RLE ayude y donde estorbe.

## 16.4 Códigos de Huffman

1. **Bits por letra.** Escribe `average_bits(text, codes)` / `AverageBits(text, codes)`.

    **Recibe:** un texto y un código para cada una de sus letras.\
    **Devuelve:** cuántos bits se usan, en promedio, por cada letra del texto.\
    **Ejemplo:** con `"abracadabra"` y los códigos de Huffman de esta sección devuelve 23/11, unos 2,09 bits por letra en vez de 8.

2. **Ningún código es el inicio de otro.** Escribe `is_prefix_free(codes)` / `IsPrefixFree(codes)`.

    **Recibe:** un diccionario que va de cada letra a su código (Python) / una colección con los códigos (C#).\
    **Devuelve:** `True` / `true` si ningún código es el inicio de otro.\
    **Ejemplo:** `0`, `10` y `11` sí cumplen; `0` y `01` no.\
    **Pista:** si ordenas los códigos, basta con comparar vecinos.

## 16.5 Criptografía clásica: César y Vigenère

1. **ROT13.** Escribe `rot13(text)` / `Rot13(text)`: César con corrimiento 13.

    **Recibe:** un texto.\
    **Devuelve:** el texto cifrado. Las letras que no son de la A a la Z quedan igual.\
    **Ejemplo:** `"Hola"` devuelve `"Ubyn"`.\
    **Para pensar:** ¿por qué aplicarlo dos veces devuelve el original?

2. **Frecuencia de letras.** Escribe `letter_frequencies(text)` / `LetterFrequencies(text)`.

    **Recibe:** un texto.\
    **Devuelve:** un diccionario con las 26 letras de la A a la Z, en mayúscula, y la proporción de cada una entre las letras del texto.\
    **Ejemplo:** en `"Casa"`, la A vale 0,5, la C y la S 0,25, y las demás 0.\
    **Para probar:** compara un texto largo en español con otro en inglés. ¿Cuáles letras cambian más?

## 16.7 Desafíos del final del capítulo

1. **Romper César.** Escribe `break_caesar(secret)` / `BreakCaesar(secret)`.

    **Recibe:** un mensaje en español cifrado con César.\
    **Devuelve:** el corrimiento que se usó, de 0 a 25.\
    **Ejemplo:** `"uvz cltvz lu sh lzahjpvu jluayhs h shz vjov"` devuelve 7.\
    **Pista:** prueba los 26 corrimientos y quédate con el que produce más letras comunes del español: E, A, O, S, R y N.

2. **Rotaciones.** Escribe `is_rotation(a, b)` / `IsRotation(a, b)`.

    **Recibe:** dos textos.\
    **Devuelve:** `True` / `true` si b se obtiene rotando a: pasando letras del inicio al final.\
    **Ejemplo:** `"lavida"` e `"idalav"` sí; `"lavida"` y `"lavdia"`, no.\
    **Pista:** busca b dentro de a + a con KMP. ¿Qué pasa si los largos son distintos?

3. **Rabin-Karp.** Escribe `rabin_karp(text, pattern)` / `RabinKarp(text, pattern)`.

    **Recibe:** un texto y un patrón.\
    **Devuelve:** las posiciones donde empieza el patrón, como `kmp_search` / `KmpSearch`.\
    **Regla:** compara el hash del patrón con el hash de cada ventana del texto, y solo si coinciden compara letra por letra.\
    **Ejemplo:** `"ana"` en `"banana"` devuelve \[1, 3\].\
    **Pista:** el truco es actualizar el hash de la ventana en O(1) al deslizarla, con la misma idea del hash polinomial del capítulo 13.
