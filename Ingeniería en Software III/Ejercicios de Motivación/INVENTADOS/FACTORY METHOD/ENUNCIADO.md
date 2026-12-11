# Ejercicio de motivación (inventado): importador de extractos bancarios

Un estudio contable recibe los extractos de sus clientes y los consolida en un solo listado. Cada entidad manda el archivo en **su propio formato**:

- **Banco del Sur:** CSV con `;`, encabezado, fechas `dd/MM/yyyy` e importes con coma decimal (`1.250.000,00`).
- **Banco Andino:** registros de **ancho fijo** generados por un mainframe:

  | Posición | Contenido |
  |---|---|
  | 1 a 8 | Fecha `yyyyMMdd` |
  | 9 | `D` (débito) o `C` (crédito) |
  | 10 a 21 | Importe en centavos |
  | 22 a 31 | Referencia |
  | 32 en adelante | Descripción |

- **Billetera Pampa:** bloques `clave=valor` (`id`, `fecha`, `detalle`, `monto`) separados por una línea en blanco, con fechas ISO y punto decimal.

**El proceso de importación es el mismo para todas las entidades:**
1. Leer el archivo.
2. Descartar y reportar las líneas con error, indicando el número de línea y el motivo.
3. Rechazar los movimientos con fecha futura o importe cero.
4. **No duplicar** un movimiento ya importado: la clave es entidad + referencia. Importar dos veces el mismo archivo no debe cambiar nada.
5. Guardar los movimientos y devolver un resumen: importados, duplicados, errores y neto.

El estudio ya sabe que **se van a sumar entidades nuevas**; la próxima es una cooperativa con CSV separado por comas, fechas ISO y sin encabezado. Sumar una entidad no debe obligar a tocar el proceso de importación ni los importadores existentes.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Quién decide qué objeto se crea?
3. Diagrama de clases.
4. Implementación en capas, con un archivo de ejemplo por entidad que incluya líneas válidas y con errores, y una segunda importación del mismo archivo.
