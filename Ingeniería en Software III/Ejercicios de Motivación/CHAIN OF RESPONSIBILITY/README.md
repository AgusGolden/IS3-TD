# Chain of Responsibility: aprobación de préstamos

**Enunciado:** `Patrones de diseño 1.pdf`. Según el monto del préstamo, lo aprueba el ejecutivo de cuenta, su líder inmediato, el gerente o el director.

## Respuestas

**1) ¿Qué categoría de problema es?**
**De comportamiento.** El problema no es cómo se crean los objetos ni cómo se componen, sino *quién atiende una solicitud* y cómo se reparte esa responsabilidad entre varios objetos.

**2) ¿Qué patrón conviene?**
**Chain of Responsibility.** Una solicitud (el préstamo) recorre una cadena de posibles responsables (ejecutivo → líder → gerente → director). Cada uno decide si la atiende o la pasa al siguiente.

Las pistas del enunciado:
- *Varios* objetos pueden atender la solicitud.
- El que la atiende depende de una condición (el monto).
- Quien pide no tiene por qué saber quién aprueba.
- Los niveles forman una **jerarquía** que puede cambiar.

**¿Por qué no un `if / else if`?** Funcionaría, pero cada nivel nuevo (o cada cambio de topes) obliga a tocar el mismo método. Con la cadena, agregar un nivel es crear una clase y engancharla, y el resto no se modifica.

**3) Diagrama de clases (dominio + servicios de negocio):** abajo.

**4) Implementación:** en `AprobacionPrestamos/`, con un caso de prueba por cada condición y por cada borde de rango.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class Cliente {
        +Dni : string
        +Nombre : string
    }
    class Prestamo {
        +Cliente : Cliente
        +Monto : decimal
        +Aprobado : bool
        +AprobadoPor : string
        +Aprobar(aprobador)
    }
    class AprobadorPrestamo {
        <<abstract>>
        -_siguiente : AprobadorPrestamo
        +Cargo : string*
        +EstablecerSiguiente(AprobadorPrestamo) AprobadorPrestamo
        +Procesar(Prestamo)
        #PuedeAprobar(Prestamo) bool*
    }
    class EjecutivoCuenta {
        tope 100.000
    }
    class LiderInmediato {
        tope 500.000
    }
    class Gerente {
        tope 1.000.000
    }
    class Director {
        sin tope
    }
    class PrestamoBLL {
        -_cadena : AprobadorPrestamo
        +Solicitar(Cliente, decimal) Prestamo
    }

    Prestamo --> Cliente
    AprobadorPrestamo --> AprobadorPrestamo : siguiente
    AprobadorPrestamo <|-- EjecutivoCuenta
    AprobadorPrestamo <|-- LiderInmediato
    AprobadorPrestamo <|-- Gerente
    AprobadorPrestamo <|-- Director
    PrestamoBLL --> AprobadorPrestamo : primer eslabón
    AprobadorPrestamo ..> Prestamo : aprueba
```

## Cómo funciona

1. `PrestamoBLL` arma la cadena una sola vez: `Ejecutivo → Líder → Gerente → Director`.
2. `Solicitar` crea el `Prestamo` y se lo da al primer eslabón.
3. `Procesar` (en la clase base) pregunta `PuedeAprobar`. Si puede, llama a `prestamo.Aprobar(Cargo)`. Si no, delega en el siguiente.
4. Cada aprobador concreto solo define su `Cargo` y su tope. El `Director` cierra la cadena y aprueba cualquier monto.

**Topes:** el enunciado dice "entre 100.000 y 500.000", lo que deja ambiguos los bordes. Se tomó **hasta el tope inclusive**: 100.000 lo aprueba el ejecutivo, 500.000 el líder y 1.000.000 el gerente.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Cliente` y `Prestamo`. El préstamo protege su estado: solo cambia con `Aprobar()` y no se puede aprobar dos veces. |
| `BLL` | La cadena de aprobadores y `PrestamoBLL`. No escribe en consola. |
| `UI` | Casos de prueba. Muestra quién aprobó cada préstamo (el "mostrar por consola" del enunciado vive acá, no en la BLL). |

Sin DAL, como pide el enunciado.

## Ejecutar

Se abre `AprobacionPrestamos\AprobacionPrestamos.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

## Resultado

```
  OK         $ 50.000,00 -> aprobado por Ejecutivo de cuenta
  OK        $ 100.000,00 -> aprobado por Ejecutivo de cuenta
  OK        $ 100.000,01 -> aprobado por Líder inmediato
  OK        $ 500.000,00 -> aprobado por Líder inmediato
  OK        $ 750.000,00 -> aprobado por Gerente
  OK      $ 1.000.000,00 -> aprobado por Gerente
  OK      $ 2.500.000,00 -> aprobado por Director

Caso inválido: monto 0
  OK, rechazado: El monto debe ser mayor a 0.
```
