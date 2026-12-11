# Ejercicio de motivación (inventado): armado de PCs a medida

Una casa de computación arma equipos con componentes de su catálogo: procesador, placa madre, memorias, discos, placa de video, fuente y gabinete.

Requerimientos:

1. **Tres equipos estándar** que se venden todo el tiempo: *Oficina*, *Gamer* y *Workstation*. Cada uno tiene una receta fija de componentes.
2. **Equipos a medida:** el vendedor elige pieza por pieza. Algunas piezas son **opcionales** (la placa de video) y otras se pueden **repetir** (memorias, discos).
3. **El mismo proceso de armado tiene que poder producir dos cosas distintas:**
   - la **computadora armada**, con su ficha técnica;
   - un **presupuesto** para el cliente, con las piezas repetidas agrupadas, el costo de armado y el IVA.
4. **Antes de entregar cualquiera de los dos se valida la compatibilidad**, y se informan *todos* los problemas juntos:
   - el socket del procesador coincide con el de la placa;
   - la memoria es del tipo que usa la placa (DDR4 o DDR5) y no hay más módulos que ranuras;
   - no hay más discos que bahías en el gabinete;
   - si el procesador no tiene gráfica integrada, hay placa de video;
   - la fuente supera en un 30 % el consumo total;
   - están todas las piezas obligatorias.
5. Una computadora ya armada **no se modifica**.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? Identificar cada participante.
3. Diagrama de clases.
4. Implementación en capas, con casos de prueba de las recetas, del armado a medida y de cada regla de compatibilidad.
