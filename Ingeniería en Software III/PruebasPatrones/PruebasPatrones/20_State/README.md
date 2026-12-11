# 20 · State (Comportamiento)

> **En una frase:** un objeto **cambia su comportamiento según su estado interno**. Cada estado es una clase, y es el estado actual el que decide qué hacer y a qué estado pasar.

> Los nombres reales llevan el prefijo `P20_State_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Un objeto tiene un **ciclo de vida** (Pendiente → En Proceso → Finalizada) y **las mismas operaciones hacen cosas distintas** según en qué etapa esté.

- **Sin el patrón:** cada método tiene un `switch (estado) { case Pendiente: ... case EnProceso: ... }`. Agregar un estado obliga a tocar **todos** los `switch`.
- **Con el patrón:** cada estado es una clase con su propio `Avanzar()` y `Cancelar()`. La orden **delega** en su estado actual. Agregar un estado es agregar **una clase**.

## 2. El ejemplo de este proyecto

Una **orden de reparación** con este diagrama de estados:

```text
                 Avanzar              Avanzar
  [Pendiente] ───────────► [En Proceso] ───────────► [Finalizada]
       │                        │ Cancelar: NO permitido   │ Avanzar/Cancelar: NO
       │ Cancelar
       ▼
  [Cancelada]  (Avanzar: NO)
```

La demo usa dos órdenes: la #101 recorre todo el ciclo (e intenta cancelarse mientras está En Proceso) y la #102 se cancela estando Pendiente.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Context** | `OrdenReparacion` (tiene `EstadoActual` y delega) | Domain |
| **State** | `IEstadoOrden` (`Nombre`, `Avanzar(orden)`, `Cancelar(orden)`) | Domain |
| **ConcreteState** | `EstadoPendiente`, `EstadoEnProceso`, `EstadoFinalizada`, `EstadoCancelada` | Domain |
| Casos de uso | `OrdenBLL` (crea órdenes, las busca por número y ejecuta la operación) | BLL |

## 4. Cómo funciona paso a paso

```csharp
// Context: no tiene ni un if sobre el estado
public string Avanzar()  => EstadoActual.Avanzar(this);
public string Cancelar() => EstadoActual.Cancelar(this);
internal void CambiarEstado(IEstadoOrden nuevo) => EstadoActual = nuevo;   // solo los estados pueden llamarlo

// Cada estado decide qué pasa y cuál es el próximo estado
public class EstadoPendiente : IEstadoOrden
{
    public string Avanzar(OrdenReparacion o)  { o.CambiarEstado(new EstadoEnProceso()); return "Pendiente -> En Proceso"; }
    public string Cancelar(OrdenReparacion o) { o.CambiarEstado(new EstadoCancelada()); return "cancelada"; }
}
public class EstadoEnProceso : IEstadoOrden
{
    public string Cancelar(OrdenReparacion o) => "NO se puede cancelar mientras está En Proceso.";   // regla de este estado
    ...
}
```

`CambiarEstado` es `internal`: desde la UI o la BLL **no se puede** forzar a la orden a cambiar de estado salteando las reglas.

## 5. Lo que vas a ver (opción 20)

```text
Orden #101 - estado inicial: Pendiente
Orden #101: pasa de Pendiente -> En Proceso.
Orden #101: NO se puede cancelar mientras está En Proceso.
Orden #101: pasa de En Proceso -> Finalizada.
Orden #101: ya está Finalizada, no hay más etapas.
Orden #101 - estado final: Finalizada
Orden #102: cancelada estando Pendiente.
Orden #102: una orden cancelada no puede avanzar.
Orden #102 - estado final: Cancelada
```

## 6. Cómo reconocerlo en un enunciado

- "el comportamiento **depende del estado**", "**ciclo de vida**", "**transiciones**"
- "en estado X **no se permite** hacer Y"
- Aparece un **diagrama de estados** o una lista de estados: pedido, expediente, semáforo, alarma (armada / desarmada / disparada), máquina expendedora.

## 7. Receta para un ejercicio nuevo

1. Dibujá el **diagrama de estados**: estados, operaciones y transiciones.
2. **Interfaz** `IEstado` con **un método por operación**, que recibe el contexto.
3. **Una clase por estado**. En cada método: o cambia el estado del contexto y devuelve un resultado, o rechaza la operación.
4. **Contexto** con `EstadoActual`, el estado inicial en el constructor, métodos que delegan y `CambiarEstado` `internal`.

```csharp
public interface IEstadoAlarma { string Armar(Alarma a); string Desarmar(Alarma a); string DetectarMovimiento(Alarma a); }

public class Desarmada : IEstadoAlarma
{
    public string Armar(Alarma a) { a.CambiarEstado(new Armada()); return "Alarma armada"; }
    public string Desarmar(Alarma a) => "Ya está desarmada";
    public string DetectarMovimiento(Alarma a) => "Ignorado (desarmada)";
}
public class Armada : IEstadoAlarma
{
    public string DetectarMovimiento(Alarma a) { a.CambiarEstado(new Disparada()); return "¡SIRENA!"; }
    ...
}
```

## 8. A tener en cuenta

- **Las transiciones las deciden los estados**, no el cliente. Ese es el corazón del patrón.
- Si los estados no tienen datos propios, se pueden reutilizar como instancias únicas en lugar de crear uno nuevo en cada transición.
- Un `enum Estado` se puede seguir usando **para mostrar o persistir** (el `Nombre`), pero el comportamiento tiene que estar en las clases.

## 9. No confundir con

- **Strategy (21)**: es el que más se confunde.

  | | State | Strategy |
  |---|---|---|
  | ¿Quién cambia el objeto? | **los propios estados** (transiciones internas) | **el cliente**, desde afuera |
  | ¿Se conocen entre sí? | sí: un estado sabe cuál es el siguiente | no: las estrategias son independientes |
  | Modela | un **ciclo de vida** | **algoritmos intercambiables** |
