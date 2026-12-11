# Builder: armado de PCs a medida

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: una casa de computación arma equipos estándar y a medida, y del mismo armado saca la PC o el presupuesto.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Creacional.** El problema es *cómo construir* un objeto complejo: muchas partes, algunas opcionales, otras repetidas, con reglas que validar antes de que exista.

**2) ¿Qué patrón conviene?**
**Builder.** Separa la **construcción** de un objeto complejo de su **representación**, de modo que el mismo proceso pueda crear representaciones distintas.

Las pistas del enunciado:
- "**pieza por pieza**", "**opcionales**", "**se pueden repetir**": un constructor con 8 parámetros (y `null` para los opcionales) sería ilegible y no podría validar.
- "**el mismo proceso** tiene que producir **dos cosas distintas**": esa es la definición GoF del patrón.
- "**tres equipos estándar** con receta fija" → el **Director**.
- "**antes de entregar** se valida" y "**no se modifica**": el producto se valida en `Construir()` y se crea inmutable.

| Participante GoF | En el ejercicio |
|---|---|
| Builder | `IEquipoBuilder`: los pasos (`ConProcesador`, `AgregarMemoria`...). |
| ConcreteBuilder | `ComputadoraBuilder` y `PresupuestoBuilder`. La parte común está en `EquipoBuilderBase`. |
| Director | `ArmadorDeEquipos`: las tres recetas. |
| Product | `Computadora` y `Presupuesto`: dos representaciones que **no** comparten interfaz. |

**¿Por qué `Construir()` no está en la interfaz?** Porque cada builder devuelve un producto de otro tipo (`Computadora` o `Presupuesto`). Así lo plantea GoF: el **cliente** que eligió el builder concreto es quien le pide el resultado. El Director solo ejecuta los pasos.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `ArmadoPC/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class IEquipoBuilder {
        <<interface>>
        +Reiniciar(nombre) IEquipoBuilder
        +ConProcesador(p) IEquipoBuilder
        +ConPlacaMadre(p) IEquipoBuilder
        +AgregarMemoria(m, cantidad) IEquipoBuilder
        +AgregarAlmacenamiento(d) IEquipoBuilder
        +ConPlacaVideo(v) IEquipoBuilder
        +ConFuente(f) IEquipoBuilder
        +ConGabinete(g) IEquipoBuilder
    }
    class EquipoBuilderBase {
        <<abstract>>
        #piezas elegidas
        #Validar()
    }
    class ComputadoraBuilder {
        +Construir() Computadora
    }
    class PresupuestoBuilder {
        -costoArmado
        -alicuotaIva
        +Construir() Presupuesto
    }
    class ArmadorDeEquipos {
        <<Director>>
        +ArmarOficina(IEquipoBuilder)
        +ArmarGamer(IEquipoBuilder)
        +ArmarWorkstation(IEquipoBuilder)
    }
    class ValidadorCompatibilidad {
        <<static>>
        +Validar(...)$
    }
    class Computadora {
        +Procesador
        +PlacaMadre
        +Memorias
        +Discos
        +PlacaVideo (opcional)
        +Fuente
        +Gabinete
        +ConsumoTotalWatts
        +PrecioComponentes
    }
    class Presupuesto {
        +Lineas
        +Subtotal
        +Iva
        +Total
    }
    class Componente {
        <<abstract>>
        +Codigo
        +Precio
        +ConsumoWatts
    }
    IEquipoBuilder <|.. EquipoBuilderBase
    EquipoBuilderBase <|-- ComputadoraBuilder
    EquipoBuilderBase <|-- PresupuestoBuilder
    EquipoBuilderBase ..> ValidadorCompatibilidad
    ArmadorDeEquipos --> IEquipoBuilder : dirige
    ComputadoraBuilder ..> Computadora : crea
    PresupuestoBuilder ..> Presupuesto : crea
    Computadora o-- Componente
    Componente <|-- Procesador
    Componente <|-- PlacaMadre
    Componente <|-- ModuloMemoria
    Componente <|-- Almacenamiento
    Componente <|-- PlacaVideo
    Componente <|-- Fuente
    Componente <|-- Gabinete
```

**Decisiones:**
- **Interfaz fluida.** Cada paso devuelve el builder, así una receta se lee de corrido: `.ConProcesador(...).ConPlacaMadre(...).AgregarMemoria(..., 2)`.
- **Validación en un solo lugar.** Los dos builders llaman a `ValidadorCompatibilidad`, así **ninguna** representación sale incompatible: no hay presupuesto de una PC que no se puede armar. Además junta todos los errores en un mensaje, en vez de cortar en el primero.
- **Producto inmutable.** `Computadora` solo tiene `get` y colecciones `IReadOnlyList`.
- **El builder se reinicia solo.** Después de `Construir()` queda vacío, listo para el próximo equipo. Así no se arrastran piezas del anterior.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Los componentes (`Componente` y sus 7 subclases) y los dos productos (`Computadora`, `Presupuesto`). |
| `DAL` | `CatalogoDAL`: el catálogo en memoria. Valida que el código pedido sea de la categoría del paso (no se puede pasar un disco como fuente). |
| `BLL` | Los builders, el validador de compatibilidad (regla de negocio), el Director y `CatalogoBLL`. |
| `UI` | Consola con los casos de prueba. Usa la BLL, nunca la DAL. |

No hay `Services`: no hay nada transversal ni externo.

## Casos de prueba

Se abre `ArmadoPC\ArmadoPC.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> La MISMA receta con el builder de presupuestos
  Presupuesto - PC Gamer
    1 x Procesador: Ryzen 7 9700X (8 núcleos)               $ 420.000
    1 x Placa madre: X870 ATX                               $ 390.000
    2 x Memoria: 16 GB DDR5 6000                            $ 170.000
    ...
    1 x Armado y prueba                                      $ 35.000
    Subtotal                                              $ 1.945.000
    IVA 21 %                                                $ 408.450
    TOTAL                                                 $ 2.353.450

> Armado a medida con la interfaz fluida (sin director)
  OK        PC de streaming: 8 piezas, 32 GB RAM, consumo 283 W

> Armados que deben rechazarse
  RECHAZADO Procesador AM5 en placa LGA1700 con memoria DDR5:
            Equipo incompatible: el socket del procesador (AM5) no coincide con el de la placa (LGA1700); la memoria RAM-D5-16 es DDR5 y la placa usa DDR4.
  RECHAZADO Procesador sin gráfica y sin placa de video: ... hace falta una placa de video.
  RECHAZADO RTX 4080 con fuente de 450 W, 3 memorias en placa de 2 ranuras y 3 discos en gabinete de 2 bahías:
            Equipo incompatible: hay 3 módulos de memoria y la placa tiene 2 ranuras; hay 3 discos y el gabinete tiene 2 bahías;
            la fuente de 450 W no alcanza (consumo 499 W + 30 % = 649 W).
  RECHAZADO Construir sin elegir ninguna pieza: falta el procesador; falta la placa madre; ...
  RECHAZADO Pasar un disco en el paso de la fuente: 'SSD-500' es de la categoría Almacenamiento: no corresponde a ese paso del armado.
```

Al principio, el Director arma las tres recetas con `ComputadoraBuilder` y se imprime la ficha de cada equipo.
