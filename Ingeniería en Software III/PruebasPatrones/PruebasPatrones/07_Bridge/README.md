# 07 · Bridge (Estructural)

> **En una frase:** separa algo que varía en **dos dimensiones** en dos jerarquías independientes unidas por una referencia (el "puente"), para no tener una subclase por cada combinación.

> Los nombres reales llevan el prefijo `P07_Bridge_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Tenés **tipos de mensaje** (Alerta, Informe) y **canales** (Email, SMS).

- **Sin el patrón:** `AlertaEmail`, `AlertaSms`, `InformeEmail`, `InformeSms`… Con 3 mensajes y 4 canales son **12 clases**. Agregar un canal obliga a crear una clase por cada tipo de mensaje (explosión **N × M**).
- **Con el patrón:** 3 clases de mensaje + 4 de canal = **7 clases**. Cada mensaje **tiene un** canal y las combinaciones se arman al crear el objeto.

## 2. El ejemplo de este proyecto

Un sistema de notificaciones:
- **Qué se envía** (abstracción): `MensajeAlerta` (título urgente y texto en mayúsculas) o `MensajeInforme` (texto normal).
- **Por dónde se envía** (implementación): `CanalEmail` o `CanalSms`.

La demo combina: alerta por SMS, alerta por email e informe por email, **sin ninguna clase "AlertaSms"**.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Abstraction** | `MensajeBase` (tiene un campo `Canal` → el puente) | BLL |
| **RefinedAbstraction** | `MensajeAlerta`, `MensajeInforme` | BLL |
| **Implementor** | `ICanalEnvio` (`Enviar(titulo, cuerpo)`) | Services |
| **ConcreteImplementor** | `CanalEmail`, `CanalSms` | Services |

Cómo se reparte entre capas: la *lógica de qué decir* está en BLL, y el *medio técnico de envío* en Services.

## 4. Cómo funciona paso a paso

```csharp
public abstract class MensajeBase
{
    protected readonly ICanalEnvio Canal;                          // ← EL PUENTE
    protected MensajeBase(ICanalEnvio canal) { Canal = canal; }
    public abstract void Despachar(string contenido);
}

public class MensajeAlerta : MensajeBase
{
    public MensajeAlerta(ICanalEnvio canal) : base(canal) { }
    public override void Despachar(string contenido)
        => Canal.Enviar("¡ALERTA URGENTE!", contenido.ToUpper());  // decide QUÉ; el canal decide CÓMO
}

// Combinación elegida al construir:
new MensajeAlerta(new CanalSms()).Despachar("Servidor caído");
```

## 5. Lo que vas a ver (opción 7)

```text
[SMS] ¡ALERTA URGENTE!: SERVIDOR CAÍDO
[Email] Asunto: ¡ALERTA URGENTE! | Cuerpo: DISCO AL 95%
[Email] Asunto: Informe Diario | Cuerpo: Se completaron 12 reparaciones hoy.
```

## 6. Cómo reconocerlo en un enunciado

- Aparecen **dos listas que se combinan**: "tipos de X **y** formas de Y" (figuras × colores, reportes × formatos, controles × sistemas operativos).
- "evitar la **explosión de subclases**"
- "poder agregar nuevos tipos **en cualquiera de las dos dimensiones** sin tocar la otra"

## 7. Receta para un ejercicio nuevo

1. Identificá las **dos dimensiones**. Una es "qué es" (abstracción) y la otra "cómo se hace" (implementación).
2. Interfaz para la implementación (`IFormatoExportacion`) y sus clases concretas.
3. Clase abstracta para la abstracción, que **recibe la interfaz por constructor** y la guarda.
4. Subclases de la abstracción que usan ese campo.

```csharp
public interface IFormato { void Escribir(string titulo, IEnumerable<string> filas); }
public class FormatoPdf : IFormato { ... }   public class FormatoExcel : IFormato { ... }

public abstract class Reporte
{
    protected readonly IFormato Formato;
    protected Reporte(IFormato f) { Formato = f; }
    public abstract void Generar();
}
public class ReporteVentas : Reporte
{
    public ReporteVentas(IFormato f) : base(f) { }
    public override void Generar() => Formato.Escribir("Ventas", ObtenerFilas());
}
```

## 8. A tener en cuenta

- Si solo hay **una** dimensión que varía, no es Bridge: es Strategy o simple polimorfismo.
- El puente se fija normalmente al **construir** el objeto, aunque podría cambiarse después.
- La cuenta "N + M clases en lugar de N × M" es la forma más rápida de justificar el patrón en un examen.

## 9. No confundir con

- **Strategy (21):** también delega en una interfaz, pero hay una sola jerarquía (el contexto **no** tiene subclases). En Bridge **las dos** partes tienen jerarquía propia.
- **Adapter (06):** se usa *después* para compatibilizar algo que ya existe. Bridge se diseña *desde el principio* para separar las dos dimensiones.
