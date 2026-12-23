# Capítulo 4: respuestas de las preguntas sin código

## 4.1, pregunta 2

Con monedas de 1, 7 y 10, el monto más pequeño en que la regla voraz falla es **14**. La regla voraz entrega 10 + 1 + 1 + 1 + 1, cinco monedas, pero 7 + 7 son solo dos. Puedes comprobarlo con `first_greedy_failure([1, 7, 10], 100)` de la sección 4.4, que devuelve 14.

## 4.8, desafío 3

El sistema de monedas y billetes de Costa Rica (₡5, ₡10, ₡25, ₡50, ₡100, ₡500, ₡1 000, ₡2 000, ₡5 000, ₡10 000, ₡20 000 y ₡50 000) es **canónico**: para todos los montos múltiplos de 5 hasta ₡100 000, la regla voraz entrega la menor cantidad de piezas. Con `min_coins` la búsqueda es lenta para montos grandes; en el capítulo 6 vas a ver cómo la programación dinámica hace esta comprobación en un instante.
