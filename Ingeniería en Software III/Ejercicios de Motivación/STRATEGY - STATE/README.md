# Strategy (vs. State): sistema de alarmas por abono

**Enunciado:** `Patrones de diseño 02.pdf`. Los sensores avisan a las alarmas (`Disparar`). Según el abono de cada instalación, la alarma hace sonar una bocina (Básico), llama a la central (Plus) o activa una cámara (Lujo).

## Respuestas

**1) ¿Qué clases se agregarían y cómo afecta al código de `Disparar`?**

Se aplica **Strategy**. Se agregan:

- `IEstrategiaDisparo`: la interfaz del algoritmo de disparo.
- Una clase por abono: `DisparoBocina` (Básico), `DisparoLlamadaCentral` (Plus) y `DisparoCamara` (Lujo).
- `EstrategiaDisparoFactory`: traduce el abono contratado en su estrategia.

`Alarma.Disparar()` **deja de tener la lógica adentro** y pasa a delegar: `_estrategia.Disparar(this, origen)`. No queda ningún `if (abono == ...)`, y un abono nuevo es una clase nueva, sin tocar `Alarma`.

**2) ¿Cambia el diseño si el abono puede cambiarse dinámicamente (de Plus a Lujo)?**

**No cambia la estructura.** Strategy ya lo permite: alcanza con un método para reemplazar la estrategia (`Alarma.CambiarEstrategia`, usado por `AlarmaBLL.CambiarAbono`). Sigue siendo Strategy, porque **el que decide el cambio es el cliente** (el usuario cambia de abono).

Sería **State** si el cambio lo provocara **la propia alarma según su situación interna**. Por ejemplo: "si el abono Plus queda impago, la alarma pasa sola a comportarse como Básico", o "tras 3 disparos falsos pasa a modo verificación". En State, cada estado conoce las transiciones hacia otros estados y el cliente no las elige.

| | Strategy | State |
|---|---|---|
| ¿Quién elige el comportamiento? | El cliente, desde afuera | El propio objeto, según su estado |
| ¿Se conocen entre sí las variantes? | No | Sí, cada estado sabe a cuál pasar |
| En este ejercicio | El cliente contrata o cambia el abono | No aplica: no hay transiciones automáticas |

**Además: Observer.** La flecha Sensor → Alarma del diagrama del enunciado es un **Observer**. El sensor es el sujeto y la alarma observa (`IObservadorSensor`). Un mismo sensor puede avisar a varias alarmas.

## Diagrama de clases

```mermaid
classDiagram
    class Sensor {
        +Ubicacion : string
        +Suscribir(IObservadorSensor)
        +Desuscribir(IObservadorSensor)
        +DetectarEvento()
    }
    class IObservadorSensor {
        <<interface>>
        +Disparar(Sensor origen)
    }
    class Alarma {
        +Sitio : string
        +Frecuencia : long
        +Timbre : int
        +Abono : Abono
        -estrategia : IEstrategiaDisparo
        +Disparar(Sensor origen)
        +CambiarEstrategia(IEstrategiaDisparo)
    }
    class IEstrategiaDisparo {
        <<interface>>
        +Abono : Abono
        +Disparar(Alarma, Sensor) string
    }
    class DisparoBocina
    class DisparoLlamadaCentral
    class DisparoCamara
    class AlarmaBLL {
        +Instalar(sitio, frecuencia, timbre, Abono) Alarma
        +CambiarAbono(Alarma, Abono)
    }
    class EstrategiaDisparoFactory {
        +Crear(Abono)$ IEstrategiaDisparo
    }

    Sensor o--> IObservadorSensor : notifica
    IObservadorSensor <|.. Alarma
    Alarma --> IEstrategiaDisparo
    IEstrategiaDisparo <|.. DisparoBocina
    IEstrategiaDisparo <|.. DisparoLlamadaCentral
    IEstrategiaDisparo <|.. DisparoCamara
    AlarmaBLL ..> EstrategiaDisparoFactory
    EstrategiaDisparoFactory ..> IEstrategiaDisparo : crea
```

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Alarma`, `Sensor` y el historial de disparos. También las **interfaces** de las que depende `Alarma` (`IEstrategiaDisparo`, `IObservadorSensor`): el dominio define el contrato y no depende de las implementaciones. |
| `BLL` | Las estrategias concretas, la fábrica y `AlarmaBLL` (instalar, cambiar abono y validar que el abono sea distinto). |
| `UI` | Arma la demo y muestra el historial. |

Las estrategias devuelven una descripción de lo que hacen, en lugar de escribir en consola. La alarma la guarda en su historial y la UI decide cómo mostrarla.

## Ejecutar

Se abre `SistemaAlarmas\SistemaAlarmas.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

## Resultado

```
> Detección con los abonos iniciales
  Casa Belgrano [Plus] <- Puerta principal: Llamando a la central: evento en Casa Belgrano, sensor "Puerta principal".
  Casa Belgrano [Plus] <- Portón compartido: Llamando a la central: evento en Casa Belgrano, sensor "Portón compartido".
  Depósito Avellaneda [Basico] <- Portón compartido: Bocina sonando (timbre 5, 3200 Hz).

> El cliente de Casa Belgrano pasa de Plus a Lujo
  Casa Belgrano [Lujo] <- Puerta principal: Cámara activada apuntando a "Puerta principal"; transmisión disponible para el cliente.

> Intento de pasar al mismo abono
  Aviso: La alarma de Casa Belgrano ya tiene el abono Lujo.
```
