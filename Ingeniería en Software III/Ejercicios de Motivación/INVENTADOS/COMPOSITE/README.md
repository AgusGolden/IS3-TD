# Composite: kits de insumos informáticos

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: una tienda vende productos sueltos y kits que contienen productos y otros kits.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Estructural.** El problema es cómo **componer objetos en estructuras de árbol** (un kit contiene kits que contienen productos) y tratar a la parte y al todo de la misma manera.

**2) ¿Qué patrón conviene?**
**Composite.** Compone objetos en estructuras de árbol para representar jerarquías **parte-todo**, y permite que el cliente trate igual a los objetos individuales y a los compuestos.

Las pistas del enunciado:
- "un kit agrupa productos **y también otros kits**": es una estructura **recursiva**, con profundidad arbitraria.
- "funcionar **igual para un producto suelto que para un kit**, sin preguntar qué es": es la interfaz común (`ItemCatalogo`).
- "precio = **suma** de los componentes", "peso = **suma**", "stock = cuántos se pueden **armar**": cada operación del compuesto se resuelve **delegando en los hijos** y combinando sus resultados.

**¿Transparencia o seguridad?** GoF plantea las dos opciones.

| Opción | Dónde va `Agregar` | Ventaja | Desventaja |
|---|---|---|---|
| **Transparencia** | En el componente (`ItemCatalogo`) | El cliente nunca pregunta el tipo. | `Producto.Agregar` existiría y tendría que lanzar una excepción. |
| **Seguridad** (la elegida) | Solo en `Kit` | Agregarle hijos a un producto **no compila**. | Para *modificar* un kit hay que tener un `Kit` (lo resuelve `CatalogoBLL.AgregarAKit`). |

Para **recorrer** sin preguntar el tipo, `ItemCatalogo` expone `Hijos`, que es vacío en las hojas.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `KitsInformatica/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class ItemCatalogo {
        <<abstract>>
        +Codigo
        +Nombre
        +Precio : decimal*
        +PesoKg : decimal*
        +StockDisponible : int*
        +Hijos : IEnumerable~LineaKit~*
        +Explotar(cantidad) IDictionary~Producto,int~*
        +Contiene(ItemCatalogo) bool*
    }
    class Producto {
        <<Leaf>>
        +Stock : int
        +DescontarStock(cantidad)
    }
    class Kit {
        <<Composite>>
        +Descuento : decimal
        +PrecioSinDescuento
        +Agregar(item, cantidad) Kit
        +Quitar(item)
    }
    class LineaKit {
        +Item : ItemCatalogo
        +Cantidad : int
    }
    class VentaBLL {
        +CotizarEnvio(ItemCatalogo, cantidad)
        +Vender(codigo, cantidad)
    }
    class CatalogoBLL {
        +Obtener(codigo) ItemCatalogo
        +CrearKit(...)
        +AgregarAKit(kit, item, cantidad)
    }
    ItemCatalogo <|-- Producto
    ItemCatalogo <|-- Kit
    Kit "1" *-- "1..*" LineaKit
    LineaKit --> ItemCatalogo
    VentaBLL ..> ItemCatalogo
    CatalogoBLL ..> ItemCatalogo
```

**Cómo resuelve cada operación el Composite:**

| Operación | `Producto` (hoja) | `Kit` (compuesto) |
|---|---|---|
| `Precio` | su precio | Σ (precio del hijo × cantidad) × (1 − descuento) |
| `PesoKg` | su peso | Σ (peso del hijo × cantidad) |
| `Explotar(n)` | `{ este: n }` | Une la explosión de cada hijo por `cantidad × n`, **sumando** los productos repetidos. |
| `StockDisponible` | su stock | mín (stock ÷ unidades necesarias) **sobre la explosión**, no sobre los hijos directos. |
| `Contiene(x)` | ¿soy `x`? | ¿soy `x` o algún hijo contiene a `x`? |

**Decisiones:**
- **El stock se calcula sobre la explosión.** Si fuera el mínimo de los `StockDisponible` de los hijos, un producto que aparece en dos ramas (por ejemplo, el mouse en dos combos) se contaría dos veces.
- **Los ciclos se detectan con `Contiene`.** Antes de agregar `item` a `kit`, se pregunta `item.Contiene(kit)`. Si se permitiera el ciclo, calcular el precio sería una recursión infinita.
- **La venta es todo o nada.** `VentaBLL.Vender` explota el ítem, verifica **todas** las hojas y recién después descuenta.
- **Los kits no tienen stock propio:** el stock está en las hojas. Por eso, vender 2 kits home office baja el disponible del combo periféricos y del kit aula, que comparten productos.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | El Composite completo: `ItemCatalogo`, `Producto`, `Kit` y `LineaKit`. La estructura y sus invariantes (sin ciclos, sin repetidos, descuento válido) son reglas del modelo. |
| `DAL` | `CatalogoDAL`, en memoria. En una base sería una tabla de ítems más una tabla de composición (kit, hijo, cantidad). |
| `BLL` | `CatalogoBLL` (alta de kits por código) y `VentaBLL` (envío y venta todo o nada). Las dos trabajan con `ItemCatalogo` sin preguntar el tipo. |
| `UI` | Imprime el árbol recorriendo `Hijos` y corre los casos de prueba. |

No hay `Services`: no hay nada transversal ni externo.

## Casos de prueba

Se abre `KitsInformatica\KitsInformatica.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Árbol del kit aula: cada nivel calcula precio, peso y stock delegando en sus hijos
  1 x Kit aula (3 puestos) (-12 %)                   $ 1.334.583,36   18,25 kg  stock   2
      3 x Kit home office (-8 %)                       $ 496.524,00    6,00 kg  stock   6
          1 x Combo periféricos (-10 %)                $ 105.300,00    1,00 kg  stock  20
              1 x Teclado mecánico                      $ 85.000,00    0,90 kg  stock  20
              1 x Mouse inalámbrico                     $ 32.000,00    0,10 kg  stock  30
          1 x Monitor 24"                              $ 310.000,00    4,20 kg  stock   6
          2 x Cable HDMI 2 m                             $ 9.000,00    0,15 kg  stock  40
          1 x Combo videollamada (-5 %)                $ 106.400,00    0,50 kg  stock   8
              ...
      1 x Hub USB 7 puertos                             $ 27.000,00    0,25 kg  stock   3

> Ventas: el stock se descuenta en las hojas y afecta a todos los kits que las comparten
  OK        2 x KIT-HO: $ 1.006.348,00 con envío
  Ahora: combo periféricos disponibles 18, kit home office 4, kit aula 1
  RECHAZADO 2 x KIT-AULA: Stock insuficiente para 2 x Kit aula (3 puestos): Monitor 24" (faltan 2).
  OK        1 x KIT-AULA: $ 1.353.508,36 con envío

> Armado de kits nuevos y reglas de la estructura
  OK        Crear 'Kit streamer' (videollamada + periféricos + hub): $ 221.991,00 (sin descuento $ 238.700,00)
  RECHAZADO Meter el kit home office dentro del combo periféricos: Agregar KIT-HO a CMB-PER formaría un ciclo: KIT-HO ya contiene a CMB-PER.
  RECHAZADO Meter el kit aula dentro de sí mismo: Un kit no puede contenerse a sí mismo (KIT-AULA).
  RECHAZADO Agregar el monitor otra vez al kit home office: MON-24 ya está en KIT-HO: modificar la cantidad en vez de repetirlo.
  RECHAZADO Agregarle componentes a un producto (el mouse): MOU-01 es un producto, no un kit: no puede tener componentes.
```

**Verificación del kit home office:**
1. Sin descuento: 105.300 + 310.000 + 2 × 9.000 + 106.400 = 539.700.
2. Con el 8 % de descuento: 539.700 × 0,92 = **496.524**.
