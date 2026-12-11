# 21 · Strategy (Comportamiento)

> **En una frase:** una familia de **algoritmos intercambiables**, cada uno en su clase. El objeto que los usa puede **cambiar de algoritmo en tiempo de ejecución** sin cambiar su propio código.

> Los nombres reales llevan el prefijo `P21_Strategy_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Una misma tarea se puede hacer **de varias formas** y la elección **cambia según el caso o el cliente**.

- **Sin el patrón:** `if (abono == "Basico") ... else if (abono == "Plus") ... else if (abono == "Lujo") ...` dentro de `Alarma.Disparar()`. Cada abono nuevo obliga a modificar Alarma.
- **Con el patrón:** cada abono es una clase que implementa `IEstrategiaDisparo`. La alarma tiene **una** estrategia y le delega el trabajo. Cambiar de abono es cambiar el objeto.

## 2. El ejemplo de este proyecto

Basado en `Patrones de diseño 02.pdf` (sistema de alarmas con abonos). Cuando el sensor detecta movimiento, la alarma se dispara **según el abono contratado**:
- **Básico**: hace sonar la bocina (usa la frecuencia y el timbre de la alarma).
- **Plus**: llama por teléfono a la central.
- **Lujo**: transmite la cámara en vivo.

La demo empieza con Básico y el cliente **cambia de abono dos veces** con la alarma ya funcionando.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Strategy** | `IEstrategiaDisparo` (`Disparar(frecuencia, timbre)`) | Domain |
| **ConcreteStrategy** | `DisparoBasico`, `DisparoPlus`, `DisparoLujo` | BLL |
| **Context** | `Alarma` (tiene una estrategia y `CambiarEstrategia()`) | Domain |
| Cliente del contexto | `Sensor` (detecta movimiento y llama a `alarma.Disparar()`) | Domain |

## 4. Cómo funciona paso a paso

```csharp
public class Alarma                                         // Context
{
    private IEstrategiaDisparo _estrategia;
    public Alarma(int frec, int timbre, IEstrategiaDisparo inicial) { ...; _estrategia = inicial; }

    public void CambiarEstrategia(IEstrategiaDisparo nueva) => _estrategia = nueva;   // ① se cambia DESDE AFUERA
    public string Disparar() => _estrategia.Disparar(Frecuencia, Timbre);            // ② delega
}

// Uso
var alarma = new Alarma(440, 1, new DisparoBasico());
sensor.DetectarMovimiento(alarma);                  // bocina
alarma.CambiarEstrategia(new DisparoPlus());        // el cliente cambia de abono
sensor.DetectarMovimiento(alarma);                  // llamada a la central
```

## 5. Lo que vas a ver (opción 21)

```text
[Abono Básico] Haciendo sonar bocina (Frec: 440Hz, Timbre: 1).
-- Cliente cambia a Abono Plus --
[Abono Plus] Comunicando telefónicamente con la central de alarmas.
-- Cliente cambia dinámicamente a Abono Lujo --
[Abono Lujo] Activando transmisión de cámara en vivo en el sitio censado.
```

## 6. Cómo reconocerlo en un enunciado

- "**distintas formas** de calcular / procesar / enviar / ordenar…"
- "el cliente **elige** o **puede cambiar** el método" (abono, plan, forma de pago, tipo de envío)
- "evitar **condicionales extensos**", "agregar nuevos algoritmos sin modificar lo existente"
- Casos típicos: cálculo de envío, descuentos, impuestos, formas de pago, exportar a PDF, Excel o CSV.

## 7. Receta para un ejercicio nuevo

1. **Interfaz** con el método del algoritmo: `decimal CalcularEnvio(Pedido p)`.
2. **Una clase por algoritmo.**
3. **Contexto** con un campo de la interfaz, que se recibe por constructor, un `CambiarEstrategia(...)` y un método que delega.
4. El cliente (UI o BLL) decide qué estrategia pasar.

```csharp
public interface IEstrategiaEnvio { decimal Calcular(decimal peso); }
public class EnvioMoto     : IEstrategiaEnvio { public decimal Calcular(decimal kg) => 1500; }
public class EnvioCorreo   : IEstrategiaEnvio { public decimal Calcular(decimal kg) => 800 + kg * 200; }
public class RetiroLocal   : IEstrategiaEnvio { public decimal Calcular(decimal kg) => 0; }

public class Pedido
{
    private IEstrategiaEnvio _envio;
    public Pedido(IEstrategiaEnvio envio) { _envio = envio; }
    public void CambiarEnvio(IEstrategiaEnvio e) => _envio = e;
    public decimal CostoEnvio(decimal peso) => _envio.Calcular(peso);
}
```

## 8. A tener en cuenta

- Las estrategias **no se conocen entre sí** ni deciden cuándo cambiar: lo decide el cliente.
- Si una estrategia no necesita algún parámetro (Plus y Lujo ignoran la frecuencia), está bien: la interfaz es la misma para todas.
- No dejes al contexto sin estrategia. Acá el constructor y `CambiarEstrategia` rechazan `null`.

## 9. No confundir con

- **State (20):** ahí **los estados se cambian solos** según un ciclo de vida. En Strategy **el cliente** elige y cambia desde afuera. (La carpeta del ejercicio se llama *STRATEGY - STATE* justamente porque se parecen.)
- **Template Method (22):** varía **partes** de un algoritmo usando **herencia**. Strategy reemplaza el algoritmo **entero** usando **composición**, y se puede cambiar en tiempo de ejecución.
- **Command (14):** representa **una acción** para ejecutar, guardar o deshacer. Strategy representa **una forma de hacer** algo.
