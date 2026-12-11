# 15 · Interpreter (Comportamiento)

> **En una frase:** representa las reglas de un **lenguaje simple** con clases (una por regla), arma un **árbol** con la expresión y lo evalúa.

> Los nombres reales llevan el prefijo `P15_Interpreter_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Tenés que **evaluar expresiones** que siguen una gramática chica y bien definida: fórmulas, filtros de búsqueda, reglas de negocio configurables.

- **Sin el patrón:** un método enorme que recorre el texto con muchos `if` y `switch`. Es difícil de entender y de extender.
- **Con el patrón:** cada regla es una clase (`Numero`, `Suma`, `Resta`) con un método `Interpretar()`. La expresión se convierte en un árbol de esos objetos y evaluarla es llamar a `Interpretar()` en la raíz.

## 2. El ejemplo de este proyecto

Una calculadora de **sumas y restas de enteros**. La gramática es:

```text
expresion ::= numero | expresion '+' numero | expresion '-' numero
```

La fórmula `"20 + 15 - 8 + 3"` se convierte en este árbol, que se evalúa de izquierda a derecha:

```text
              Suma
             /    \
         Resta     3
        /     \
     Suma      8
    /    \
  20      15
```

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **AbstractExpression** | `IExpresion` (`int Interpretar()`) | Domain |
| **TerminalExpression** (hoja) | `NumeroExpresion`: devuelve su valor | Domain |
| **NonterminalExpression** | `SumaExpresion`, `RestaExpresion`: tienen izquierda y derecha | Domain |
| **Client / Parser** | `EvaluadorExpresionesBLL.Evaluar(texto)`: separa el texto en partes, arma el árbol y lo evalúa | BLL |

## 4. Cómo funciona paso a paso

```csharp
// Expresiones: cada una sabe evaluarse
public int Interpretar() => _valor;                                          // Numero
public int Interpretar() => _izq.Interpretar() + _der.Interpretar();         // Suma (recursivo)

// Parser (BLL): texto → árbol
IExpresion acumulado = new NumeroExpresion(20);
acumulado = new SumaExpresion(acumulado, new NumeroExpresion(15));
acumulado = new RestaExpresion(acumulado, new NumeroExpresion(8));
acumulado = new SumaExpresion(acumulado, new NumeroExpresion(3));
return acumulado.Interpretar();   // 30
```

El **parser** (convertir el texto en árbol) **no forma parte del patrón**, pero hace falta para usarlo. Por eso está en la BLL, separado de las expresiones.

## 5. Lo que vas a ver (opción 15)

```text
Expresión '20 + 15 - 8 + 3' = 30
```

## 6. Cómo reconocerlo en un enunciado

- "**evaluar expresiones**", "**gramática** / lenguaje simple", "reglas definidas por el usuario"
- "filtros de búsqueda combinables": `precio > 100 Y categoria = 'libros'`
- "traducir números romanos", "calculadora", "condiciones de un sistema experto"

## 7. Receta para un ejercicio nuevo

1. Escribí la **gramática** (aunque sea informal) y listá las reglas.
2. **Interfaz** `IExpresion` con `Interpretar(contexto)`. El contexto es opcional: variables, el objeto que se está evaluando, etc.
3. Una clase por **terminal** (valores, variables) y una por **no terminal** (operadores, que guardan sus sub-expresiones).
4. Un **parser** que arma el árbol, o armalo a mano si el enunciado no pide parsear texto.

```csharp
// Filtros de productos:  (Categoria = "Libros") Y (Precio < 5000)
public interface IFiltro { bool Interpretar(Producto p); }
public class CategoriaIgual : IFiltro { string _c; public bool Interpretar(Producto p) => p.Categoria == _c; }
public class PrecioMenor    : IFiltro { decimal _m; public bool Interpretar(Producto p) => p.Precio < _m; }
public class Y : IFiltro
{
    IFiltro _a, _b; public Y(IFiltro a, IFiltro b) { _a = a; _b = b; }
    public bool Interpretar(Producto p) => _a.Interpretar(p) && _b.Interpretar(p);
}
```

## 8. A tener en cuenta

- Sirve para gramáticas **chicas**. Con un lenguaje complejo (precedencia, paréntesis, funciones) se vuelve inmanejable y conviene usar otras herramientas.
- La estructura de clases es un **Composite (08)**: los terminales son las hojas y los operadores, los compuestos.
- El parser valida el texto. Acá se rechazan textos vacíos, operadores desconocidos y números inválidos con `FormatException`.

## 9. No confundir con

- **Composite (08):** la estructura es la misma, pero Composite representa una *jerarquía de objetos* (permisos, carpetas) e Interpreter representa una *expresión de un lenguaje* que se evalúa.
- **Strategy (21):** elige *un* algoritmo. Interpreter *combina* reglas para formar expresiones.
