# 23 · Visitor (Comportamiento)

> **En una frase:** permite **agregar operaciones nuevas** a un grupo de clases **sin modificarlas**. Cada operación es una clase "visitante" con un método por cada tipo de elemento.

> Los nombres reales llevan el prefijo `P23_Visitor_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Tenés clases de dominio estables (`Libro`, `ProductoElectronico`) y te piden **cada vez más operaciones** sobre ellas: calcular impuestos, exportar a XML, calcular el costo de envío…

- **Sin el patrón:** a cada clase se le agrega `CalcularImpuesto()`, después `ExportarXml()`, después `CalcularEnvio()`… El dominio se llena de lógica que no le corresponde y hay que tocarlo con cada requisito nuevo.
- **Con el patrón:** las clases de dominio solo tienen `Aceptar(visitor)`. Cada operación nueva es **una clase visitante nueva**, y el dominio no se toca más.

## 2. El ejemplo de este proyecto

Un carrito con un **monitor** (electrónico) y un **libro**. Se aplican **dos operaciones** sin modificar esas clases:
1. **CalculadoraImpuestoVisitor**: 21% de IVA a los electrónicos y 0% a los libros (exentos).
2. **ExportadorTextoVisitor**: genera una línea XML por producto.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Element** | `IElementoComercial` (`Aceptar(IVisitor)`) | Domain |
| **ConcreteElement** | `ProductoElectronico`, `Libro` | Domain |
| **Visitor** | `IVisitor` (`VisitarElectronico(...)`, `VisitarLibro(...)`): **un método por tipo de elemento** | Domain |
| **ConcreteVisitor** | `CalculadoraImpuestoVisitor`, `ExportadorTextoVisitor` | BLL |
| Estructura | la `List<IElementoComercial>` del carrito | UI |

## 4. Cómo funciona paso a paso: el "doble despacho"

```csharp
// Cada elemento sabe qué método del visitor le corresponde
public class Libro : IElementoComercial
{
    public void Aceptar(IVisitor v) => v.VisitarLibro(this);        // ← "soy un Libro"
}

// Cada visitor tiene la lógica de la operación para cada tipo
public class CalculadoraImpuestoVisitor : IVisitor
{
    public void VisitarElectronico(ProductoElectronico e) { TotalImpuestos += e.Precio * 0.21m; }
    public void VisitarLibro(Libro l)                       { /* exento */ }
}

// Uso: recorrer y "dejar entrar" al visitor
foreach (var item in carrito) item.Aceptar(calcImpuestos);
```

**Doble despacho:** el método que termina ejecutándose depende de **dos** tipos: el del elemento (por eso se llama a `Aceptar`) y el del visitor (por eso se llama a `VisitarX`). Así se evita escribir `if (item is Libro) ... else if (item is ProductoElectronico)`.

## 5. Lo que vas a ver (opción 23)

```text
[Impuesto 21%] Monitor 24": $42.000,00
[Exento 0%] Patrones de Diseño: $0,00
Total impuestos: $42.000,00
<Electronico nombre="Monitor 24&quot;" precio="200000" />
<Libro titulo="Patrones de Diseño" precio="35000" />
```

## 6. Cómo reconocerlo en un enunciado

- "agregar **nuevas operaciones** sin **modificar** las clases existentes"
- "las clases son **estables**, pero las operaciones **cambian o crecen**"
- "la operación depende del **tipo concreto** de cada elemento": impuestos por tipo de producto, exportaciones, reportes sobre un árbol (Composite)

## 7. Receta para un ejercicio nuevo

1. **IVisitor** con un `VisitarX(X x)` por cada clase concreta de elemento.
2. **IElemento** con `Aceptar(IVisitor v)`. Cada clase concreta lo implementa como `v.VisitarX(this);`.
3. **Un visitor concreto por operación.** Si la operación acumula algo (un total o un texto), se guarda en propiedades del visitor.
4. Recorrés los elementos llamando a `Aceptar(visitor)` y después leés el resultado del visitor.

```csharp
public interface IVisitorEnvio { void VisitarMueble(Mueble m); void VisitarElectro(Electro e); }

public class CostoEnvioVisitor : IVisitorEnvio
{
    public decimal Total { get; private set; }
    public void VisitarMueble(Mueble m)  => Total += m.PesoKg * 500;   // flete pesado
    public void VisitarElectro(Electro e) => Total += 2000 + (e.Fragil ? 1000 : 0);
}
// foreach (var item in items) item.Aceptar(envio);   Console.WriteLine(envio.Total);
```

## 8. A tener en cuenta

- **Agregar una operación es fácil**: un visitor nuevo.
- **Agregar un tipo de elemento es difícil**: hay que sumar un `VisitarNuevo()` a la interfaz y a **todos** los visitors. Usalo cuando los *tipos* son estables y las *operaciones* son las que cambian.
- El visitor suele necesitar los datos del elemento, así que estos tienen que ser accesibles (propiedades públicas, al menos para leer).

## 9. No confundir con

- **Iterator (16):** solo *recorre*. Visitor *aplica una operación* a cada elemento. Muchas veces se usan juntos: se recorre con Iterator y se aplica un Visitor a cada elemento.
- **Strategy (21):** elige un algoritmo para **un** objeto. Visitor aplica una operación cuya lógica **cambia según el tipo** de cada elemento de un conjunto.
