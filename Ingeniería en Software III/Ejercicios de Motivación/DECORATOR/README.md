# Decorator (y AOP con AspectInjector): sistema de notificaciones

**Enunciado:** `Ejercicios de motivación 13-06.pdf`. Son dos partes, resueltas en una misma solución (`Notificaciones/`):

1. Notificaciones por **Email, SMS o WhatsApp**, con una base **sin extras** a la que después se le agregan **encriptación, historial y prioridad sin modificar la clase base**. También el envío de correo para **restablecer la contraseña**.
2. La librería **AspectInjector**, en dos versiones:
   - a) registrar en una bitácora el inicio y el fin de un método;
   - b) registrar una sola línea con el tiempo de ejecución.

---

## Parte 1: Decorator

**Por qué Decorator:** la frase clave es *"**sin modificar la clase base**, agregar funcionalidades como encriptación, historial y prioridad"*. Con herencia harían falta `EmailEncriptado`, `EmailEncriptadoConHistorial`, `SmsConPrioridad`... una clase por combinación. Con Decorator, cada funcionalidad es **un envoltorio** con la misma interfaz, y se apilan como se quiera **en tiempo de ejecución**.

### Roles

| Rol | Clase | Capa |
|---|---|---|
| Component | `INotificador` | Domain |
| Concrete Components | `EmailNotificador` (SMTP real), `SmsNotificador` y `WhatsAppNotificador` (simulados) | Services |
| Decorator base | `NotificadorDecorator`: envuelve un `INotificador` y delega | BLL |
| Concrete Decorators | `EncriptacionDecorator` (AES-256), `PrioridadDecorator`, `HistorialDecorator` | BLL |

```mermaid
classDiagram
    class INotificador {
        <<interface>>
        +Canal : string
        +Enviar(Mensaje)
    }
    class EmailNotificador
    class SmsNotificador
    class WhatsAppNotificador
    class NotificadorDecorator {
        <<abstract>>
        #Interno : INotificador
        +Enviar(Mensaje)
    }
    class EncriptacionDecorator {
        -encriptador : IEncriptador
    }
    class PrioridadDecorator {
        -prioridad : Prioridad
    }
    class HistorialDecorator {
        -historial : IHistorialNotificacionesRepository
    }
    class RecuperacionPasswordBLL {
        +SolicitarRestablecimiento(email)
        +ValidarCodigo(email, codigo) bool
    }
    INotificador <|.. EmailNotificador
    INotificador <|.. SmsNotificador
    INotificador <|.. WhatsAppNotificador
    INotificador <|.. NotificadorDecorator
    NotificadorDecorator o--> INotificador : envuelve
    NotificadorDecorator <|-- EncriptacionDecorator
    NotificadorDecorator <|-- PrioridadDecorator
    NotificadorDecorator <|-- HistorialDecorator
    RecuperacionPasswordBLL --> INotificador
```

### Cómo se componen

```csharp
// Prioridad -> Encriptación -> Historial -> WhatsApp
INotificador whatsappSeguro =
    new PrioridadDecorator(
        new EncriptacionDecorator(
            new HistorialDecorator(whatsapp, historial),
            encriptador),
        Prioridad.Alta);
```

**El orden importa.** El mensaje atraviesa las capas de afuera hacia adentro. El `HistorialDecorator` va **pegado al canal** por dos motivos:

- registra el mensaje **tal como se envió**, ya encriptado y con prioridad;
- registra **solo si el envío no falló**.

Durante el desarrollo lo puse primero afuera y el historial quedaba con "Normal / no encriptado", porque veía el mensaje antes de que lo transformaran. Es un error típico de este patrón.

### Restablecimiento de contraseña

`RecuperacionPasswordBLL` recibe un `INotificador` ya armado. La UI le pasa `Email + Prioridad alta + Historial`, pero el caso de uso no sabe qué decoradores tiene.

- Genera un **código de 6 dígitos** con un generador criptográfico. No usa `Random`.
- Guarda solo el **hash** del código (SHA-256), nunca el código en texto plano, con **vencimiento de 15 minutos**.
- El código es **de un solo uso**: si se valida bien, se descarta.
- El correo se envía con `System.Net.Mail`. En la demo, `SmtpClient` usa `SpecifiedPickupDirectory` y deja el correo como un archivo `.eml`, en lugar de mandarlo a internet. Para tu trabajo anual solo cambia la función que crea el `SmtpClient` (host, puerto, credenciales), no el resto.

### Decisiones

- **`Mensaje` es inmutable.** Cada decorador que necesita cambiarlo obtiene una copia (`ConCuerpo`, `ConPrioridad`), así ninguno altera lo que vio otro.
- **Encriptar dos veces lanza un error**, porque eso indica que el decorador se aplicó dos veces por accidente.
- **Las clases base no se modificaron** para agregar nada de esto.

---

## Parte 2: AOP con AspectInjector

Un **aspecto** es un comportamiento transversal (logging, medición, seguridad) que se **"teje"** en los métodos en tiempo de compilación. Se marca el método con un atributo y su código no cambia. Es la misma idea que el Decorator, pero aplicada a *cualquier método*, sin envolver objetos a mano.

Los dos aspectos están en la capa `Services` (carpeta `Aspectos`) y escriben en `bitacora.log`, junto al ejecutable.

| Versión | Atributo | Advice | Qué escribe |
|---|---|---|---|
| a) | `[Bitacora]` | `Kind.Before` + `Kind.After` | Una línea `INICIO` y una `FIN`, con fecha y hora |
| b) | `[Cronometrado]` | `Kind.Around` + `Stopwatch` | **Una sola línea** al terminar, con los milisegundos. Se registra aunque el método falle (`finally`) |

**Dónde se aplican:**
- `[Bitacora]` en `RecuperacionPasswordBLL.SolicitarRestablecimiento` y en `ValidarCodigo`.
- `[Cronometrado]` en `EmailNotificador.Enviar` y en `WhatsAppNotificador.Enviar`. Este último tiene un `Thread.Sleep(1000)` que simula la latencia de la API, como sugiere el enunciado.

```csharp
[Aspect(Scope.Global)]
[Injection(typeof(CronometradoAttribute))]
public sealed class CronometradoAttribute : Attribute
{
    [Advice(Kind.Around, Targets = Target.Method)]
    public object Medir([Argument(Source.Name)] string metodo,
                        [Argument(Source.Arguments)] object[] args,
                        [Argument(Source.Target)] Func<object[], object> original)
    { /* Stopwatch + original(args) + escribir en finally */ }
}
```

**Paquete:** `AspectInjector` 2.9.0 (NuGet). Está referenciado en `Services`, que define los aspectos y también los aplica (canales), en `BLL`, que los aplica en `RecuperacionPasswordBLL`, y en `UI`, que configura la bitácora: el tejido ocurre en cada proyecto que usa los atributos.

---

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Mensaje`, `INotificador`, `Prioridad`, `CodigoRecuperacion` y las interfaces de los repositorios. |
| `DAL` | El historial de notificaciones y los códigos de recuperación, en memoria. |
| `Services` | Servicios técnicos y transversales: los canales concretos (`Notificadores`: SMTP, SMS y WhatsApp), el encriptador AES (`Seguridad`) y los aspectos con la bitácora (`Aspectos`). |
| `BLL` | Los decoradores y el restablecimiento de contraseña. |
| `UI` | La raíz de composición: arma los decoradores y la demo. |

## Ejecutar

Se abre `Notificaciones\Notificaciones.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
3. Restablecimiento de contraseña por email (prioridad alta + historial)
  Correo generado: 5caffc65-....eml (X-Priority: 1)
  El usuario lee el código del correo: 486996
  Valida 486997 (incorrecto): False
  Valida 486996 (correcto):   True
  Reusa 486996:               False  (es de un solo uso)

4. Historial de notificaciones (lo cargó HistorialDecorator)
  WhatsApp +54 11 5555-0002     Alta   encriptado: sí
  SMS      +54 11 5555-0001     Normal encriptado: no
  Email    alumno@ejemplo.com   Alta   encriptado: no

5. Bitácora de aspectos (bitacora.log)
  TIEMPO  WhatsAppNotificador.Enviar tardó 1003 ms
  INICIO  RecuperacionPasswordBLL.SolicitarRestablecimiento
  TIEMPO  EmailNotificador.Enviar tardó 11 ms
  FIN     RecuperacionPasswordBLL.SolicitarRestablecimiento
```
