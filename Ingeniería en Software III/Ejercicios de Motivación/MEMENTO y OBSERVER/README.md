# Memento y Observer

**Enunciado:** `Ejercicios de motivación.pdf`. Son dos ejercicios independientes, cada uno con su solución:

| Ejercicio | Patrón | Solución |
|---|---|---|
| 1. Juego de lucha: recuperar la salud anterior | **Memento** (comportamiento) | `JuegoLuchaMemento/` |
| 2. Revistas: notificar a los suscriptores | **Observer** (comportamiento) | `RevistasObserver/` |

---

## 1. Memento: juego de lucha 1 vs 1

**Por qué Memento:** el requisito es *"recuperar el estado de salud **anterior**"*. Hay que guardar un estado para restaurarlo después **sin exponer los detalles internos** del personaje. Si la salud tuviera un setter público, cualquiera podría ponerla en 100.

### Reglas implementadas

- Salud inicial 100 (rango 0 a 100), velocidad de 1 a 10 y características propias de cada jugador.
- Golpe débil −5, intermedio −10, fuerte −20. Con salud 0, el personaje pierde.
- **Antes de recibir un golpe**, se guarda el estado del defensor.
- Recibir un golpe **corta la racha**. Al dar **5 golpes seguidos**, el atacante vuelve a su salud anterior.

### Versión 1 y versión 2

La única diferencia está en el **caretaker**, el objeto que guarda los mementos. Ni el `Personaje` ni la `Pelea` cambian; se elige qué caretaker usar al crear la pelea.

| | Caretaker | Comportamiento |
|---|---|---|
| **V1** | `HistorialUltimoEstado` | Guarda un solo memento, y cada golpe recibido lo pisa. Una racha devuelve la salud previa al último golpe; una segunda racha seguida ya no tiene nada para recuperar. |
| **V2** | `HistorialPilaEstados` | Usa una **pila** de mementos. Cada racha saca uno y vuelve un paso atrás, así que recuperando varias veces se llega de nuevo a **100**. |

### Roles

| Rol | Clase |
|---|---|
| Originator | `Personaje`: crea el memento (`GuardarEstado`) y lo usa (`Restaurar`) |
| Memento | `Personaje.Memento`: clase **privada anidada**. Afuera solo circula como `IMementoPersonaje`, que no expone la salud |
| Caretaker | `IHistorialEstados`, con `HistorialUltimoEstado` (V1) y `HistorialPilaEstados` (V2) |

```mermaid
classDiagram
    class Personaje {
        +Nombre
        +Velocidad
        +Caracteristicas
        +Salud : int (private set)
        +RecibirGolpe(TipoGolpe) int
        +GuardarEstado() IMementoPersonaje
        +Restaurar(IMementoPersonaje)
    }
    class IMementoPersonaje {
        <<interface>>
        +Fecha
    }
    class Memento {
        <<private, anidada en Personaje>>
        +Origen : Personaje
        +Salud : int
    }
    class IHistorialEstados {
        <<interface>>
        +HayEstadoGuardado : bool
        +Guardar(IMementoPersonaje)
        +Recuperar() IMementoPersonaje
    }
    class HistorialUltimoEstado
    class HistorialPilaEstados
    class Pelea {
        +Golpear(atacante, TipoGolpe) ResultadoGolpe
    }
    IMementoPersonaje <|.. Memento
    Personaje ..> Memento : crea / lee
    IHistorialEstados <|.. HistorialUltimoEstado
    IHistorialEstados <|.. HistorialPilaEstados
    IHistorialEstados o--> IMementoPersonaje
    Pelea --> Personaje
    Pelea --> IHistorialEstados : uno por jugador
```

**Capas:**
- `Domain`: el `Personaje` con su memento.
- `BLL`: las reglas de la pelea (`Pelea`) y los caretakers.
- `UI`: la demo de las dos versiones.

La racha y el historial viven en la `Pelea`, no en el `Personaje`, porque son datos *del combate*, no del luchador.

Se abre `JuegoLuchaMemento\JuegoLuchaMemento.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
=== Versión 1: se guarda un solo estado ===
  (Toro queda en 65 después de tres golpes)
Toro encadena 5 golpes seguidos (racha 1):
  ¡Racha completa! Toro recupera su salud anterior: 70
Toro encadena 5 golpes seguidos (racha 2):
  Racha completa, pero Toro no tiene estados para recuperar.

=== Versión 2: pila de estados, se puede volver hasta 100 ===
  racha 1 -> 70   racha 2 -> 80   racha 3 -> 100
```

---

## 2. Observer: revistas y suscripciones

**Por qué Observer:** *"suscribirse a una o varias categorías y recibir una notificación **cada vez que** se publique una noticia"*. Es una relación **uno a muchos**: cuando el sujeto (la revista) cambia, todos los suscriptores se enteran, y la revista no necesita saber quiénes son en concreto.

### Roles

| Rol | Clase |
|---|---|
| Subject | `Revista`: una por categoría (Pesca, Deporte y Humor). Tiene `Suscribir`, `Desuscribir` y `Publicar` |
| Observer | `IObservadorNoticias.Notificar(Noticia)` |
| Concrete Observer | `Usuario`: guarda cada noticia en su bandeja, que es lo que vería en el celular |

```mermaid
classDiagram
    class Revista {
        +Nombre
        +Categoria
        -suscriptores : List~IObservadorNoticias~
        +Suscribir(IObservadorNoticias)
        +Desuscribir(IObservadorNoticias)
        +Publicar(Noticia) int
    }
    class IObservadorNoticias {
        <<interface>>
        +Notificar(Noticia)
    }
    class Usuario {
        +Nombre
        +Bandeja : IReadOnlyList~Noticia~
    }
    class Noticia {
        +Categoria
        +Titulo
        +FechaPublicacion
    }
    class EditorialBLL {
        +Suscribir(Usuario, params Categoria[])
        +Desuscribir(Usuario, Categoria)
        +Publicar(Categoria, titulo) int
    }
    Revista o--> IObservadorNoticias
    IObservadorNoticias <|.. Usuario
    Revista ..> Noticia
    EditorialBLL --> Revista : una por categoría
```

### Decisiones

- **La revista depende de la interfaz, no de `Usuario`.** Mañana puede suscribirse otra cosa (un servicio de mails, un widget) sin tocar `Revista`.
- **Se notifica sobre una copia de la lista**, así un suscriptor puede desuscribirse mientras recibe la notificación sin romper el recorrido.
- **Validaciones:**
  - no se permite suscribirse dos veces a la misma revista;
  - una revista no publica noticias de otra categoría.
- **Alternativa en C#:** el mismo patrón se puede resolver con `event` y delegados. Acá se usa la interfaz explícita para que se vean los roles del patrón.

**Capas:**
- `Domain`: `Revista`, `Usuario`, `Noticia` y la interfaz.
- `BLL`: `EditorialBLL`, con las tres revistas activas y los casos de uso.
- `UI`: la demo.

Se abre `RevistasObserver\RevistasObserver.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Ana se desuscribe de Humor y se publica otra noticia de Humor
  [Humor] "Manual para sobrevivir a un grupo de WhatsApp familiar" -> 1 notificado(s)

> Notificaciones recibidas en cada celular
  Ana (2):    Pesca, Humor (la anterior a desuscribirse)
  Bruno (1):  Deporte
  Carla (4):  todas
```
