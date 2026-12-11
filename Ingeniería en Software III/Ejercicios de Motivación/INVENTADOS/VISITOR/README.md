# Visitor: patrimonio e impuestos

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: un patrimonio con cinco tipos de bienes y cuatro operaciones sobre él. El impuesto es simplificado y sus valores son **ficticios**.

## Respuestas

**1) ¿Qué categoría de problema es?**
**De comportamiento.** Los tipos de bienes están estables. Lo que crece son las **operaciones** que se hacen sobre ellos.

**2) ¿Qué patrón conviene?**
**Visitor.** Representa una **operación** a realizar sobre los elementos de una estructura de objetos. Permite definir una operación nueva **sin cambiar las clases** de los elementos sobre los que opera.

Las pistas del enunciado:
- "**va a sumar operaciones**" sin modificar los bienes: cada operación nueva es **una clase nueva** (un visitante).
- "**cinco tipos de bienes, cada uno con datos distintos**", y cada operación trata a cada tipo **a su manera**. El visitante tiene un método por tipo, así que no hacen falta los `if (bien is ...)`.
- "**acumular** su resultado mientras recorre": el visitante es un objeto con estado (totales, exenciones, observaciones).

**¿Qué es el doble despacho?** C# elige el método **sobrecargado** por el tipo **declarado**, en tiempo de compilación. Con un `Bien b`, la llamada `visitante.Visitar(b)` no compila, porque no hay `Visitar(Bien)`. El patrón lo resuelve con dos llamadas virtuales:
1. `bien.Aceptar(visitante)`: **primer despacho.** Se ejecuta el `Aceptar` del tipo **real** del bien, por ejemplo `Inmueble.Aceptar`.
2. Dentro, `visitante.Visitar(this)`: **segundo despacho.** Ahí `this` es un `Inmueble`, así que el compilador elige `Visitar(Inmueble)`, y se ejecuta la versión del visitante **real** (por ejemplo, `ImpuestoPatrimonioVisitante`).

El método que termina corriendo depende de **dos** tipos: el del bien y el del visitante.

**¿Y si aparece un sexto tipo de bien?** Es la **contracara** del patrón:
- hay que agregar `Visitar(Criptomoneda)` a `IVisitanteBien`, y por lo tanto a **todos** los visitantes;
- el compilador obliga a hacerlo, lo cual es bueno: ninguna operación se olvida del tipo nuevo.

Visitor conviene cuando **los tipos son estables y las operaciones cambian**. Si fuera al revés (muchos tipos nuevos y pocas operaciones), convendría polimorfismo común: un método abstracto en `Bien`.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `PatrimonioImpuestos/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class IVisitanteBien {
        <<interface>>
        +Visitar(Inmueble)
        +Visitar(Automotor)
        +Visitar(CuentaBancaria)
        +Visitar(PlazoFijo)
        +Visitar(TenenciaAcciones)
    }
    class Bien {
        <<abstract Element>>
        +Descripcion
        +Aceptar(IVisitanteBien)*
    }
    class Inmueble {
        +Partida
        +ValuacionFiscal
        +CasaHabitacion
    }
    class Automotor {
        +Dominio
        +Modelo
        +ValuacionFiscal
    }
    class CuentaBancaria {
        +Moneda
        +Saldo
        +EnElPais
    }
    class PlazoFijo {
        +Capital
        +TasaNominalAnual
        +InteresDevengadoAl(fecha)
    }
    class TenenciaAcciones {
        +Especie
        +Cantidad
        +Cotizacion
        +EmisorArgentino
    }
    class Contribuyente {
        <<ObjectStructure>>
        +Bienes
        +Aceptar(IVisitanteBien)
    }
    class ValuacionVisitante {
        +Total
        +Detalle
    }
    class ImpuestoPatrimonioVisitante {
        +BaseGravada
        +Exento
        +Exenciones
        +Impuesto()
    }
    class ValidadorVisitante {
        +Observaciones
        +Valida
    }
    class DeclaracionJuradaVisitante {
        +Texto
    }
    class ReglasValuacion {
        +Valor(cada tipo de bien)
    }
    Bien <|-- Inmueble
    Bien <|-- Automotor
    Bien <|-- CuentaBancaria
    Bien <|-- PlazoFijo
    Bien <|-- TenenciaAcciones
    Contribuyente o-- Bien
    IVisitanteBien <|.. ValuacionVisitante
    IVisitanteBien <|.. ImpuestoPatrimonioVisitante
    IVisitanteBien <|.. ValidadorVisitante
    IVisitanteBien <|.. DeclaracionJuradaVisitante
    Bien ..> IVisitanteBien : Aceptar → Visitar(this)
    ValuacionVisitante --> ReglasValuacion
    ImpuestoPatrimonioVisitante --> ReglasValuacion
    DeclaracionJuradaVisitante --> ReglasValuacion
```

**Decisiones:**
- **`ReglasValuacion` evita repetir cómo se valúa cada bien.** La usan tres visitantes; no es un visitante, es un colaborador.
- **El cálculo final va después de visitar.** Mientras visita, `ImpuestoPatrimonioVisitante` solo acumula; `Impuesto()` aplica el mínimo y la escala recién al final, cuando ya tiene la base completa.
- **Los bienes solo saben aceptar.** No tienen ni una línea sobre impuestos, validaciones o formatos. Lo único "de negocio" que tienen es lo propio del bien: el interés devengado del plazo fijo.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | **`Bienes/`**: `Bien` y sus 5 tipos (los *Element*), e `IVisitanteBien`. **`Contribuyente`**: la *ObjectStructure*, que recorre sus bienes. |
| `Services` | `ICotizacionService` y `CotizacionFijaService`: la cotización del dólar al cierre es un dato externo (acá, fijo y ficticio). |
| `DAL` | `ContribuyenteDAL`: tres contribuyentes de prueba. |
| `BLL` | **`Visitantes/`**: las 4 operaciones y `ReglasValuacion`. **`DeclaracionBLL`**: aplica cada visitante al patrimonio. |
| `UI` | Muestra las cuatro operaciones para cada contribuyente. |

## Casos de prueba

Se abre `PatrimonioImpuestos\PatrimonioImpuestos.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
==== Laura Méndez (CUIT 20-28111222-3) - 8 bienes ====
  > Visitante 1: declaración jurada (cada tipo de bien muestra sus propios datos)
     1. INMUEBLE   partida 16-03-112233, casa-habitación            $ 180.000.000,00
     ...
     6. PLAZO FIJO capital 20.000.000 + interés 1.150.684,93         $ 21.150.684,93
     8. ACCIONES   GLBX x 1000 a USD 150,00                         $ 157.500.000,00
  > Visitante 2: valuación total = $ 545.650.684,93
  > Visitante 3: impuesto sobre el patrimonio
    exento -> Casa en Rosario (vivienda): casa-habitación
    exento -> Caja de ahorro en pesos: depósito en pesos en el país
    exento -> Plazo fijo en pesos: plazo fijo en pesos en el país
    exento -> Acciones Andes Energía: acciones de emisor argentino: paga la sociedad como responsable sustituto
    Base gravada              $ 322.500.000,00
    Excedente                  $ 32.500.000,00
    IMPUESTO                      $ 162.500,00
  > Visitante 4: validación -> sin observaciones, se puede presentar

==== Martín Quiroga ====
  > Visitante 3: Base gravada $ 437.500.000,00 ... IMPUESTO $ 737.500,00
  > Visitante 4: validación -> 5 observaciones
    ! Lote en la costa: falta la partida inmobiliaria
    ! Camioneta: el dominio 'AB12' no tiene formato AAA999 ni AA999AA
    ! Camioneta: modelo 2027 posterior al período fiscal 2026
    ! Plazo fijo mal cargado: constituido el 01/02/2027, después del cierre: no corresponde declararlo
    ! Acciones sin cotización: la especie XYZ no tiene cotización al cierre

==== Sofía Paz ====
  > Visitante 3: Excedente $ 760.000.000,00 ... IMPUESTO $ 5.600.000,00
```

**Verificaciones:**

| Contribuyente | Cálculo | Resultado |
|---|---|---|
| Laura | Base = 95M (depto) + 28M (auto) + 42M (USD 40.000 × 1.050) + 157,5M (acciones del exterior) = 322,5M. Excedente: 32,5M × 0,5 % | **162.500** |
| Martín | La casa vale 420M y se exime hasta 350M, así que gravan 70M. Base = 70M + 60M + 45M + 262,5M = 437,5M. Excedente: 147,5M × 0,5 % | **737.500** |
| Sofía | Excedente 760M: 200M × 0,5 % + 400M × 0,75 % + 160M × 1 % = 1M + 3M + 1,6M (pasa por los tres tramos) | **5.600.000** |
| Plazo fijo de Laura | 20M × 35 % × 60 días ÷ 365 | **1.150.684,93** |
