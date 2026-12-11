# 05 · Prototype (Creacional)

> **En una frase:** crear objetos nuevos **copiando uno existente** (`Clonar()`), sin necesidad de saber de qué clase concreta es.

> Los nombres reales llevan el prefijo `P05_Prototype_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Necesitás muchas copias de objetos ya configurados.

- **Sin el patrón:** para duplicar una figura hay que saber si es `Circulo` o `Rectangulo`, hacer el `new` correspondiente y copiar campo por campo. Un `if` por cada tipo.
- **Con el patrón:** cada objeto sabe copiarse a sí mismo. El cliente llama a `figura.Clonar()` y recibe una copia del tipo correcto, sin preguntar.

## 2. El ejemplo de este proyecto

Basado en `Patrones.pdf`, ejercicio 1: un editor gráfico con **círculos, rectángulos y triángulos** que el usuario quiere **duplicar rápido**.

Un **catálogo** guarda figuras "modelo" con una clave (`"circulo-base"`) y devuelve clones. Cada figura tiene además un objeto **`Estilo`** (borde), que sirve para ver **la diferencia entre copia superficial y profunda**, el punto que más se pregunta de este patrón.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Prototype** | `Figura` (abstracta, método `Clonar()`) | Domain |
| **ConcretePrototype** | `Circulo`, `Rectangulo`, `Triangulo` | Domain |
| Objeto referenciado | `Estilo` (grosor y tipo de línea) | Domain |
| **Registry / Client** | `CatalogoFiguras` (`Registrar(clave, figura)`, `Duplicar(clave)`) | BLL |

## 4. Cómo funciona paso a paso

```csharp
// En Figura (base):
public Figura ClonarSuperficial() => (Figura)MemberwiseClone();   // copia los campos tal cual

protected Figura ClonarProfundo()
{
    var copia = (Figura)MemberwiseClone();     // 1. copia superficial
    copia.Estilo = Estilo.Clonar();             // 2. duplica también el objeto referenciado
    return copia;
}

// En cada figura concreta:
public override Figura Clonar() => ClonarProfundo();

// En el catálogo:
public Figura Duplicar(string clave) => _prototipos[clave].Clonar();   // no sabe qué figura es
```

**Superficial vs profunda:**
- `MemberwiseClone()` copia los **valores** (int, string, etc.), pero para los campos que son **objetos** copia solo la *referencia*. El clon y el original quedan **compartiendo** el mismo `Estilo`.
- La copia **profunda** también clona ese `Estilo`, así cada copia tiene el suyo.

## 5. Lo que vas a ver (opción 5)

```text
-- Clones obtenidos del catálogo --
Clon de circulo-base: Círculo [Color=Rojo, Pos=(0,0), Radio=10, Borde 1px continua]
Clon de rect-base: Rectángulo [Color=Azul, Pos=(5,5), 20x10, Borde 2px punteada]
Clon de triangulo-base: Triángulo [Color=Amarillo, Pos=(1,1), Base=6, Altura=4, Borde 1px continua]
-- Copia profunda --
Original: Círculo [Color=Rojo, Pos=(0,0), Radio=10, Borde 1px continua]      <- intacto
Copia:    Círculo [Color=Verde, Pos=(50,0), Radio=10, Borde 5px continua]
¿Mismo objeto?: False | ¿Comparten Estilo?: False
-- Copia superficial (lo que hay que evitar si hay referencias) --
Original: Círculo [Color=Rojo, Pos=(0,0), Radio=10, Borde 9px continua]   <- ¡cambió sin tocarlo!
¿Comparten Estilo?: True
```

## 6. Cómo reconocerlo en un enunciado

- "**duplicar / clonar / copiar** objetos existentes"
- "crear objetos **parecidos** a uno ya configurado sin repetir la configuración"
- "copiar **sin depender de la clase concreta**"
- "crear el objeto desde cero es **costoso**", por ejemplo porque se carga de la base o de un archivo

## 7. Receta para un ejercicio nuevo

1. Clase base (o interfaz) con `public abstract T Clonar();`.
2. En cada clase concreta implementá `Clonar()`:
   - con `MemberwiseClone()` si solo tiene valores simples;
   - y además clonando cada **objeto o lista** que tenga, si querés copias independientes (copia profunda).
3. (Opcional) Un **registro** o catálogo con prototipos ya armados, identificados por clave.

```csharp
public abstract class Documento { public List<string> Paginas { get; set; } public abstract Documento Clonar(); }

public class Contrato : Documento
{
    public override Documento Clonar()
    {
        var copia = (Contrato)MemberwiseClone();
        copia.Paginas = new List<string>(Paginas);   // ← sin esto, original y copia comparten la lista
        return copia;
    }
}
```

## 8. A tener en cuenta

- **Lo más importante de este patrón es elegir entre copia superficial y profunda.** Con listas u objetos adentro, casi siempre querés copia profunda.
- `MemberwiseClone()` es `protected`: solo se puede llamar desde dentro de la propia clase. Por eso `Clonar()` lo hace cada figura.
- Los `string` se pueden compartir sin problema porque son inmutables.

## 9. No confundir con

- **Factory:** crea objetos **desde cero** según un tipo. Prototype los crea **copiando un ejemplar**.
- **Memento (18):** también guarda una copia del estado, pero para **restaurar** el original después, no para tener objetos nuevos.
