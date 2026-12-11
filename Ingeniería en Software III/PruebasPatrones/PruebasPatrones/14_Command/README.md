# 14 · Command (Comportamiento)

> **En una frase:** cada acción se convierte en un **objeto** (con `Ejecutar()` y `Deshacer()`), así se puede pasar, guardar en un historial, encolar o deshacer.

> Los nombres reales llevan el prefijo `P14_Command_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Querés **separar** al que **pide** una acción (un botón, un menú, un control remoto) del que la **realiza** (el sistema real), y además poder **deshacerla**, **registrarla** o **ejecutarla más tarde**.

- **Sin el patrón:** el botón llama directo a `sistema.ActivarChorro(...)`. No queda registro de lo que se hizo, no hay forma de deshacer y el panel tiene que conocer cada método del sistema.
- **Con el patrón:** el panel recibe un `IComando` y llama a `Ejecutar()`. No sabe qué hace cada comando, pero puede guardarlo en una pila y después llamar a `Deshacer()`.

## 2. El ejemplo de este proyecto

Basado en `Patrones de diseño 01.pdf`: un **sistema automático contra incendios** que se puede conectar y desconectar y tiene tres tipos de chorro:
- **Directo**: salida del tamaño de la manguera.
- **De Ataque**: salida a 45 grados.
- **De Protección**: salida en abanico.

El enunciado dice que *"la implementación de los métodos aún no está definida"*. Por eso conviene Command: se diseña el panel contra la interfaz `IComando` y los detalles se resuelven después.

La demo conecta el sistema, activa tres chorros, muestra el **historial**, **deshace dos veces**, desconecta y **deshace la desconexión**, que reconecta y restaura el chorro que estaba activo.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Command** | `IComando` (`Nombre`, `Ejecutar()`, `Deshacer()`) | BLL |
| **ConcreteCommand** | `ConectarCommand`, `DesconectarCommand`, `ChorroDirectoCommand`, `ChorroAtaqueCommand`, `ChorroProteccionCommand` (los 3 chorros comparten la base `ComandoChorroBase`) | BLL |
| **Receiver** (hace el trabajo real) | `SistemaIncendios` | Domain |
| **Invoker** (dispara comandos) | `PanelControlIncendios` (`PresionarBoton`, `DeshacerUltimo`, `Historial`) | BLL |
| **Client** (arma los comandos) | `DemoCommand` | UI |

## 4. Cómo funciona paso a paso

```csharp
// ConcreteCommand: guarda lo necesario para deshacer
public string Ejecutar()
{
    _modoAnterior = _sistema.ModoChorro;            // ① recuerda el estado previo
    return _sistema.ActivarChorro(Nombre, Detalle); // ② delega en el Receiver
}
public string Deshacer() => _sistema.RestaurarChorro(_modoAnterior);   // ③ vuelve atrás

// Invoker: no sabe qué hace cada comando
public string PresionarBoton(IComando c) { string r = c.Ejecutar(); _historial.Push(c); return r; }
public string DeshacerUltimo()          { var c = _historial.Pop(); return c.Deshacer(); }
```

```text
Cliente ──crea──► ChorroAtaqueCommand(sistema) ──se lo da a──► Panel.PresionarBoton()
                                                                   │ Ejecutar()
                                                                   ▼
                                                     SistemaIncendios.ActivarChorro()
```

## 5. Lo que vas a ver (opción 14)

```text
[Sistema Incendios] Sistema CONECTADO y presurizado.
[Sistema Incendios] Activando Chorro Directo: salida del tamaño de la manguera.
[Sistema Incendios] Activando Chorro de Ataque: salida de agua a 45 grados.
[Sistema Incendios] Activando Chorro de Protección: salida en forma de abanico.
Historial (del más reciente al más viejo): Chorro de Protección <- Chorro de Ataque <- Chorro Directo <- Conectar
-- Deshacer dos veces --
[Panel] Deshaciendo 'Chorro de Protección': [Sistema Incendios] Se vuelve a Chorro de Ataque.
[Panel] Deshaciendo 'Chorro de Ataque': [Sistema Incendios] Se vuelve a Chorro Directo.
Modo actual: Chorro Directo
-- Desconectar y deshacer --
[Sistema Incendios] Sistema DESCONECTADO.
[Panel] Deshaciendo 'Desconectar': [Sistema Incendios] Sistema CONECTADO y presurizado. [Sistema Incendios] Se vuelve a Chorro Directo.
```

## 6. Cómo reconocerlo en un enunciado

- "**deshacer / rehacer**", "**historial** de operaciones", "**cola** de tareas", "ejecutar **más tarde**"
- "botones / menú / **control remoto** que disparan acciones"
- "la implementación de las acciones **todavía no está definida**" o "puede cambiar"
- "registrar (log) cada operación realizada"

## 7. Receta para un ejercicio nuevo

1. **Receiver**: la clase que sabe hacer el trabajo (`Televisor`, `Documento`, `CuentaBancaria`).
2. **Interfaz** `IComando` con `Ejecutar()`, y `Deshacer()` si se pide deshacer.
3. Un **comando concreto** por acción. Recibe el receiver por constructor y, si hace falta, guarda el estado previo para poder deshacer.
4. **Invoker**: ejecuta los comandos y los guarda en una `Stack<IComando>`.
5. El **cliente** crea los comandos y se los pasa al invoker.

```csharp
public class DepositarCommand : IComando
{
    private readonly Cuenta _cuenta; private readonly decimal _monto;
    public DepositarCommand(Cuenta c, decimal m) { _cuenta = c; _monto = m; }
    public void Ejecutar() => _cuenta.Depositar(_monto);
    public void Deshacer() => _cuenta.Extraer(_monto);     // la operación inversa
}
```

## 8. A tener en cuenta

- **Para deshacer, el comando tiene que guardar el estado anterior**, o saber cuál es la operación inversa. Es lo que hace `_modoAnterior`.
- El historial conviene que sea una `Stack<IComando>` (pila): se deshace primero lo último que se hizo.
- Si ahora los métodos del receiver son solo un `Console.WriteLine`, no importa: el diseño queda listo para cuando se implementen.

## 9. No confundir con

- **Strategy (21):** también encapsula comportamiento en un objeto, pero es **un algoritmo intercambiable**. Command es **una acción concreta** que se ejecuta, se guarda y se deshace.
- **Memento (18):** también sirve para deshacer, pero **guardando una foto del estado completo**. Command deshace **ejecutando la operación inversa**. Se pueden combinar.
