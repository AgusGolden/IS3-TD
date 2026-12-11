# Iterator: reproductor de música

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: un reproductor que recorre playlists en memoria y un catálogo paginado, en orden, aleatorio, filtrado o repetido.

## Respuestas

**1) ¿Qué categoría de problema es?**
**De comportamiento.** El problema es **cómo recorrer** colecciones distintas de una forma uniforme, sin conocer su estructura interna.

**2) ¿Qué patrón conviene?**
**Iterator.** Provee una forma de acceder **secuencialmente** a los elementos de un agregado **sin exponer su representación interna**.

Las pistas del enunciado:
- "reproducir **desde cualquiera de las dos**" y "**no debe conocer** cómo está guardada": hay una sola interfaz de recorrido (`IIterador<T>`) para estructuras distintas (un arreglo privado y páginas de la base).
- "**varias formas**" de recorrer la misma colección: cada forma es un iterador distinto, y la colección no se llena de métodos.
- "avanzar **por separado**": cada iterador guarda **su propia posición**.
- "**solo las páginas necesarias**": el iterador carga de forma diferida (*lazy*).
- "**combinaciones**" sin una variante por cada una: hay iteradores que **envuelven** a otros (`IteradorFiltrado`, `IteradorRepetir`).

**¿Cómo lo resuelve .NET de forma nativa?** El patrón está en el lenguaje:

| GoF | .NET |
|---|---|
| Iterator | `IEnumerator<T>`: `MoveNext()`, `Current`, `Reset()` |
| Aggregate | `IEnumerable<T>`: `GetEnumerator()` |
| `while (it.HaySiguiente()) it.Siguiente()` | `foreach` |
| Escribir el iterador a mano | `yield return`: el compilador genera la clase del iterador |

El ejercicio usa **las dos cosas**:
- `IIterador<T>` explícito, para ver el patrón;
- `Playlist` también implementa `IEnumerable<Cancion>` con `yield`, así que `foreach` y LINQ funcionan.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `ReproductorPlaylist/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class IIterador~T~ {
        <<interface>>
        +HaySiguiente() bool
        +Siguiente() T
        +Reiniciar()
    }
    class IColeccionIterable~T~ {
        <<interface>>
        +CrearIterador() IIterador~T~
    }
    class Playlist {
        <<ConcreteAggregate>>
        -canciones : Cancion[]
        ~Version : int
        +Agregar(Cancion)
        +Quitar(id)
        +CrearIterador() IIterador
        +CrearIterador(modo, semilla) IIterador
        +GetEnumerator() IEnumerator
    }
    class IteradorSecuencial {
        -posicion
        -versionInicial
    }
    class IteradorAleatorio {
        -orden : int[]
        -posicion
    }
    class IteradorFiltrado~T~ {
        -interno : IIterador~T~
        -filtro : Func~T,bool~
    }
    class IteradorRepetir~T~ {
        -interno : IIterador~T~
        -vueltas
    }
    class IteradorCatalogo {
        -paginaActual
        -numeroPagina
    }
    class CatalogoDAL {
        +ObtenerPagina(pagina, tamanio)
        +PaginasLeidas
    }
    class ReproductorBLL {
        <<Client>>
        +Reproducir(IIterador, maximo, tiempo)
    }
    IColeccionIterable~T~ <|.. Playlist
    IIterador~T~ <|.. IteradorSecuencial
    IIterador~T~ <|.. IteradorAleatorio
    IIterador~T~ <|.. IteradorFiltrado~T~
    IIterador~T~ <|.. IteradorRepetir~T~
    IIterador~T~ <|.. IteradorCatalogo
    Playlist ..> IteradorSecuencial : crea
    Playlist ..> IteradorAleatorio : crea
    IteradorFiltrado~T~ o-- IIterador~T~ : envuelve
    IteradorRepetir~T~ o-- IIterador~T~ : envuelve
    IteradorCatalogo --> CatalogoDAL : página a página
    ReproductorBLL ..> IIterador~T~
```

**Decisiones:**
- **La playlist esconde su estructura.** Es un arreglo privado que crece de a duplicaciones. Los iteradores acceden por miembros `internal` (`En(i)`, `Version`), que fuera del Domain no se ven.
- **Aleatorio sin repetir:** el iterador baraja los **índices** una vez al crearse, con Fisher-Yates y la semilla dada. La playlist no se desordena.
- **Los iteradores que envuelven** son decoradores de iteradores: aplican a cualquier otro, incluso al del catálogo. Así, "aleatorio + filtrado + repetir" no necesita una clase propia.
- **Carga diferida en el catálogo:** `IteradorCatalogo` pide la página siguiente recién cuando se termina la actual. Para encontrar 5 temas de jazz largos lee 3 páginas de 20.
- **Fail-fast**, igual que `List<T>`: cada cambio incrementa `Version`, y si la versión cambió desde que se creó el iterador, lanza `InvalidOperationException`. Así no se saltean ni se repiten canciones en silencio.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Cancion`, `Playlist` (el agregado) y `Iteradores/`: la interfaz y los iteradores de la playlist, que necesitan acceso `internal` a su estructura. |
| `DAL` | `CatalogoDAL`: 1.000 canciones que solo se leen por página, y cuenta las páginas leídas. |
| `BLL` | `IteradorCatalogo` (necesita la DAL, por eso está acá), `CatalogoBLL` y `ReproductorBLL` (el cliente, con el corte por cantidad o tiempo). |
| `UI` | Casos de prueba. |

No hay `Services`: no hay nada transversal ni externo.

## Casos de prueba

Se abre `ReproductorPlaylist\ReproductorPlaylist.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Mismo cliente (ReproductorBLL), distintos iteradores
  En orden                                       [10 temas, 51:23]
      ids: 3 8 15 16 23 42 57 61 77 90
  Aleatorio (semilla 7)                          [10 temas, 51:23]
      ids: 23 8 77 57 90 15 3 42 61 16
  Aleatorio (semilla 7, otra vez)                [10 temas, 51:23]
      ids: 23 8 77 57 90 15 3 42 61 16
  Aleatorio (semilla 99)                         [10 temas, 51:23]
      ids: 16 15 57 8 3 42 90 77 61 23

> Iteradores que envuelven a otros: se combinan sin escribir uno por combinación
  Aleatorio + solo electrónica                   [3 temas, 14:02]
      ids: 8 57 16
  En orden + sin explícitas                      [9 temas, 46:08]
  Las de menos de 4 min, repetidas 3 vueltas     [9 temas, 31:27]
      ids: 57 61 90 57 61 90 57 61 90
  En orden, cortando a los 20 minutos            [3 temas, 16:44]

> Dos iteradores sobre la misma playlist avanzan por separado
  a va por: Tema 0016 - Nébula   b va por: Tema 0003 - Orquesta Arrabal

> El catálogo de 1.000 canciones se recorre por páginas, solo las que hacen falta
  Primeros 5 temas de jazz de más de 6 min       [5 temas, 34:08]
      ids: 14 34 64 101 105
  Páginas leídas de la base: 3 (de 20)

> Modificar la playlist mientras se la recorre (fail-fast)
  RECHAZADO con el iterador propio: La playlist 'Viaje a la costa' se modificó durante el recorrido.
  RECHAZADO con foreach: La playlist 'Viaje a la costa' se modificó durante el recorrido.
```

**Para verificar el filtro:** "aleatorio + solo electrónica" da `8 57 16`, que son las canciones de electrónica en el mismo orden que el shuffle de semilla 7 (`23 8 77 57 90 15 3 42 61 16`).
