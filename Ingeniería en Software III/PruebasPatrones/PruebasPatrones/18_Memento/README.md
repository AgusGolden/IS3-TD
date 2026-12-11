# 18 · Memento (Comportamiento)

> **En una frase:** guarda una **foto del estado** de un objeto para poder **volver a ese estado** después, sin exponer sus datos internos.

> Los nombres reales llevan el prefijo `P18_Memento_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Necesitás **deshacer** o **volver a un punto guardado** (checkpoint, versión anterior de un documento, deshacer en un formulario).

- **Sin el patrón:** otro objeto lee las propiedades del personaje y las guarda, y para restaurar las escribe. Eso obliga a que todos los datos sean públicos y modificables desde afuera: se rompe el encapsulamiento.
- **Con el patrón:** el **propio objeto** genera la foto (memento) y la sabe restaurar. Quien guarda las fotos (caretaker) **no puede leerlas ni modificarlas**.

## 2. El ejemplo de este proyecto

Basado en `Ejercicios de motivación.pdf`, ejercicio 1: un **juego de lucha**. El personaje recibe golpes (débil −5, intermedio −10, fuerte −20) y se pueden guardar **checkpoints de salud** para recuperarlos después.

Se usa una **pila** de checkpoints, así se puede volver **varias veces hacia atrás**. Esto cubre las versiones 1 y 2 del ejercicio.

```text
Salud 100 ─[guardar]─ golpes → 70 ─[guardar]─ golpes → 45
                                     ↑ restaurar 1 → 70
  ↑ restaurar 2 → 100
```

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa | Qué puede hacer |
|---|---|---|---|
| **Originator** | `Personaje` | Domain | Crea mementos (`GuardarEstado()`) y se restaura con ellos (`RestaurarEstado(m)`) |
| **Memento** | `PersonajeMemento` | Domain | Guarda la salud. Constructor y dato son **`internal`** |
| **Caretaker** | `HistorialSaludCaretaker` (`Stack<PersonajeMemento>`) | BLL | Solo **guarda y devuelve** mementos; no puede leerlos |

**Cómo se protege el memento:** `internal` significa "visible solo dentro del mismo ensamblado". El Memento y el Personaje están en `Domain.dll`; el Caretaker está en `BLL.dll`. Entonces:
- el Personaje **puede** crear el memento y leer `SaludGuardada`;
- el Caretaker **no puede** crear uno falso ni leer el dato: si lo intenta, **no compila**.

Esto es lo que en la teoría se llama *"sin exponer los detalles internos"*.

## 4. Cómo funciona paso a paso

```csharp
// Originator
public PersonajeMemento GuardarEstado() => new PersonajeMemento(Salud);    // saca la foto
public string RestaurarEstado(PersonajeMemento m) { Salud = m.SaludGuardada; ... }   // vuelve a ella

// Caretaker
public void GuardarCheckpoint(Personaje p)       => _checkpoints.Push(p.GuardarEstado());
public string RecuperarUltimoCheckpoint(Personaje p) => p.RestaurarEstado(_checkpoints.Pop());
```

## 5. Lo que vas a ver (opción 18)

```text
[Scorpion] Recibió golpe Fuerte (-20). Salud actual: 80
[Scorpion] Recibió golpe Intermedio (-10). Salud actual: 70     <- checkpoint 2 (el 1 fue en 100)
[Scorpion] Recibió golpe Fuerte (-20). Salud actual: 50
[Scorpion] Recibió golpe Debil (-5). Salud actual: 45
[Scorpion] ¡Salud recuperada! Salud restaurada a: 70             <- Pop del checkpoint 2
[Scorpion] ¡Salud recuperada! Salud restaurada a: 100            <- Pop del checkpoint 1
```

## 6. Cómo reconocerlo en un enunciado

- "**deshacer**", "**restaurar** un estado anterior", "**checkpoint / punto de guardado / snapshot**"
- "volver a una **versión anterior**"
- "**sin exponer** / sin romper el encapsulamiento"

## 7. Receta para un ejercicio nuevo

1. **Originator** (la clase cuyo estado se guarda) con `CrearMemento()` y `Restaurar(memento)`.
2. **Memento**: clase `sealed` con **copias** de los campos a guardar. Constructor e información `internal`, o una clase anidada `private` dentro del Originator.
3. **Caretaker** con una `Stack<Memento>` (para deshacer varias veces) o una `List` (para elegir una versión).
4. Antes de cada cambio importante: `caretaker.Guardar(originator.CrearMemento())`.

```csharp
public class Documento                              // Originator
{
    public string Texto { get; private set; }
    public void Escribir(string t) => Texto += t;
    public DocumentoMemento Guardar() => new DocumentoMemento(Texto);
    public void Restaurar(DocumentoMemento m) => Texto = m.Texto;
}
public sealed class DocumentoMemento                // Memento
{
    internal string Texto { get; }
    internal DocumentoMemento(string t) { Texto = t; }
}
public class Historial                              // Caretaker
{
    private readonly Stack<DocumentoMemento> _versiones = new Stack<DocumentoMemento>();
    public void Push(DocumentoMemento m) => _versiones.Push(m);
    public DocumentoMemento Pop() => _versiones.Pop();
}
```

## 8. A tener en cuenta

- **Copiá los valores**, no las referencias. Si el estado tiene una lista y guardás la misma lista, cuando cambie el original también cambiará la foto (ver *copia profunda* en 05_Prototype).
- Guardar muchas fotos grandes consume memoria. Podés limitar la cantidad de checkpoints.
- `Pop()` sobre una pila vacía lanza una excepción. Por eso el Caretaker verifica `Count == 0` antes.

## 9. No confundir con

- **Command (14):** deshace **ejecutando la operación inversa**. Memento deshace **volviendo a una foto guardada**. Si la operación inversa es difícil de calcular, conviene Memento.
- **Prototype (05):** copia el objeto entero para tener **otro objeto**. Memento guarda **solo el estado** para restaurar **el mismo** objeto.
