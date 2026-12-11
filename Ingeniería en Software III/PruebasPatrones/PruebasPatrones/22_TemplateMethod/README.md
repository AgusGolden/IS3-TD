# 22 · Template Method (Comportamiento)

> **En una frase:** la clase base fija **el orden de los pasos** de un proceso y las subclases **completan cómo se hace cada paso**.

> Los nombres reales llevan el prefijo `P22_TemplateMethod_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Varios procesos **siguen exactamente los mismos pasos en el mismo orden**, pero los detalles de cada paso cambian.

- **Sin el patrón:** `CasaMadera.Construir()` y `CasaLadrillos.Construir()` repiten el orden de los pasos. Si cambia el orden, hay que acordarse de cambiarlo en todas.
- **Con el patrón:** el orden está escrito **una sola vez** en la clase base (`Construir()`). Las subclases solo implementan cada paso.

## 2. El ejemplo de este proyecto

Basado en `Patrones de diseño 2.pdf`: una constructora hace **casas de madera** y **casas de ladrillos**. Los pasos son siempre los mismos y en el mismo orden:

```text
1 Planos → 2 Cimientos → [3 Sótano] → 4 Primer piso → [5 Segundo piso] → 6 Techo → 7 Acabados → [8 Pintura] → 9 Inspección
```

Los pasos entre corchetes son **opcionales**: el cliente los elige con `OpcionesCasa` (`Sotano | SegundoPiso | Pintura`).

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **AbstractClass** | `ConstructorCasa` (tiene el template method `Construir()`) | BLL |
| **ConcreteClass** | `CasaMadera`, `CasaLadrillos` | BLL |
| Opciones | `OpcionesCasa` (enum `[Flags]`) | Domain |

**Los tres tipos de método** de la clase base. Esto es lo más importante para entender el patrón:

| Tipo | En el ejemplo | ¿La subclase lo implementa? |
|---|---|---|
| **Template method** | `Construir()`: público y **no virtual** | **No puede** cambiarlo: el orden es fijo |
| **Paso común** | `RealizarPlanos()`: igual para todas las casas | No, ya está hecho |
| **Paso abstracto** | `ConstruirCimientos()`, `ColocarTecho()`… | **Obligatorio** implementarlo |
| **Hook** (gancho) | `InspeccionFinal()`: `virtual` con versión por defecto | **Opcional**: solo si quiere otra cosa. `CasaMadera` lo redefine |

## 4. Cómo funciona paso a paso

```csharp
public abstract class ConstructorCasa
{
    public IList<string> Construir(OpcionesCasa opciones)      // TEMPLATE METHOD
    {
        pasos.Add(RealizarPlanos());                            // común
        pasos.Add(ConstruirCimientos());                        // abstracto → lo resuelve la subclase
        if (opciones.HasFlag(OpcionesCasa.Sotano)) pasos.Add(ConstruirSotano());   // paso opcional
        ...
        pasos.Add(InspeccionFinal());                           // hook
        return pasos;
    }
    protected abstract string ConstruirCimientos();
    protected virtual string InspeccionFinal() => "9. Inspección final estándar.";
}

public class CasaMadera : ConstructorCasa
{
    protected override string ConstruirCimientos() => "2. Cimientos de pilotes tratados.";
    protected override string InspeccionFinal() => "9. Inspección final + tratamiento antitermitas.";   // redefine el hook
}
```

Es el **Principio de Hollywood**: *"no nos llames, nosotros te llamamos"*. La subclase no decide cuándo se ejecuta su código; la base lo llama cuando corresponde.

## 5. Lo que vas a ver (opción 22)

```text
-- Casa de Madera (solo 1 piso, sin sótano, con pintura) --
1. Realizando los planos arquitectónicos (común).
2. Cimientos de pilotes tratados.
4. Primer piso de troncos de pino.               <- sin 3 (sótano) ni 5 (segundo piso)
6. Techo a dos aguas de tejas asfálticas.
7. Acabados y aberturas de roble.
8. Barnizado protector para madera.
9. Inspección final + tratamiento antitermitas.  <- hook redefinido
-- Casa de Ladrillos (Completa) --
1. Realizando los planos arquitectónicos (común).
2. Platea de hormigón armado.
3. Sótano de mampostería impermeabilizada.
...
8. Pintura látex exterior e interior.
9. Inspección final estándar.                     <- hook por defecto
```

## 6. Cómo reconocerlo en un enunciado

- "todos siguen **los mismos pasos en el mismo orden**, pero cada tipo los hace **a su manera**"
- "algunos pasos son **comunes** y otros **varían**", "hay pasos **opcionales**"
- Casos típicos: importar archivos CSV y XML (abrir → leer → validar → guardar), generar distintos informes, recetas de cocina, procesos de alta.

## 7. Receta para un ejercicio nuevo

1. Listá los pasos y marcá cuáles son **comunes**, cuáles **varían** y cuáles son **opcionales**.
2. Clase abstracta con:
   - un **método público, no virtual**, que llama a los pasos en orden (el template method);
   - los pasos comunes implementados (`private` o `protected`);
   - los pasos que varían como `protected abstract`;
   - los pasos opcionales como **hooks** (`protected virtual` con un comportamiento por defecto), o con un `bool`/flag que decide si se ejecutan.
3. Una subclase por variante, implementando los pasos abstractos.

```csharp
public abstract class Importador
{
    public void Importar(string ruta)                 // template method
    {
        string contenido = File.ReadAllText(ruta);    // común
        var filas = Parsear(contenido);               // varía
        if (DebeValidar()) Validar(filas);            // hook que decide
        Guardar(filas);                               // común
    }
    protected abstract List<Fila> Parsear(string contenido);
    protected virtual bool DebeValidar() => true;
    private void Validar(List<Fila> f) { ... }
    private void Guardar(List<Fila> f) { ... }
}
public class ImportadorCsv : Importador { protected override List<Fila> Parsear(string c) => ...; }
```

## 8. A tener en cuenta

- **El template method no debe ser `virtual`.** Si las subclases pudieran redefinirlo, podrían cambiar el orden y se pierde el sentido del patrón. En C# los métodos no son virtuales a menos que se indique, así que alcanza con no ponerle `virtual`.
- Los pasos van `protected`: son internos del proceso y el cliente solo llama al template method.
- Pocos pasos abstractos es mejor: cuantos más haya, más trabajo para cada subclase nueva.

## 9. No confundir con

- **Strategy (21):** reemplaza el algoritmo **entero** con **composición** y se puede cambiar en tiempo de ejecución. Template Method varía **pasos** con **herencia** y queda fijo al elegir la subclase.
- **Builder (04):** también tiene pasos en orden, pero sirven para **armar un objeto** que se devuelve. En Template Method los pasos **ejecutan un proceso**.
- **Factory Method (03):** es un caso particular de Template Method donde el paso que varía es *crear un objeto*.
