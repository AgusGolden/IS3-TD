# Ejercicio de motivación (inventado): motor de promociones

Una cadena de supermercados cambia sus promociones **todas las semanas**. Hoy cada promoción nueva es un `if` que agrega Sistemas y recién entra en el próximo despliegue. Marketing quiere **escribir las condiciones ella misma**, como texto, en un lenguaje simple:

```
es_socio
dia = 'martes' Y categorias INCLUYE 'bebidas'
total >= 100000 Y (medio_pago = 'debito' O medio_pago = 'transferencia')
(provincia = 'Neuquén' O provincia = 'Chubut') Y NO categorias INCLUYE 'almacen'
cantidad_items >= 24 Y total > 50000
```

**El lenguaje:**
- **Variables de la compra:** `total`, `cantidad_items`, `categorias` (un conjunto), `es_socio`, `provincia`, `medio_pago` y `dia`.
- **Valores:** números y textos entre comillas simples.
- **Comparaciones:** `=`, `!=`, `>`, `>=`, `<`, `<=`, y `INCLUYE` para conjuntos.
- **Operadores lógicos:** `Y`, `O`, `NO`, con la precedencia habitual (`NO` > `Y` > `O`) y paréntesis.

Requerimientos:

1. Las condiciones se **guardan como texto** y se evalúan contra cada compra.
2. Una regla nueva se **valida al cargarla**. Los errores de sintaxis se informan con la posición: paréntesis o comillas sin cerrar, variables desconocidas, operadores incompletos. Si hay un error, la regla no se guarda.
3. Una regla que **falla al evaluarse** (por ejemplo, `provincia > 3` compara un texto con un número) no debe romper la caja: se ignora y se avisa.
4. **Cómo se combinan los descuentos:**
   - las promociones **acumulables** se suman;
   - de las **no acumulables** se aplica solo la mejor;
   - el descuento total tiene un **tope del 35 %**.
5. Cada condición se interpreta muchas veces por día: no debería volver a analizarse el texto en cada compra.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Qué parte del problema **no** resuelve el patrón?
3. Diagrama de clases (árbol de expresiones).
4. Implementación en capas, con reglas válidas, reglas con errores de sintaxis y compras que prueben cada combinación de descuentos.
