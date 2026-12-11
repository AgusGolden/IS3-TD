# Ejercicio de motivación (inventado): venta de entradas de un estadio

Un club quiere vender entradas numeradas para su estadio de **24.100 butacas**, repartidas en cinco sectores:

| Sector | Precio base | Techado | Beneficios | Filas × butacas |
|---|---|---|---|---|
| Palco VIP | $ 120.000 | sí | catering, estacionamiento, acceso preferencial | 4 × 25 |
| Platea techada | $ 45.000 | sí | asiento numerado, techo | 30 × 150 |
| Platea descubierta | $ 32.000 | no | asiento numerado | 30 × 150 |
| Popular local | $ 12.000 | no | — | 40 × 300 |
| Popular visitante | $ 12.000 | no | — | 20 × 150 |

Cada sector tiene además un **plano de visión**: la imagen de cómo se ve la cancha desde ahí, que la app muestra al elegir la butaca. Es un recurso **pesado** (2 KB por sector en este ejercicio; en la realidad, mucho más).

Requerimientos:

1. El sistema tiene en memoria **todas las butacas** del estadio, para mostrar el mapa y la ocupación.
2. De cada butaca importa su **sector**, su **fila**, su **número** y si está **vendida**.
3. El **precio** de una butaca depende de:
   - el precio base del sector;
   - el **evento**: una fecha de liga ×1, un clásico ×1,5;
   - la **fila**: las 5 primeras de cada sector tienen un 25 % de recargo.
4. No se puede vender dos veces la misma butaca, ni una que no existe. En la venta general se toman las primeras libres, y se rechaza si no alcanzan.
5. Se informa la recaudación del evento y la ocupación por sector.

Un primer prototipo, en el que cada butaca guardaba **todos** los datos de su sector, usó más de **50 MB** solo para el mapa. Con varios eventos abiertos a la vez, el servidor se quedó sin memoria.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Qué estado es intrínseco y cuál extrínseco?
3. Diagrama de clases.
4. Implementación en capas que **mida** la memoria con y sin el patrón.
