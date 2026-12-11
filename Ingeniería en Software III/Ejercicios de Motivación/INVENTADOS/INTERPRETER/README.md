# Interpreter: motor de promociones

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: Marketing escribe las condiciones de las promociones como texto, en un pequeño lenguaje, y el sistema las interpreta en cada compra.

## Respuestas

**1) ¿Qué categoría de problema es?**
**De comportamiento.** El problema es cómo **evaluar** sentencias de un lenguaje: qué hace el sistema con cada regla.

**2) ¿Qué patrón conviene?**
**Interpreter.** Dado un lenguaje, define una representación de su **gramática** y un intérprete que la usa para interpretar sentencias.

Las pistas del enunciado:
- "en un **lenguaje simple**", con **precedencia** y paréntesis: hay una gramática.
- Las condiciones se **combinan** (`Y`, `O`, `NO`, paréntesis): cada regla es un **árbol**, y cada nodo sabe evaluarse delegando en sus hijos.
- "se **guardan como texto**": cambiar una promoción es cambiar un dato, no el código.

**¿Qué parte NO resuelve el patrón?** El **parseo**. GoF lo aclara: Interpreter define cómo **representar y evaluar** el árbol (`IExpresion.Interpretar`), pero no cómo **construirlo** a partir del texto. Para eso hace falta un parser aparte; acá es `ParserReglas`, un parser descendente recursivo.

**¿Cuándo NO conviene?** Cuando la gramática es grande. Con una clase por regla de la gramática, un lenguaje complejo se vuelve inmanejable, y conviene un generador de parsers o un motor de reglas. Para un lenguaje chico como este, es ideal.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `MotorPromociones/`.

## Diagrama de clases

```mermaid
classDiagram
    direction TB
    class IExpresion {
        <<interface>>
        +Interpretar(Contexto) object
    }
    class Contexto {
        +Con(nombre, valor) Contexto
        +Valor(nombre) object
    }
    class Numero {
        <<Terminal>>
        +Valor : decimal
    }
    class Texto {
        <<Terminal>>
        +Valor : string
    }
    class Variable {
        <<Terminal>>
        +Nombre : string
    }
    class Y {
        <<NonTerminal>>
        +Izquierda
        +Derecha
    }
    class O {
        <<NonTerminal>>
        +Izquierda
        +Derecha
    }
    class No {
        <<NonTerminal>>
        +Operando
    }
    class Comparacion {
        <<NonTerminal>>
        +Izquierda
        +Operador
        +Derecha
    }
    class Incluye {
        <<NonTerminal>>
        +Conjunto
        +Elemento
    }
    class ParserReglas {
        +Parsear(texto) IExpresion
    }
    class MotorPromociones {
        <<Client>>
        +AgregarRegla(...)
        +Evaluar(Compra) ResultadoPromociones
    }
    IExpresion <|.. Numero
    IExpresion <|.. Texto
    IExpresion <|.. Variable
    IExpresion <|.. Y
    IExpresion <|.. O
    IExpresion <|.. No
    IExpresion <|.. Comparacion
    IExpresion <|.. Incluye
    Y o-- "2" IExpresion
    O o-- "2" IExpresion
    No o-- "1" IExpresion
    Comparacion o-- "2" IExpresion
    Incluye o-- "2" IExpresion
    IExpresion ..> Contexto
    ParserReglas ..> IExpresion : construye el árbol
    MotorPromociones --> ParserReglas
    MotorPromociones ..> Contexto : crea uno por compra
```

**La gramática** (cada regla es un método del parser y cada nodo, una clase):

```
expresion   := o
o           := y ( 'O' y )*
y           := negacion ( 'Y' negacion )*
negacion    := 'NO' negacion | comparacion
comparacion := termino ( OPERADOR termino | 'INCLUYE' termino )?
termino     := NUMERO | 'texto' | VARIABLE | '(' expresion ')'
```

**Por ejemplo,** `total >= 100000 Y (medio_pago = 'debito' O medio_pago = 'transferencia')` se convierte en este árbol:

```
                Y
             /     \
   Comparacion       O
   total >= 100000  /  \
         Comparacion    Comparacion
         medio_pago =   medio_pago =
         'debito'       'transferencia'
```

**Decisiones:**
- **Errores en dos momentos:**
  - **de sintaxis, al cargar:** `ErrorSintaxis` con la posición; la regla no se guarda;
  - **de tipos, al evaluar:** `ErrorEvaluacion` (por ejemplo, `provincia > 3` compara un texto con un número); esa regla se ignora para esa compra y se avisa, sin romper la caja.
- **Cortocircuito:** `Y` y `O` usan `&&` y `||`. Si la izquierda ya decide el resultado, la derecha no se evalúa.
- **El árbol se arma una vez:** el motor parsea cada regla al cargar y guarda el árbol. En cada compra solo se interpreta.
- **El `ToString` de cada nodo agrega paréntesis.** Sirve para ver cómo resolvió el parser la precedencia: `a O b Y c` se muestra como `(a O (b Y c))`.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | **`Expresiones/`**: el patrón (`IExpresion`, terminales, no terminales y `Contexto`). **`Compras/`**: `Compra`, `ItemCompra`, `ReglaPromocion` y `ResultadoPromociones`. |
| `Services` | **`Parser/`**: lexer y parser. Pasar de texto a árbol es un problema técnico, no del negocio. |
| `DAL` | `ReglaDAL`: las reglas **como texto**. Una tiene un error de tipos a propósito. |
| `BLL` | `MotorPromociones`: arma el contexto de cada compra, combina los descuentos (acumulables, la mejor no acumulable y el tope) y valida las reglas nuevas. |
| `UI` | Casos de prueba. |

## Casos de prueba

Se abre `MotorPromociones\MotorPromociones.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Reglas cargadas desde la DAL: texto -> árbol de expresiones (con los paréntesis que resolvió el parser)
  Martes de bebidas          (dia = 'martes' Y categorias INCLUYE 'bebidas')
  Patagonia sin almacén      ((provincia = 'Neuquén' O provincia = 'Chubut') Y NO categorias INCLUYE 'almacen')
  ...

> Marketing carga reglas nuevas: la sintaxis se valida antes de guardar
  OK        Findes con tarjeta: (dia = 'sábado' O dia = 'domingo') Y medio_pago = 'credito'
  RECHAZADA Paréntesis sin cerrar: "(total > 1000 Y es_socio" -> Condición inválida: se esperaba ')' y vino el final (posición 25)
  RECHAZADA Variable mal escrita: "totla > 1000" -> Condición inválida: variable desconocida 'totla' (posición 1)
  RECHAZADA Operador incompleto: "provincia ! 'Salta'" -> ... operador '!' incompleto (¿quiso decir '!='?) (posición 11)
  RECHAZADA Comilla sin cerrar: "provincia = 'Salta" -> Condición inválida: falta cerrar la comilla (posición 13)

> Compras evaluadas
  Ana (socia, martes): total $ 12.900,00
      + Socios 10 % (10 %, acumulable)
      + Martes de bebidas (15 %)
      ! 'Regla con error de tipos' no se pudo evaluar: no se puede comparar un texto con un número (provincia > 3)
      descuento 25 % = $ 3.225,00  ->  paga $ 9.675,00
  Bruno (débito, compra grande): total $ 112.000,00
      + Mayorista (20 %)                       <- también cumplía "Compra grande con débito" (12 %): queda la mejor
      descuento 20 % = $ 22.400,00  ->  paga $ 89.600,00
  Carla (socia, Neuquén, sábado con crédito): total $ 13.200,00
      + Socios 10 %  + Patagonia sin almacén 8 %  + Findes con tarjeta 5 %   (todas acumulables)
      descuento 23 % = $ 3.036,00  ->  paga $ 10.164,00
  Diego (mayorista socio, martes con bebidas): total $ 90.600,00
      + Socios 10 %  + Patagonia sin almacén 8 %  + Mayorista 20 %
      ! el descuento se limitó al tope de 35 %
      descuento 35 % = $ 31.710,00  ->  paga $ 58.890,00
```
