# Template Method: construcción de casas

**Enunciado:** `Patrones de diseño 2.pdf`. Los 8 pasos para construir una casa son siempre los mismos y en el mismo orden. Lo que cambia es *cómo* se hace cada paso según el material (madera en el bosque, ladrillo en la ciudad).

## Respuestas

**1) ¿Qué patrón es el más apropiado?**
**Template Method** (de comportamiento). La pista es *"los pasos son siempre los mismos, sin importar el material"*: hay un **algoritmo con estructura fija** cuyos pasos se implementan de forma distinta según el caso. La clase base define el orden en un método no redefinible (`Construir()`) y las subclases completan los pasos.

**2) ¿Cómo hacer opcionales el sótano, el segundo piso y la pintura?**
Con **hooks**: métodos de la clase base que el algoritmo consulta antes de ejecutar un paso opcional (`LlevaSotano()`, `LlevaSegundoPiso()`, `LlevaPintura()`).

- Por defecto, cada hook lee un **enum `[Flags]`** (`PasosOpcionales`) que se elige al crear la obra. Así, cada casa decide qué opcionales lleva sin crear una subclase por combinación: `PasosOpcionales.SegundoPiso | PasosOpcionales.Pintura`.
- Como los hooks son `virtual`, una subclase puede imponer su propia regla. Por ejemplo, *"esta casa nunca lleva sótano"*.

**3) Implementación para ambos tipos de casa:** en `ConstruccionCasas/`, con `ConstruccionCasaMadera` y `ConstruccionCasaLadrillo`.

**¿Y casa permanente o temporal?** El enunciado aclara que los pasos son los mismos, así que no hace falta otra jerarquía: una casa temporal es la misma obra con menos opcionales (`PasosOpcionales.Ninguno`). Crear `CasaMaderaTemporal`, `CasaLadrilloTemporal`, etc., multiplicaría las clases sin necesidad.

## Partes del patrón

| Parte | En el código |
|---|---|
| Método plantilla (orden fijo, no `virtual`) | `ConstruccionCasa.Construir()` |
| Paso común, igual para todas | `RealizarPlanos()` (privado) |
| Pasos abstractos | `ConstruirCimientos`, `ConstruirSotano`, `ConstruirPrimerPiso`, `ConstruirSegundoPiso`, `ColocarTecho`, `ColocarAcabados`, `Pintar` |
| Hooks | `LlevaSotano`, `LlevaSegundoPiso`, `LlevaPintura` |
| Clases concretas | `ConstruccionCasaMadera`, `ConstruccionCasaLadrillo` |

## Diagrama de clases

```mermaid
classDiagram
    class ConstruccionCasa {
        <<abstract>>
        -opcionales : PasosOpcionales
        +TipoCasa : string*
        +Construir() Casa
        -RealizarPlanos() string
        #ConstruirCimientos() string*
        #ConstruirSotano() string*
        #ConstruirPrimerPiso() string*
        #ConstruirSegundoPiso() string*
        #ColocarTecho() string*
        #ColocarAcabados() string*
        #Pintar() string*
        #LlevaSotano() bool
        #LlevaSegundoPiso() bool
        #LlevaPintura() bool
    }
    class ConstruccionCasaMadera
    class ConstruccionCasaLadrillo
    class Casa {
        +Tipo : string
        +Etapas : IReadOnlyList~Etapa~
    }
    class Etapa {
        +Numero
        +Nombre
        +Detalle
        +Realizada
    }
    class PasosOpcionales {
        <<enumeration Flags>>
        Ninguno
        Sotano
        SegundoPiso
        Pintura
        Todos
    }
    ConstruccionCasa <|-- ConstruccionCasaMadera
    ConstruccionCasa <|-- ConstruccionCasaLadrillo
    ConstruccionCasa ..> Casa : construye
    Casa *-- Etapa
    ConstruccionCasa --> PasosOpcionales
```

## Ojo: no es Builder

Los dos "construyen", pero resuelven problemas distintos:

- **Template Method:** el **orden** de los pasos es fijo y lo dicta la clase base. Lo que varía es la implementación de cada paso, y se resuelve por **herencia**.
- **Builder:** el cliente o un director arma un objeto complejo **parte por parte**, eligiendo qué partes y en qué orden. Se resuelve por **composición**.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | El resultado de la obra (`Casa`, `Etapa`) y `PasosOpcionales`. |
| `BLL` | El proceso de construcción: la plantilla y sus implementaciones. No escribe en consola, devuelve la `Casa` con sus etapas. |
| `UI` | Elige qué obra hacer y muestra las etapas. |

## Ejecutar

Se abre `ConstruccionCasas\ConstruccionCasas.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

## Resultado (resumido)

```
Casa de madera (bosque) - permanente
  [x] 1. Planos        Planos generales aprobados
  [x] 2. Cimientos     Pilotes de madera tratada sobre zapatas
  [ ] 3. Sótano        (no lleva)
  [x] 4. Primer piso   Entramado de troncos y tablas machimbradas
  [x] 5. Segundo piso  Altillo de madera con vigas a la vista
  ...
Casa de ladrillo (ciudad) - permanente      -> los 8 pasos
Casa de madera (bosque) - temporal          -> sin sótano, sin segundo piso, sin pintura
```
