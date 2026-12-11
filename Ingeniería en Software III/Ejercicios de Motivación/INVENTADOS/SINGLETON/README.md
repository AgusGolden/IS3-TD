# Singleton: turnos de una clínica

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: una clínica con turnos, una sesión única, una bitácora única y una configuración que se carga una vez.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Creacional.** El problema es *cuántas instancias* de ciertos objetos pueden existir y *cómo se llega a ellas*.

**2) ¿Qué patrón conviene?**
**Singleton.** Garantiza que una clase tenga **una sola instancia** y da un **punto de acceso global** a ella.

Las pistas del enunciado:
- "**una sola sesión activa**" y "**cualquier capa** tiene que saber quién está logueado" → `SessionManager`.
- "**bitácora única** con numeración correlativa": con dos bitácoras habría dos contadores y números repetidos → `Bitacora`.
- "se cargan **una sola vez**" → `ConfiguracionClinica`.
- "**varios hilos a la vez**" → la creación de la instancia tiene que ser *thread-safe*.

**¿Dónde NO conviene?**
- **En la BLL y en la DAL.** `TurnoBLL` o `UsuarioDAL` no necesitan ser únicas: se crean con `new`. Un singleton es estado global: abusar de él acopla todo y complica las pruebas.
- **En `CryptoManager`.** Es una **clase estática**, no un singleton, porque no tiene estado ni implementa ninguna interfaz. El singleton se justifica cuando el objeto **tiene estado** (la sesión, el contador) o tiene que poder **pasarse como objeto** (implementar una interfaz, inyectarse).

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `TurnosClinica/`.

## Diagrama de clases

```mermaid
classDiagram
    class SessionManager {
        <<singleton>>
        -_instancia$ : Lazy~SessionManager~
        -_usuario : Usuario
        -SessionManager()
        +Instancia$ : SessionManager
        +Usuario : Usuario
        +HaySesion : bool
        +Login(Usuario)
        +Logout()
        +UsuarioRequerido() Usuario
    }
    class Bitacora {
        <<singleton>>
        -_instancia$ : Bitacora
        -_ultimoNumero : long
        -Bitacora()
        +Instancia$ : Bitacora
        +Registrar(mensaje) EntradaBitacora
        +Entradas() IReadOnlyList
    }
    class ConfiguracionClinica {
        <<singleton>>
        -ConfiguracionClinica()
        +Instancia$ : ConfiguracionClinica
        +DuracionTurnoMinutos : int
        +MaximoIntentosLogin : int
        +HoraApertura : int
        +HoraCierre : int
    }
    class CryptoManager {
        <<static>>
        +Hash(texto)$ string
    }
    class Usuario {
        +NombreUsuario
        +Rol : Rol
        +HashClave
        +Bloqueado : bool
        +RegistrarIntentoFallido(max)
    }
    class Turno {
        +Id
        +Paciente : Paciente
        +Medico : string
        +Inicio / Fin
        +Estado : EstadoTurno
        +SeSuperponeCon(inicio, fin) bool
        +MarcarAtendido()
        +Cancelar()
    }
    class LoginBLL {
        +Login(usuario, clave) Usuario
        +Logout()
    }
    class TurnoBLL {
        +Asignar(paciente, medico, inicio) Turno
        +Atender(id)
        +Cancelar(id)
        +Agenda(medico)
    }
    SessionManager --> Usuario : usuario actual
    Bitacora ..> SessionManager : quién registra
    LoginBLL ..> SessionManager
    LoginBLL ..> Bitacora
    LoginBLL ..> ConfiguracionClinica
    LoginBLL ..> CryptoManager
    TurnoBLL ..> SessionManager : permisos
    TurnoBLL ..> Bitacora
    TurnoBLL ..> ConfiguracionClinica
    TurnoBLL --> Turno
    Turno --> Paciente
```

**Las tres partes de cada singleton:**

| Parte | Para qué |
|---|---|
| Constructor `private` | Nadie puede hacer `new`, ni siquiera por error. |
| Campo `static readonly` con la instancia | Es la única que existe. |
| Propiedad `static Instancia` | Es el punto de acceso global. |
| Clase `sealed` | Una subclase podría crear otra instancia. |

**Dos formas thread-safe de crear la instancia** (a propósito, una en cada clase):
- **`SessionManager` y `ConfiguracionClinica` usan `Lazy<T>`:** la instancia se crea **recién la primera vez que se pide**, y `Lazy<T>` garantiza que, si dos hilos la piden a la vez, el constructor corre una sola vez. Es la forma recomendada en .NET.
- **`Bitacora` usa inicialización temprana:** `static readonly Bitacora _instancia = new Bitacora();`. El CLR garantiza que el inicializador estático corre una sola vez y de forma thread-safe. El constructor estático vacío evita el *beforefieldinit*, así la instancia se crea en el primer uso de la clase y no antes.

**El *double-checked locking* clásico** (`if (inst == null) lock(...) if (inst == null) inst = new ...`) también funciona, pero es fácil escribirlo mal. `Lazy<T>` hace lo mismo y ya está probado.

**Que la *instancia* sea única no hace a su *estado* thread-safe.**
- **`SessionManager`** protege el usuario actual con `lock`, para que dos logins simultáneos no queden los dos aceptados.
- **`Bitacora`** numera con `Interlocked.Increment`, así ningún número se repite aunque registren 50 tareas a la vez.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Usuario`, `Paciente`, `Turno`, `EntradaBitacora` y los enums. Las reglas propias de cada entidad: superposición, transiciones de estado, bloqueo por intentos. |
| `DAL` | `UsuarioDAL` y `TurnoDAL`, en memoria (simulan las tablas). |
| `Services` | Los servicios transversales: `SessionManager`, `Bitacora`, `ConfiguracionClinica` (los tres singletons) y `CryptoManager`. No son reglas de negocio de la clínica. |
| `BLL` | `UsuarioBLL`, `LoginBLL` y `TurnoBLL`. Los **permisos por rol** son regla de negocio, así que se validan acá y no en la UI. |
| `UI` | Consola con los casos de prueba. `App.config` tiene los parámetros. |

**Lo que muestra el singleton entre capas:**
- **`TurnoBLL.Asignar(paciente, medico, inicio)` no recibe "quién asigna":** lo obtiene de `SessionManager.Instancia`.
- **`Bitacora` tampoco lo recibe:** también le pregunta al `SessionManager`.

Así la firma de los métodos habla solo del negocio.

## Casos de prueba

Se abre `TurnosClinica\TurnosClinica.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Recepción asigna turnos
  RECHAZADO Asignar sin haber iniciado sesión: Operación que requiere iniciar sesión.
  OK        Login de lgomez
  RECHAZADO Login de dra.paz con la sesión de lgomez abierta: Ya hay una sesión iniciada por 'lgomez'...
  OK        Turno 9:00 de Ana con dra.paz
  RECHAZADO Turno 9:15 de Juan con dra.paz (se superpone): dra.paz ya tiene un turno que se superpone con las 09:15.
  OK        Turno 9:30 de Juan con dra.paz
  RECHAZADO Turno 19:45 con dr.sosa (cierra a las 20): La clínica atiende de 8 a 20 h.
  OK        Turno 10:00 de Ana con dr.sosa
  RECHAZADO Recepción intenta atender el turno 1: Un Recepcionista no puede hacer esta operación (requiere: Medico).
  OK        Logout de lgomez

> La médica atiende
  OK        Login de dra.paz
  OK        Atender turno 1 (es suyo)
  RECHAZADO Atender turno 3 (es de dr.sosa): El turno 3 es de dr.sosa: solo lo puede atender ese médico.
  RECHAZADO Consultar la agenda de dr.sosa: Un médico solo puede consultar su propia agenda.

> Bloqueo por intentos fallidos (máximo en App.config: 3)
  RECHAZADO Login de dr.sosa con clave errónea (1..3): Usuario o contraseña incorrectos.
  RECHAZADO Login de dr.sosa con la clave correcta: El usuario está bloqueado. Contactar al administrador.

> Una sola instancia, aunque la pidan muchos hilos a la vez
  Instancias distintas de SessionManager vistas por 50 tareas: 1
  Veces que corrió el constructor privado: 1
  Entradas concurrentes: 50, números repetidos: 0
```

Al final se imprime la bitácora. Cada entrada tiene su número correlativo y el usuario que estaba logueado en ese momento (`anónimo` si no había sesión).
