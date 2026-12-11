# 04 · Builder (Creacional)

> **En una frase:** arma un objeto complejo **paso a paso**; el mismo proceso de armado produce resultados distintos según qué *builder* uses.

> Los nombres reales llevan el prefijo `P04_Builder_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Objetos con **muchas partes**, algunas **opcionales**, que se arman en un orden determinado.

- **Sin el patrón:** constructores gigantes como `new Computadora("PC Gamer", "Ryzen 7", 32, "NVMe 2TB", "RTX 4070", null, null…)`, difíciles de leer, o el código de armado repetido en cada lugar.
- **Con el patrón:** un **Director** sabe el *orden* de los pasos y cada **Builder** sabe *qué poner* en cada paso.

## 2. El ejemplo de este proyecto

Una tienda arma computadoras. Los pasos son siempre los mismos: procesador → RAM → disco → placa de video. Pero una **PC Gamer** y una **PC de Oficina** usan componentes distintos, y la de oficina **no lleva placa de video** (paso opcional).

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Product** | `Computadora` | Domain |
| **Builder** (interfaz de pasos) | `IComputadoraBuilder` (`InstalarProcesador()`, `InstalarRam()`…, `ObtenerResultado()`) | BLL |
| **ConcreteBuilder** | `PcGamerBuilder`, `PcOficinaBuilder` | BLL |
| **Director** | `DirectorArmado`: decide el orden de los pasos | BLL |

## 4. Cómo funciona paso a paso

```csharp
public Computadora ConstruirEquipoCompleto(IComputadoraBuilder builder)   // Director
{
    builder.Reiniciar();               // empieza con un producto vacío
    builder.InstalarProcesador();      // el ORDEN lo decide el director
    builder.InstalarRam();
    builder.InstalarAlmacenamiento();
    builder.InstalarPlacaVideo();      // en PcOficinaBuilder este paso deja GPU = null
    return builder.ObtenerResultado();
}
```

La demo llama al director **dos veces con builders distintos** y obtiene dos computadoras diferentes.

## 5. Lo que vas a ver (opción 4)

```text
[PC Gamer] CPU: Ryzen 7 7800X3D | RAM: 32GB | Disco: NVMe 2TB | GPU: RTX 4070
[PC Oficina] CPU: Intel Core i3 | RAM: 8GB | Disco: SSD 512GB | GPU: Integrada
```

## 6. Cómo reconocerlo en un enunciado

- "el objeto tiene **muchos atributos opcionales**" / "evitar constructores con muchos parámetros"
- "se arma **paso a paso**": un combo de comida, un presupuesto, un informe, una PC
- "el **mismo proceso** de armado genera **distintas variantes**"

## 7. Receta para un ejercicio nuevo

1. Clase **producto** con sus propiedades → Domain.
2. Interfaz **builder** con un método por paso + `Reiniciar()` + `ObtenerResultado()`.
3. Un **builder concreto** por variante. Cada uno guarda un producto interno y lo va completando.
4. (Opcional) Un **director** con el orden de pasos para cada "receta" (`ArmarCombo`, `ArmarComboSinBebida`…).

```csharp
public interface IComboBuilder { void Reiniciar(); void AgregarPrincipal(); void AgregarBebida(); void AgregarPostre(); Combo Obtener(); }

public class ComboInfantilBuilder : IComboBuilder
{
    private Combo _combo;
    public void Reiniciar() => _combo = new Combo { Nombre = "Infantil" };
    public void AgregarPrincipal() => _combo.Principal = "Hamburguesa chica";
    public void AgregarBebida()   => _combo.Bebida = "Jugo";
    public void AgregarPostre()   => _combo.Postre = "Helado";
    public Combo Obtener() => _combo;
}
```

## 8. A tener en cuenta

- **El Director es opcional.** Si cada cliente arma su propio orden, se puede usar el builder directo. En ese caso conviene que cada método devuelva `this` para poder encadenar llamadas (*fluent*): `builder.ConCpu("i5").ConRam(16).Construir()`.
- Llamá a `Reiniciar()` al empezar. Si no, el segundo armado reutiliza el producto del primero.
- El builder es el que sabe qué valores van en cada parte; el producto solo guarda los datos.

## 9. No confundir con

- **Factory / Factory Method:** crean el objeto **de una vez**. Builder lo arma **en varios pasos**.
- **Template Method (22):** también tiene pasos fijos, pero ahí los pasos **ejecutan un proceso**, mientras que acá **arman un objeto** que se devuelve al final.
