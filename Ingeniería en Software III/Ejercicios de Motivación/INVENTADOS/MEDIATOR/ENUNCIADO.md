# Ejercicio de motivación (inventado): subastas online

Una casa de remates arma subastas online por lote. En la sala de cada lote participan:

- **Postores humanos:** ofertan cuando quieren.
- **Postores automáticos:** el usuario fija un **tope**, y cada vez que lo superan el sistema contraoferta **solo** por el mínimo permitido, hasta ese tope.
- **Auditoría:** no oferta, pero tiene que enterarse de **todo** lo que pasa en la sala, incluidas las ofertas rechazadas.

Reglas:

1. La primera oferta tiene que ser al menos el **precio base**. Cada oferta siguiente tiene que superar a la mejor por un **incremento mínimo**: el 5 %, redondeado hacia arriba a $ 100, y nunca menos de $ 1.000.
2. Quien tiene la mejor oferta **no puede volver a ofertar** contra sí mismo.
3. El postor tiene que tener depositado como **garantía** al menos el 10 % de lo que oferta.
4. **Anti-francotirador:** una oferta aceptada en el **último minuto** extiende el cierre **2 minutos**.
5. Después del cierre no se aceptan ofertas. No se puede cerrar antes de hora.
6. **Avisos:**
   - cuando entra una oferta, se avisa al que quedó **superado** (con el mínimo para volver) y a los demás postores;
   - al cerrar, se avisa a cada uno si **ganó** o **perdió**.
7. Dos postores automáticos pueden entrar en una "guerra" de contraofertas; tiene que resolverse sola y **en orden**.

Un primer diseño hacía que cada postor tuviera la lista de los demás para avisarles. Cada regla nueva (la garantía, el anti-francotirador) obligaba a modificar a **todos** los tipos de postor. Y con dos automáticos, los avisos llegaban desordenados.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿En qué se diferencia de Observer?
3. Diagrama de clases.
4. Implementación en capas, con una línea de tiempo simulada que pruebe cada regla.
