# 08 · Composite (Estructural)

> **En una frase:** arma **estructuras de árbol** donde un elemento simple y un grupo de elementos se usan **exactamente igual**.

> Los nombres reales llevan el prefijo `P08_Composite_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Estructuras **parte-todo** que se anidan: carpetas con archivos y subcarpetas, roles con permisos y sub-roles, menús con submenús.

- **Sin el patrón:** para saber si un rol tiene un permiso hay que preguntar en cada paso "¿esto es un permiso o un grupo?" y recorrer los niveles con `if` y bucles anidados.
- **Con el patrón:** hojas y grupos implementan la misma operación. Se le pregunta al nodo de arriba `TienePermiso("X")` y el árbol se recorre **solo, de forma recursiva**.

## 2. El ejemplo de este proyecto

Es el **sistema de permisos Familia/Patente**, el clásico de la materia:
- **Patente** = un permiso atómico (`VerClientes`, `EditarClientes`, `EliminarFacturas`).
- **Familia** = un rol que agrupa patentes **y también otras familias**.

`Rol Administrador` contiene a toda la familia `Rol Vendedor` más `EliminarFacturas`. Al preguntarle a Administrador por `VerClientes`, lo encuentra **dentro** de Vendedor.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Component** | `ComponentePermiso` (abstracta: `Nombre`, `TienePermiso()`, `Mostrar()`) | Domain |
| **Leaf** (hoja) | `Patente` | Domain |
| **Composite** (compuesto) | `Familia` (lista de hijos `ComponentePermiso` + `Agregar` / `Quitar`) | Domain |
| **Client** | `SeguridadBLL.VerificarAcceso(perfil, permiso)` | BLL |

## 4. Cómo funciona paso a paso

```csharp
// Hoja: responde por sí misma
public override bool TienePermiso(string p) => Nombre == p;

// Compuesto: le pregunta a cada hijo, sin importar si es hoja o compuesto
public override bool TienePermiso(string p)
{
    foreach (var hijo in _hijos)
        if (hijo.TienePermiso(p)) return true;      // ← recursión: un hijo puede ser otra Familia
    return false;
}
```

Árbol de la demo:

```text
+ Familia: Rol Administrador
  + Familia: Rol Vendedor
    - Patente: VerClientes
    - Patente: EditarClientes
  - Patente: EliminarFacturas
```

## 5. Lo que vas a ver (opción 8)

```text
¿'Rol Vendedor' tiene permiso 'EliminarFacturas'?: NO
¿'Rol Administrador' tiene permiso 'EliminarFacturas'?: SÍ
¿'Rol Administrador' tiene permiso 'VerClientes'?: SÍ     <- lo encontró en la familia anidada
¿'VerClientes' tiene permiso 'VerClientes'?: SÍ            <- la BLL también acepta una hoja suelta
```

## 6. Cómo reconocerlo en un enunciado

- "estructura **jerárquica / de árbol**", "**parte-todo**"
- "un grupo puede contener **elementos y otros grupos**"
- "tratar **igual** a un elemento individual y a un conjunto"
- Casos típicos: **permisos Familia/Patente**, carpetas/archivos, organigramas, menús, productos compuestos (combos).

## 7. Receta para un ejercicio nuevo

1. Clase abstracta **Componente** con la operación común (ej. `CalcularPrecio()`, `TienePermiso()`).
2. **Hoja**: implementa la operación directamente.
3. **Compuesto**: tiene `List<Componente>`, `Agregar`, `Quitar`, e implementa la operación **recorriendo sus hijos** (sumando, buscando, etc.).
4. El cliente trabaja siempre con el tipo `Componente`.

```csharp
public abstract class ItemMenu { public abstract decimal Precio(); }
public class Plato : ItemMenu { public decimal Valor; public override decimal Precio() => Valor; }
public class Combo : ItemMenu
{
    private readonly List<ItemMenu> _items = new List<ItemMenu>();
    public void Agregar(ItemMenu i) => _items.Add(i);
    public override decimal Precio() => _items.Sum(i => i.Precio()) * 0.9m;   // combo con 10% off
}
```

## 8. A tener en cuenta

- **Validá al agregar**: que no sea `null` y que un grupo no se contenga a sí mismo. Si no, la recursión es infinita. `Familia.Agregar` lo controla.
- Decisión de diseño: poner `Agregar`/`Quitar` **solo en el compuesto** (como acá, más seguro) o en el componente base (más uniforme, pero la hoja tiene que lanzar una excepción).
- Al **persistir** este árbol en una base de datos, se usa una tabla de relación padre-hijo (Familia_Patente / Familia_Familia).

## 9. No confundir con

- **Decorator (09):** también envuelve objetos con la misma interfaz, pero **uno dentro de otro, en cadena**, para sumar comportamiento. Composite tiene **muchos hijos** y sirve para representar una jerarquía.
- **Visitor (23)** e **Iterator (16)** se combinan a menudo con Composite, para aplicarle operaciones o recorrerlo.
