# 19 · Observer (Comportamiento)

> **En una frase:** objetos que se **suscriben** a otro y reciben **un aviso automático** cada vez que pasa algo, sin que el emisor sepa qué hace cada uno.

> Los nombres reales llevan el prefijo `P19_Observer_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Cuando algo cambia en un objeto, **varios otros tienen que enterarse**, y la lista de interesados cambia con el tiempo.

- **Sin el patrón:** la revista tiene `if (juanQuiere) avisarAJuan(); if (lauraQuiere) avisarALaura();`. Cada suscriptor nuevo obliga a tocar el código de la revista, y los interesados tienen que preguntar a cada rato "¿hay algo nuevo?".
- **Con el patrón:** la revista tiene una **lista de suscriptores** (`IObserver`). Al publicar, recorre la lista y llama a `Actualizar()`. Cualquiera puede suscribirse o desuscribirse en tiempo de ejecución.

## 2. El ejemplo de este proyecto

Basado en `Ejercicios de motivación.pdf`, ejercicio 2: **revistas electrónicas** por categoría (Pesca, Deporte, Humor) y usuarios que se suscriben desde una app móvil.

- Juan se suscribe a Pesca y Deporte; Laura a Deporte y Humor.
- Se publica en Deporte → les llega a los dos. Se publica en Pesca → le llega solo a Juan.
- Juan **se desuscribe** de Deporte → la próxima noticia de Deporte le llega solo a Laura.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Subject** | `ISubject` (`Suscribir`, `Desuscribir`, `Notificar`) | Domain |
| **ConcreteSubject** | `RevistaElectronica` (lista de suscriptores + `PublicarNoticia`) | Domain |
| **Observer** | `IObserver` (`Actualizar(noticia)`) | Domain |
| **ConcreteObserver** | `SuscriptorMovil` | BLL |
| Dato del evento | `Noticia` | Domain |

## 4. Cómo funciona paso a paso

```csharp
public class RevistaElectronica : ISubject
{
    private readonly List<IObserver> _suscriptores = new List<IObserver>();

    public void Suscribir(IObserver o)   { if (!_suscriptores.Contains(o)) _suscriptores.Add(o); }
    public void Desuscribir(IObserver o) => _suscriptores.Remove(o);

    public IList<string> PublicarNoticia(string titular)       // ① ocurre el evento
    {
        var noticia = new Noticia { Categoria = Categoria, Titular = titular };
        return Notificar(noticia);
    }
    public IList<string> Notificar(Noticia n)                  // ② avisa a TODOS los suscriptos
    {
        var avisos = new List<string>();
        foreach (var s in _suscriptores) avisos.Add(s.Actualizar(n));   // ③ no sabe qué hace cada uno
        return avisos;
    }
}
```

## 5. Lo que vas a ver (opción 19)

```text
[Notificación en app de Juan] Nueva noticia en Deporte: 'Final del torneo nacional este domingo'
[Notificación en app de Laura] Nueva noticia en Deporte: 'Final del torneo nacional este domingo'
[Notificación en app de Juan] Nueva noticia en Pesca: 'Temporada de pejerrey en la laguna'
-- Juan se desuscribe de Deporte --
[Notificación en app de Laura] Nueva noticia en Deporte: 'Resultados de la fecha'
```

## 6. Cómo reconocerlo en un enunciado

- "**suscribirse / desuscribirse**", "**notificar automáticamente**", "cuando X cambia, avisar a…"
- "varios componentes deben **reaccionar** a un evento"
- Casos típicos: newsletter, cambios de stock, alertas de precio, al guardar una reparación refrescar la grilla y enviar un mail.

## 7. Receta para un ejercicio nuevo

1. **IObserver** con un método `Actualizar(datosDelEvento)`.
2. **Subject** con una `List<IObserver>`, `Suscribir`, `Desuscribir` y `Notificar`.
3. En el método del Subject donde ocurre el cambio, al final se llama a `Notificar(...)`.
4. Cada **observer concreto** decide qué hacer: mostrar, guardar, mandar un mail…

```csharp
public class Producto : ISubject
{
    private readonly List<IObserver> _obs = new List<IObserver>();
    private int _stock;
    public void Suscribir(IObserver o) => _obs.Add(o);
    public void Desuscribir(IObserver o) => _obs.Remove(o);
    public int Stock
    {
        get => _stock;
        set { _stock = value; if (value < 5) Notificar(); }   // el evento: stock bajo
    }
    private void Notificar() { foreach (var o in _obs) o.Actualizar(this); }
}
```

**En C# real** existe una forma nativa: los `event` / `EventHandler`. En el examen suele pedirse la versión con interfaces, como acá.

## 8. A tener en cuenta

- El Subject **no conoce las clases concretas** de sus observers, solo la interfaz. Por eso se pueden agregar tipos nuevos de observer sin tocarlo.
- **Evitá suscripciones repetidas**: acá `Suscribir` controla con `Contains`.
- Si un observer se desuscribe *durante* la notificación, modificar la lista mientras se la recorre da error. Si puede pasar, recorré una copia (`_suscriptores.ToList()`).
- Los observers que nunca se desuscriben siguen ocupando memoria (*memory leak*).

## 9. No confundir con

- **Mediator (17):** coordina en los dos sentidos y tiene reglas. Observer solo **avisa** a los suscriptores, en un sentido.
- **Chain of Responsibility (13):** la solicitud la atiende **uno**. En Observer el evento les llega a **todos**.
