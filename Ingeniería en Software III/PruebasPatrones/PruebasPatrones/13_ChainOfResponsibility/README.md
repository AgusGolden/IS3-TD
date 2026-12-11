# 13 · Chain of Responsibility (Comportamiento)

> **En una frase:** una solicitud pasa por una **cadena de responsables**. Cada uno decide si la resuelve o si se la **pasa al siguiente**.

> Los nombres reales llevan el prefijo `P13_ChainOfResponsibility_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Hay **varios posibles responsables** de atender algo, según una condición, y no querés que el que pide tenga que saber a quién dirigirse.

- **Sin el patrón:** un método con `if (monto <= 100000) ... else if (monto <= 500000) ... else if ...`. Agregar un nivel o cambiar el orden obliga a reescribir ese método.
- **Con el patrón:** cada responsable es una clase que sabe **solo su propia regla**. Se encadenan como eslabones, y cambiar el orden o agregar uno es cambiar cómo se arma la cadena.

## 2. El ejemplo de este proyecto

Basado en `Patrones de diseño 1.pdf` (banco y préstamos). Las reglas son:

| Monto | Aprueba |
|---|---|
| hasta $100.000 | Ejecutivo de Cuenta |
| hasta $500.000 | Líder Inmediato |
| hasta $1.000.000 | Gerente |
| más de $1.000.000 | Director |

Aprobar significa marcar `prestamo.Aprobado = true` y registrar quién lo aprobó.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Handler** | `AprobadorBase`: guarda el siguiente y tiene la lógica de "aprobar o pasar" | BLL |
| **ConcreteHandler** | `EjecutivoCuenta`, `LiderInmediato`, `Gerente`, `Director`: cada uno solo define `Cargo` y `PuedeAprobar()` | BLL |
| Request | `Prestamo` (monto, cliente, aprobado, aprobadoPor) y `Cliente` | Domain |
| Client | `EvaluadorPrestamoBLL`: **arma la cadena** y le entrega el préstamo al primer eslabón | BLL |

## 4. Cómo funciona paso a paso

```csharp
// En la base: el algoritmo de la cadena, escrito UNA sola vez
public string Procesar(Prestamo p)
{
    if (PuedeAprobar(p)) { p.Aprobado = true; p.AprobadoPor = Cargo; return "Aprobado por " + Cargo; }
    if (_siguiente != null) return _siguiente.Procesar(p);    // ← lo pasa
    return "Nadie en la cadena puede aprobarlo.";              // ← fin de la cadena
}

// Cada eslabón solo dice SU regla
public class Gerente : AprobadorBase
{
    protected override string Cargo => "Gerente";
    protected override bool PuedeAprobar(Prestamo p) => p.MontoSolicitado <= 1000000m;
}

// Armado (en la BLL):
ejecutivo.EstablecerSiguiente(lider).EstablecerSiguiente(gerente).EstablecerSiguiente(director);
```

Recorrido de un préstamo de $750.000:

```text
Ejecutivo (≤100k? no) → Líder (≤500k? no) → Gerente (≤1M? sí) ✔
```

## 5. Lo que vas a ver (opción 13)

```text
Préstamo de $80.000 para Carlos Ruiz -> Aprobado por Ejecutivo de Cuenta.
Préstamo de $250.000 para Carlos Ruiz -> Aprobado por Líder Inmediato.
Préstamo de $750.000 para Carlos Ruiz -> Aprobado por Gerente.
Préstamo de $2.500.000 para Carlos Ruiz -> Aprobado por Director.
```

## 6. Cómo reconocerlo en un enunciado

- "**quién aprueba** depende del monto / del nivel / del tipo"
- "una solicitud pasa por **varias etapas o niveles** hasta que alguien la atiende"
- "validaciones **en secuencia**": autenticación → permisos → datos → proceso
- "mesa de ayuda": nivel 1 → nivel 2 → nivel 3

## 7. Receta para un ejercicio nuevo

1. Clase abstracta **Handler** con:
   - campo `_siguiente` y `EstablecerSiguiente()`, que devuelve el siguiente para poder encadenar;
   - método `Procesar()` con la lógica "si puedo, lo resuelvo; si no, se lo paso al siguiente";
   - métodos abstractos para lo que cambia en cada eslabón (`PuedeAtender()`, `Atender()`).
2. Un **handler concreto** por cada responsable, con su condición.
3. Un **cliente** (BLL) que arma la cadena **en orden** y llama al primero.

```csharp
public abstract class Validador
{
    private Validador _sig;
    public Validador Siguiente(Validador s) { _sig = s; return s; }
    public string Validar(Solicitud s)
    {
        string error = Revisar(s);                 // null = está ok
        if (error != null) return error;           // esta variante CORTA cuando algo falla
        return _sig == null ? "OK" : _sig.Validar(s);
    }
    protected abstract string Revisar(Solicitud s);
}
```

## 8. A tener en cuenta

- **El orden de la cadena importa.** Si el Director estuviera primero, aprobaría todo.
- Definí qué pasa **si nadie atiende** la solicitud. Acá se devuelve un mensaje; también podría lanzarse una excepción.
- Hay dos variantes:
  - **"el primero que puede, resuelve y corta"** (préstamos);
  - **"todos procesan en secuencia"**, como un pipeline de validaciones donde cada uno pasa al siguiente si todo está bien.
- Poner la lógica de recorrer la cadena en la clase base evita repetir el mismo `if/else` en cada eslabón.

## 9. No confundir con

- **Decorator (09):** también encadena objetos, pero **todos** actúan siempre. En Chain, normalmente **uno solo** resuelve.
- **State (20):** el objeto cambia de comportamiento según su estado. En Chain, la solicitud recorre distintos objetos según una condición.
- **Template Method (22):** pasos fijos dentro de **una** clase. Chain son **objetos separados** que se pueden reordenar.
