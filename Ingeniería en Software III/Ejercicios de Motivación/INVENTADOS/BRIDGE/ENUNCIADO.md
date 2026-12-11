# Ejercicio de motivación (inventado): reportes comerciales

Una distribuidora de almacén necesita reportes de gestión. Hoy pide **tres**:

1. **Ventas por vendedor** en un período: operaciones, unidades, facturado y participación sobre el total.
2. **Stock crítico:** productos en o bajo su stock mínimo, cuántas unidades reponer (hasta el doble del mínimo) y cuánto cuesta.
3. **Ranking de productos:** los N más vendidos del período, con su margen.

Cada reporte tiene que poder sacarse en **cuatro formatos**:

- **Texto** alineado, para consola o impresora;
- **Markdown**, para pegar en la wiki interna;
- **CSV**, para Excel. Usa `;` y coma decimal, y los números van **sin** símbolo `$` ni separador de miles, para que la planilla pueda calcular.
- **HTML**, para mandar por mail.

Requerimientos:

- La gerencia **ya anticipó** que va a pedir más reportes (cuentas corrientes, comisiones). Sistemas, por su lado, quiere sumar formatos (PDF, JSON).
- Agregar un reporte **no** debe obligar a escribirlo cuatro veces, una por formato.
- Agregar un formato **no** debe obligar a tocar los reportes existentes.
- El usuario tiene que poder **cambiar el formato de un reporte ya configurado** antes de generarlo.
- Cada formato decide cómo escribir sus datos. Por ejemplo, el CSV escribe los importes sin formato de moneda, y el HTML escapa los caracteres especiales.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Qué pasaría con la jerarquía de clases si se resolviera solo con herencia?
3. Diagrama de clases.
4. Implementación en capas que genere las 12 combinaciones.
