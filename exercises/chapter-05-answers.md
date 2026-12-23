# Capítulo 5: respuestas de las preguntas sin código

## 5.4, pregunta 1

Para 64 discos hacen falta 2⁶⁴ − 1 = 18 446 744 073 709 551 615 movimientos. A un movimiento por segundo son unos **585 mil millones de años**, más de 40 veces la edad del universo.

## 5.6, pregunta 2

Para fib(10), la versión sin memoria se llama 1 vez con 10, 1 con 9, 2 con 8, 3 con 7, 5 con 6, 8 con 5, 13 con 4, 21 con 3, 34 con 2, 55 con 1 y 34 con 0. Los conteos forman la propia sucesión de Fibonacci: el subproblema fib(k) se resuelve fib(n − k + 1) veces.

## 5.7, pregunta 1

(a) T(n) = 4 T(n / 2) + n. Aquí a = 4, b = 2 y n^(log₂ 4) = n². Como f(n) = n crece más lento que n², ganan las hojas: **O(n²)**.

(b) T(n) = 2 T(n / 2) + n². Aquí n^(log₂ 2) = n. Como f(n) = n² crece más rápido, gana la raíz: **O(n²)**.

(c) T(n) = T(n / 2) + n. Aquí n^(log₂ 1) = n⁰ = 1. Como f(n) = n crece más rápido, gana la raíz: **O(n)**. Intuición: n + n/2 + n/4 + … es menos de 2n.

## 5.7, pregunta 2

La recurrencia es T(n) = 3 T(n / 3) + c · n. Con a = 3 y b = 3, n^(log₃ 3) = n, igual que f(n): empate, así que el costo es **O(n log n)**, el mismo que merge sort con mitades.
