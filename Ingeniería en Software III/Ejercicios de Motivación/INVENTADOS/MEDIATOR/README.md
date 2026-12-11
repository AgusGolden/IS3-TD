# Mediator: subastas online

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: una sala de subastas con postores humanos, postores automáticos y un auditor, que se comunican solo a través de la sala.

## Respuestas

**1) ¿Qué categoría de problema es?**
**De comportamiento.** El problema es **cómo se comunican** muchos objetos entre sí y **dónde viven las reglas** de esa interacción.

**2) ¿Qué patrón conviene?**
**Mediator.** Define un objeto que **encapsula cómo interactúa** un conjunto de objetos. Promueve el bajo acoplamiento, porque los objetos no se refieren unos a otros explícitamente.

Las pistas del enunciado:
- "cada postor tenía **la lista de los demás**": con N participantes hay N × (N−1) relaciones. Con un mediador, hay N relaciones, todas con la sala.
- "cada regla nueva obligaba a modificar a **todos** los postores": las reglas de la interacción (incremento, garantía, anti-francotirador, a quién avisar) tienen que estar **en un solo lugar**, `SalaSubasta`.
- "una guerra de contraofertas... **en orden**": el mediador controla el flujo con una **cola**.

**¿En qué se diferencia de Observer?**

| | Observer | Mediator |
|---|---|---|
| Comunicación | **De uno a muchos**: el sujeto avisa a sus observadores. | **De muchos a muchos**, centralizada: cualquier colega le habla a la sala y la sala decide a quién avisar. |
| ¿Dónde están las reglas? | En el sujeto y en cada observador. | En el mediador, que **decide**: rechaza, extiende el cierre, adjudica. |

Un mediador puede **usar** Observer por dentro (avisar a los colegas), pero agrega lo que Observer no tiene: **la lógica de coordinación**.

**¿En qué se diferencia de Facade?** Facade simplifica el acceso a un subsistema **en un solo sentido**, y los subsistemas no la conocen. Acá, los colegas **sí conocen** al mediador y le hablan (por ejemplo, el postor automático contraoferta al recibir un aviso).

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `SubastasOnline/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class IMediadorSubasta {
        <<interface>>
        +Ofertar(Participante, monto, ahora)
        +MinimoSiguiente : decimal
        +Lider : string
    }
    class SalaSubasta {
        <<ConcreteMediator>>
        -lote : Lote
        -participantes : List~Participante~
        -pendientes : Queue
        +Registrar(Participante)
        +Ofertar(Participante, monto, ahora)
        +Cerrar(ahora)
        +Incremento(mejor)$ decimal
    }
    class Participante {
        <<abstract Colleague>>
        +Nombre
        +Bandeja
        #Sala : IMediadorSubasta
        +Unirse(IMediadorSubasta)
        +Recibir(tipo, mensaje, ahora)
        #Reaccionar(tipo, ahora)
        +PuedeOfertar : bool*
    }
    class PostorHumano {
        +Ofertar(monto, ahora)
    }
    class PostorAutomatico {
        +Tope : decimal
        +Empezar(ahora)
        #Reaccionar(tipo, ahora)
    }
    class Auditor
    class Lote {
        +PrecioBase
        +Cierre
        +Estado
        +MejorOferta
        +RegistrarOferta(Oferta)
        +ExtenderCierre(fecha)
        +Cerrar()
    }
    class GarantiaDAL {
        +Saldo(postor) decimal
    }
    IMediadorSubasta <|.. SalaSubasta
    Participante <|-- PostorHumano
    Participante <|-- PostorAutomatico
    Participante <|-- Auditor
    Participante --> IMediadorSubasta : le habla
    SalaSubasta o-- Participante : avisa
    SalaSubasta --> Lote
    SalaSubasta --> GarantiaDAL
```

**Lo que hace cada uno:**
- **`PostorHumano`** oferta cuando la persona lo decide.
- **`PostorAutomatico`**, al recibir `Superado`, le pregunta a la sala `MinimoSiguiente` y, si no pasa su tope, oferta. **No sabe quién lo superó.**
- **`Auditor`** no oferta (`PuedeOfertar = false`). La sala le informa **todo**, incluidos los rechazos.
- **`SalaSubasta`** valida, registra, decide **a quién** avisar **qué** (al superado, a los demás, a los observadores), extiende el cierre y adjudica.

**Por qué la cola:**
1. Mientras la sala avisa "Superado" a Diego, Diego contraoferta: llama a `Ofertar`, **dentro** del `Ofertar` de Elena.
2. Sin cola, esa oferta se procesaría en medio de los avisos de la anterior: recursión y avisos fuera de orden.
3. Con la cola, si la sala ya está procesando, la oferta nueva **espera su turno**. La guerra de automáticos termina sola cuando el mínimo supera un tope.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Lote` (estado, ofertas, extensión y cierre), `Oferta`, la interfaz `IMediadorSubasta` y la clase base `Participante` (el colega). |
| `DAL` | `GarantiaDAL` (saldos de garantía) y `AdjudicacionDAL` (lotes cerrados). |
| `BLL` | `SalaSubasta` (el mediador, con **todas** las reglas) y `Participantes/`: los tres tipos de colega. |
| `UI` | Una línea de tiempo simulada (las horas se pasan como parámetro, así la salida es reproducible) que imprime lo que registra el auditor en cada paso. |

No hay `Services`: no hay nada transversal ni externo.

## Casos de prueba

Se abre `SubastasOnline\SubastasOnline.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
Lote L-118: Guitarra criolla 1960, base $ 200.000, cierre 20:00:00

[19:31:00] Bruno oferta $ 205.000
    auditor: Rechazada: Bruno $ 205.000: el mínimo es $ 210.000
[19:32:00] Bruno vuelve a ofertar estando primero
    auditor: Rechazada: Bruno $ 230.000: ya tiene la mejor oferta
[19:33:00] Carla oferta $ 250.000 con $ 5.000 de garantía
    auditor: Rechazada: Carla $ 250.000: la garantía ($ 5.000) no cubre el 10 % de la oferta
[19:40:00] Elena activa su postor automático (tope $ 280.000)
    auditor: NuevaOferta: Elena (auto) lidera con $ 220.500
[19:41:00] Diego activa su postor automático (tope $ 300.000): guerra de automáticos
    auditor: NuevaOferta: Diego (auto) lidera con $ 231.600
    auditor: NuevaOferta: Elena (auto) lidera con $ 243.200
    auditor: NuevaOferta: Diego (auto) lidera con $ 255.400
    auditor: NuevaOferta: Elena (auto) lidera con $ 268.200
    auditor: NuevaOferta: Diego (auto) lidera con $ 281.700
[19:59:30] Ana oferta $ 320.000 en el último minuto
    auditor: NuevaOferta: Ana lidera con $ 320.000
    auditor: CierreExtendido: el cierre pasa a las 20:01:30
[20:00:00] Se intenta cerrar a la hora original
    ERROR: Todavía no es la hora de cierre (20:01:30).
[20:02:00] Ana oferta después del cierre extendido
    auditor: Rechazada: Ana $ 400.000: la subasta está cerrada
[20:02:00] Se cierra la subasta
    auditor: Ganaste: adjudicado a Ana por $ 320.000

> Bandeja de Diego (auto) (lo que le avisó la sala)
    19:59:30 Superado: $ 320.000 supera tu oferta; mínimo para volver: $ 336.000
    19:59:30 Rechazada: no contraoferto: el mínimo supera mi tope
    20:02:00 Perdiste: Guitarra criolla 1960 por $ 320.000
```

**Verificación de la guerra de automáticos** (incremento = 5 % redondeado hacia arriba a $ 100):

| Oferta anterior | Incremento | Nueva oferta | Quién |
|---|---|---|---|
| 220.500 | 11.100 | 231.600 | Diego |
| 231.600 | 11.600 | 243.200 | Elena |
| 243.200 | 12.200 | 255.400 | Diego |
| 255.400 | 12.800 | 268.200 | Elena |
| 268.200 | 13.500 | 281.700 | Diego |

El siguiente mínimo sería 281.700 + 14.100 = 295.800, que supera el tope de Elena ($ 280.000): ahí termina.
