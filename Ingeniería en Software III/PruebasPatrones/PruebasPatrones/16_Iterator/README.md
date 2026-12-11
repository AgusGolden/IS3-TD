# 16 · Iterator (Comportamiento)

> **En una frase:** un objeto que **recorre una colección elemento por elemento** sin que el que recorre sepa cómo está guardada por dentro.

> Los nombres reales llevan el prefijo `P16_Iterator_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Querés recorrer una colección **sin exponer su estructura interna**. Puede ser una lista, un árbol, una tabla paginada o datos que se traen de a poco.

- **Sin el patrón:** el catálogo expone su `List<Libro>` para que la recorran. Cualquiera puede modificarla, y si mañana se guarda en un árbol hay que cambiar a todos los que la usan.
- **Con el patrón:** el catálogo ofrece `CrearIterador()`. Se recorre siempre igual: `while (it.TieneSiguiente()) it.Siguiente();`, sin importar cómo están guardados los datos.

## 2. El ejemplo de este proyecto

Un **catálogo de libros** guarda sus libros en una lista privada. Para recorrerlo, entrega un iterador. La demo imprime todos los libros sin acceder nunca a la lista.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Iterator** | `IIterador<T>` (`TieneSiguiente()`, `Siguiente()`, `Reiniciar()`) | Domain |
| **ConcreteIterator** | `IteradorCatalogo`: guarda la posición actual | Domain |
| **Aggregate** | `IColeccionIterable<T>` (`CrearIterador()`) | Domain |
| **ConcreteAggregate** | `CatalogoLibros`: la lista es `private` | Domain |
| Elemento | `Libro` | Domain |

Este patrón **no tiene BLL**: es puramente una estructura de datos del dominio. La UI lo usa directo.

## 4. Cómo funciona paso a paso

```csharp
public class IteradorCatalogo : IIterador<Libro>
{
    private readonly CatalogoLibros _catalogo;
    private int _posicion = 0;                                   // el iterador lleva la cuenta

    public bool TieneSiguiente() => _posicion < _catalogo.Cantidad;
    public Libro Siguiente()
    {
        if (!TieneSiguiente()) throw new InvalidOperationException();
        return _catalogo.ObtenerEn(_posicion++);                 // ObtenerEn es internal
    }
}

// Uso:
var it = catalogo.CrearIterador();
while (it.TieneSiguiente()) Console.WriteLine(it.Siguiente().Titulo);
```

`ObtenerEn` es `internal`: solo el iterador, que está en el mismo ensamblado, puede usarlo. Desde la UI no se puede acceder por índice.

## 5. Lo que vas a ver (opción 16)

```text
- Design Patterns (GoF) (Gamma et al.)
- Clean Code (Robert C. Martin)
- Domain-Driven Design (Eric Evans)
```

## 6. Cómo reconocerlo en un enunciado

- "recorrer una colección **sin exponer su estructura**"
- "**distintas formas de recorrer**": al revés, filtrado, de a páginas, en profundidad o en anchura en un árbol
- "recorrer de la **misma forma** estructuras distintas"

## 7. Receta para un ejercicio nuevo

1. Interfaz de iterador (`TieneSiguiente`, `Siguiente`).
2. La colección guarda sus datos como `private` y tiene `CrearIterador()`.
3. Un iterador concreto por cada forma de recorrer (normal, inverso, filtrado…).

**En C# real** esto ya viene en el lenguaje: `IEnumerable<T>` / `IEnumerator<T>` y la palabra `yield return`. Con eso tu colección funciona con `foreach` y LINQ:

```csharp
public class CatalogoLibros : IEnumerable<Libro>
{
    private readonly List<Libro> _libros = new List<Libro>();
    public IEnumerator<Libro> GetEnumerator()
    {
        foreach (var l in _libros) yield return l;      // el compilador genera el iterador
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Libro> DeAutor(string autor)     // un "iterador filtrado"
    {
        foreach (var l in _libros) if (l.Autor == autor) yield return l;
    }
}
// foreach (var libro in catalogo) ...
```

Si en el examen piden **implementar el patrón**, hacelo a mano como en este ejemplo. Si es para un uso real, conviene `IEnumerable`.

## 8. A tener en cuenta

- Cada iterador tiene **su propia posición**: se pueden tener dos recorridos a la vez sobre la misma colección.
- Modificar la colección mientras se la recorre puede dar resultados raros. Las colecciones de .NET lanzan una excepción en ese caso.
- No devuelvas la lista interna "para que la recorran": eso rompe justamente lo que el patrón protege.

## 9. No confundir con

- **Visitor (23):** *aplica una operación* a cada elemento de una estructura. Iterator solo *recorre*. Se usan juntos a menudo.
- **Composite (08):** es la estructura de árbol; un Iterator puede recorrerla.
