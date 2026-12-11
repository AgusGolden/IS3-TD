# Bridge: reportes comerciales

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: tres reportes de una distribuidora, cada uno en cuatro formatos.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Estructural.** El problema es cómo **organizar las clases** cuando hay **dos dimensiones que varían**: *qué* se informa y *en qué formato*.

**2) ¿Qué patrón conviene?**
**Bridge.** Desacopla una **abstracción** de su **implementación**, para que las dos varíen independientemente.

**Si se resolviera solo con herencia,** habría una clase por combinación: `VentasTexto`, `VentasCsv`, `VentasHtml`, `StockTexto`... En total, **3 × 4 = 12 clases**.
- Un reporte nuevo obliga a escribir 4 clases más; un formato nuevo, 3 más.
- Con 5 reportes y 6 formatos serían 30 clases.
- La lógica de cada reporte quedaría repetida en cada formato.

**Con Bridge** son **3 + 4 = 7 clases** (con 5 reportes y 6 formatos serían 11):
- La **abstracción** (`Reporte`) sabe *qué* datos van, en qué columnas y con qué totales.
- El **implementador** (`IRenderizador`) sabe *cómo* escribir un título, una tabla, una fila o un total.
- El **puente** entre las dos jerarquías es la referencia `Reporte.Renderizador`.

Las pistas del enunciado:
- "más reportes" **y** "más formatos": **dos ejes de cambio independientes**.
- "**no** debe obligar a escribirlo cuatro veces": hay que evitar la explosión de combinaciones.
- "**cambiar el formato** de un reporte ya configurado": la implementación se elige por **composición**, en tiempo de ejecución, y no por herencia, en tiempo de compilación.

**¿En qué se diferencia de Strategy?** La estructura es casi la misma: un objeto que delega en otro intercambiable.
- **En Strategy**, la jerarquía de contexto no suele crecer; lo que se intercambia es un algoritmo.
- **En Bridge**, **las dos jerarquías crecen**: hay subclases de `Reporte` y subclases de `IRenderizador`. El objetivo es estructural: que ninguna dependa de la otra.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `ReportesComerciales/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class Reporte {
        <<abstract>>
        +Renderizador : IRenderizador
        +Titulo : string*
        +Generar() string
        #EscribirCuerpo(IRenderizador)*
    }
    class ReporteVentasPorVendedor {
        -desde
        -hasta
    }
    class ReporteStockCritico
    class ReporteRankingProductos {
        -desde
        -hasta
        -top
    }
    class IRenderizador {
        <<interface>>
        +Extension : string
        +Iniciar(titulo)
        +Nota(texto)
        +Tabla(Columna[])
        +Fila(object[])
        +Total(etiqueta, valor, tipo)
        +Finalizar() string
    }
    class RenderizadorBase {
        <<abstract>>
        #Salida : StringBuilder
        #Columnas : Columna[]
        #Formatear(valor, tipo)$
    }
    class RenderizadorTexto
    class RenderizadorMarkdown
    class RenderizadorCsv
    class RenderizadorHtml
    class Columna {
        +Nombre
        +Tipo : TipoDato
    }

    Reporte o--> IRenderizador : puente
    Reporte <|-- ReporteVentasPorVendedor
    Reporte <|-- ReporteStockCritico
    Reporte <|-- ReporteRankingProductos
    IRenderizador <|.. RenderizadorBase
    RenderizadorBase <|-- RenderizadorTexto
    RenderizadorBase <|-- RenderizadorMarkdown
    RenderizadorBase <|-- RenderizadorCsv
    RenderizadorBase <|-- RenderizadorHtml
    IRenderizador ..> Columna
```

| Participante GoF | En el ejercicio |
|---|---|
| Abstraction | `Reporte`: `Generar()` arma el reporte con las primitivas del renderizador. |
| RefinedAbstraction | `ReporteVentasPorVendedor`, `ReporteStockCritico`, `ReporteRankingProductos`. |
| Implementor | `IRenderizador`: operaciones **primitivas** de salida, sin ninguna idea de ventas ni de stock. |
| ConcreteImplementor | `RenderizadorTexto`, `RenderizadorMarkdown`, `RenderizadorCsv`, `RenderizadorHtml`. |

**Decisiones:**
- **El renderizador recibe valores con su tipo, no texto ya formateado.** Cada columna tiene un `TipoDato` (Texto, Entero, Moneda, Porcentaje), y cada formato decide cómo escribirlo:

  | Formato | Moneda | Porcentaje |
  |---|---|---|
  | Texto, Markdown, HTML | `$ 269.000,00` | `41,8 %` |
  | CSV | `269000,00` | `0,4180` |

  Si el reporte formateara, el CSV recibiría `"$ 269.000,00"` y Excel no podría sumarlo.
- **Cada formato resuelve sus propios detalles:**
  - el **HTML** escapa con `WebUtility.HtmlEncode`;
  - el **CSV** pone comillas según RFC 4180;
  - el **Markdown** escapa los `|`;
  - el **texto** espera a tener todas las filas para calcular el ancho de cada columna.
- **Los renderizadores tienen estado** (el texto que van armando). Se pueden reutilizar de a un reporte por vez: `Iniciar()` los limpia. No se comparten entre hilos.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Producto` (con la regla de stock crítico y de reposición) y `Venta`. |
| `DAL` | `ProductoDAL` y `VentaDAL`, en memoria. |
| `Services` | El **implementador**: `IRenderizador`, `Columna` y los cuatro formatos. Generar texto, CSV o HTML es un servicio técnico reutilizable, que no sabe nada del negocio. |
| `BLL` | La **abstracción**: los reportes. Deciden qué datos van, cómo se agrupan y qué totales se calculan, que es lógica de negocio. |
| `UI` | Cambia el renderizador en tiempo de ejecución y genera las 12 combinaciones en `UI\bin\Debug\Reportes\`. |

**El Bridge atraviesa capas:** la abstracción está en la BLL y la implementación en Services. Es justamente lo que permite que crezcan por separado.

## Casos de prueba

Se abre `ReportesComerciales\ReportesComerciales.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Mismo reporte, distintos renderizadores (se cambia en tiempo de ejecución)

    VENTAS POR VENDEDOR
    ===================
    Período: 01/11/2026 al 30/11/2026 (8 operaciones)
    Vendedor  Operaciones  Unidades     Facturado  Participación
    --------  -----------  --------  ------------  -------------
    Carla               3        74  $ 269.000,00         41,8 %
    Nico                3        27  $ 248.000,00         38,5 %
    Bruno               2        37  $ 126.500,00         19,7 %
    Total facturado: $ 643.500,00

    | Vendedor | Operaciones | Unidades | Facturado | Participación |
    |---|---:|---:|---:|---:|
    | Carla | 3 | 74 | $ 269.000,00 | 41,8 % |
    ...

    Vendedor;Operaciones;Unidades;Facturado;Participación
    Carla;3;74;269000,00;0,4180
    ...

> Mismo renderizador, distintos reportes
    STOCK CRÍTICO
    Código  Producto       Stock  Mínimo  A reponer  Costo reposición
    GAL-3   Galletitas x3      5      25         45       $ 63.000,00
    YER-1K  Yerba 1 kg        12      20         28       $ 81.200,00
    ALF-12  Alfajores x12      8      10         12       $ 73.200,00
    Inversión necesaria: $ 217.400,00

> Las 12 combinaciones (3 reportes x 4 formatos) con 7 clases, guardadas en disco
  ReporteVentasPorVendedor.txt ... ReporteRankingProductos.html
```

Los archivos quedan en `ReportesComerciales\UI\bin\Debug\Reportes\`. El `.html` se abre con el navegador y el `.csv` con Excel.
