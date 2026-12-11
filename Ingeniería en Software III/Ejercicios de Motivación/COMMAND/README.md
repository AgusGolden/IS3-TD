# Command: sistema automático contra incendios

**Enunciado:** `Patrones de diseño 01.pdf`. Se trata de conectar y desconectar el sistema y de elegir la salida de agua: chorro directo, de ataque (45°) o de protección (abanico). **La implementación de esos métodos todavía no está definida**, pero hay que avanzar con el diseño igual.

## Qué patrón y por qué

**Command** (de comportamiento). Cada acción se encapsula como un objeto con `Ejecutar()` y `Deshacer()`.

La pista clave es *"avanzar con el diseño aunque la implementación de los métodos no esté definida"*. Command separa:

- **quién pide** la acción: el panel (*Invoker*);
- **qué acción** es: cada comando concreto;
- **quién la hace**: el equipo (*Receiver*).

El panel y los comandos dependen de la **interfaz** `ISistemaContraIncendios`, no del equipo real. Hoy se usa un equipo simulado. Cuando exista el real, se cambia una línea en la UI y nada más.

Además, como cada acción es un objeto, sale gratis un **historial** y un **deshacer**.

## Roles del patrón

| Rol | Clase |
|---|---|
| Command | `IComando` |
| Concrete Command | `ConectarComando`, `DesconectarComando`, `ChorroDirectoComando`, `ChorroAtaqueComando`, `ChorroProteccionComando` |
| Invoker | `PanelControl` (botón → comando, más el historial) |
| Receiver | `ISistemaContraIncendios`, implementado provisoriamente por `SistemaContraIncendiosSimulado` |
| Client | `PanelControlFactory`, que crea los comandos y los asigna a los botones |

## Diagrama de clases

```mermaid
classDiagram
    class IComando {
        <<interface>>
        +Descripcion : string
        +Ejecutar()
        +Deshacer()
    }
    class ConectarComando
    class DesconectarComando
    class ChorroComando {
        <<abstract>>
        +Ejecutar() valida conectado
        +Deshacer() corta el agua
        #Lanzar()*
    }
    class ChorroDirectoComando
    class ChorroAtaqueComando
    class ChorroProteccionComando
    class PanelControl {
        -botones : Dictionary~BotonPanel, IComando~
        -historial : Stack~IComando~
        +AsignarComando(BotonPanel, IComando)
        +Presionar(BotonPanel)
        +DeshacerUltimo() bool
    }
    class ISistemaContraIncendios {
        <<interface>>
        +Conectado : bool
        +Conectar()
        +Desconectar()
        +LanzarChorroDirecto()
        +LanzarChorroAtaque()
        +LanzarChorroProteccion()
        +CortarAgua()
    }
    class SistemaContraIncendiosSimulado

    IComando <|.. ConectarComando
    IComando <|.. DesconectarComando
    IComando <|.. ChorroComando
    ChorroComando <|-- ChorroDirectoComando
    ChorroComando <|-- ChorroAtaqueComando
    ChorroComando <|-- ChorroProteccionComando
    PanelControl o--> IComando
    ConectarComando --> ISistemaContraIncendios
    DesconectarComando --> ISistemaContraIncendios
    ChorroComando --> ISistemaContraIncendios
    ISistemaContraIncendios <|.. SistemaContraIncendiosSimulado
```

## Decisiones de diseño

- **Reglas de negocio en los comandos, no en el equipo.** Como el equipo real todavía no existe, nuestras reglas no pueden depender de él:
  - No se lanza agua si el sistema está desconectado. Esa regla está en `ChorroComando`, la base de los tres chorros.
  - Antes de desconectar, se corta el agua (`DesconectarComando`).
- **Un comando que falla no entra al historial**, así que deshacer nunca revierte algo que no pasó.
- **Deshacer un chorro corta el agua.** No vuelve al chorro anterior. Para lograr eso, el comando tendría que guardar el estado previo, como en Memento.
- **El equipo simulado no escribe en consola.** Recibe un `Action<string>` y la UI decide dónde mostrar los mensajes.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | El contrato del equipo (`ISistemaContraIncendios`). |
| `BLL` | Comandos, panel (invoker) y la fábrica que arma el panel. |
| `Services` | La implementación del equipo (`SistemaContraIncendiosSimulado`): hoy, la simulada. Acá iría la que habla con el hardware real. |
| `UI` | Raíz de composición (elige el equipo) y la demo. |

## Ejecutar

Se abre `SistemaContraIncendios\SistemaContraIncendios.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

## Resultado

```
> Intento lanzar agua con el sistema desconectado
  Aviso: No se puede ejecutar "Chorro directo": el sistema está desconectado.

> Conecto y pruebo los tres chorros
[Equipo] Sistema conectado.
[Equipo] Saliendo agua: chorro directo (del tamaño de la manguera).
[Equipo] Saliendo agua: chorro de ataque (a 45 grados).
[Equipo] Saliendo agua: chorro de protección (en abanico).

> Deshago el último comando
[Equipo] Agua cortada.

> Desconecto
[Equipo] Sistema desconectado.

> Historial de comandos ejecutados
  - Conectar sistema
  - Chorro directo
  - Chorro de ataque
  - Desconectar sistema
```
