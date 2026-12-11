# POO – Herencia y polimorfismo: Inmobiliaria

**Enunciado:** `motivación 29-08.pdf`. Se venden campos, casas, departamentos y locales. Cada tipo tiene sus propios atributos y su propio impuesto, y algunos tienen descuento.

## Qué se aplica y por qué

No hace falta un patrón GoF: es un ejercicio de **herencia + polimorfismo**.

- Todos los inmuebles comparten ubicación, localidad, precio, el boleto (10%) y la misma fórmula de costo total. Eso va en la clase abstracta `Inmueble`.
- Lo que **varía** según el tipo (el % de impuesto y el % de descuento) es lo único que redefine cada subclase.
- Casa y Departamento comparten *ambientes* y *antigüedad*, así que heredan de una clase intermedia, `Vivienda`, para no repetir atributos ni validaciones.
- El descuento del 5% **no** se resuelve con un `if (this is Departamento || this is Local)`. Va en una propiedad virtual `PorcentajeDescuento`, que vale 0 por defecto. Si mañana aparece un tipo nuevo, se agrega una clase y no se toca nada de lo existente (abierto/cerrado).

## Diagrama de clases

```mermaid
classDiagram
    class Inmueble {
        <<abstract>>
        +Ubicacion : string
        +Localidad : string
        +Precio : decimal
        +TipoPropiedad : string*
        #PorcentajeImpuesto : decimal*
        #PorcentajeDescuento : decimal = 0
        +CalcularImpuesto() decimal
        +CalcularBoleto() decimal
        +CalcularCostoTotal() decimal
    }
    class Campo {
        +Hectareas : decimal
        +TieneElectricidad : bool
        +EsForestado : bool
    }
    class Vivienda {
        <<abstract>>
        +CantidadAmbientes : int
        +Antiguedad : int
    }
    class Casa
    class Departamento {
        +DepartamentosPorPiso : int
    }
    class Local {
        +SuperficieTotal : decimal
        +SuperficieCubierta : decimal
    }
    class Venta {
        +Inmueble : Inmueble
        +Fecha : DateTime
        +Impuesto : decimal
        +Boleto : decimal
        +CostoTotal : decimal
    }
    class VentaBLL {
        +Vender(Inmueble, DateTime) Venta
    }

    Inmueble <|-- Campo
    Inmueble <|-- Vivienda
    Vivienda <|-- Casa
    Vivienda <|-- Departamento
    Inmueble <|-- Local
    Venta --> Inmueble
    VentaBLL ..> Venta : crea
```

| Tipo | Impuesto | Descuento sobre el total |
|---|---|---|
| Campo | 10% | — |
| Casa | 5% | — |
| Departamento | 1% | 5% |
| Local | 12% | 5% |

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Entidades y sus reglas: validaciones en el constructor, cálculos polimórficos y la `Venta`, que congela los importes al vender. |
| `BLL` | `VentaBLL`, el caso de uso "vender". Valida el proceso (por ejemplo, que la fecha no sea futura) y crea la venta. |
| `UI` | Consola: arma los casos de prueba y muestra el resultado. No calcula nada. |

## Ejecutar

Se abre `Inmobiliaria\Inmobiliaria.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

## Resultado (coincide con los casos de prueba del enunciado)

| | Campo | Casa | Departamento | Local |
|---|---|---|---|---|
| Valor propiedad | 1.500.000 | 425.000 | 152.000 | 600.000 |
| Boleto | 150.000 | 42.500 | 15.200 | 60.000 |
| Impuesto | 150.000 | 21.250 | 1.520 | 72.000 |
| **Total** | **1.800.000** | **488.750** | **160.284** | **695.400** |
