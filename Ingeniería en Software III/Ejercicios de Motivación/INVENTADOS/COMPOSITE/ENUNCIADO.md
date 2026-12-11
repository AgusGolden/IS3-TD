# Ejercicio de motivación (inventado): kits de insumos informáticos

Una tienda de insumos informáticos vende **productos sueltos** (teclado, mouse, monitor, cables...) y **kits**.

Un kit agrupa productos **y también otros kits**, cada uno con su cantidad. Por ejemplo:

- *Combo periféricos* = teclado + mouse, con 10 % de descuento.
- *Kit home office* = combo periféricos + monitor + 2 cables HDMI + combo videollamada, con 8 % de descuento.
- *Kit aula* = 3 kits home office + 1 hub USB, con 12 % de descuento.

Requerimientos:

1. El **precio** de un kit es la suma de sus componentes por su cantidad, menos su descuento. Los descuentos se **acumulan por nivel**. El descuento de un kit va de 0 % a menos de 50 %.
2. El **peso** de un kit (para el envío) es la suma del peso de sus componentes. El envío cuesta un fijo más un importe por kg.
3. El **stock disponible** de un kit es cuántas unidades se pueden armar con el stock de los productos que lo componen. Si un producto aparece en dos ramas del mismo kit, su stock se cuenta una sola vez.
4. Al **vender** se descuenta el stock de los productos. Si falta algo, la venta se rechaza **completa**, indicando qué falta, y no se descuenta nada.
5. **La venta y la cotización deben funcionar igual para un producto suelto que para un kit**, sin preguntar qué es.
6. Se pueden **armar kits nuevos** con ítems existentes, con estas restricciones:
   - un kit no puede contenerse a sí mismo, **ni directa ni indirectamente**;
   - no se repite un componente (se ajusta la cantidad);
   - un producto no puede tener componentes.
7. Se necesita la **lista de materiales**: qué productos y cuántos hacen falta para entregar N unidades de un kit.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Transparencia o seguridad: dónde se declara `Agregar`?
3. Diagrama de clases.
4. Implementación en capas, con casos de prueba de cada regla.
