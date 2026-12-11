# Prototype y Proxy

**Enunciado:** `Patrones.pdf`, con dos ejercicios independientes. Cada uno tiene su propia solución:

| Ejercicio | Patrón | Solución |
|---|---|---|
| 1. Duplicar figuras gráficas | **Prototype** (creacional) | `FigurasPrototype/` |
| 2. Controlar permisos sobre archivos | **Proxy de protección** (estructural) | `ArchivosProxy/` |

---

## 1. Prototype: figuras gráficas

**Por qué Prototype:** el enunciado pide *"clonar objetos existentes para crear copias **sin depender de sus clases concretas**"*. Esa frase es la definición del patrón. Cada figura sabe copiarse (`Clonar()`), así que el código que duplica trabaja con `Figura` y nunca necesita un `new Circulo(...)` ni un `if (figura is Circulo)`.

### Diagrama

```mermaid
classDiagram
    class Figura {
        <<abstract>>
        +Posicion : Punto
        +Color : string
        +Tipo : string*
        +Clonar() Figura
        #CopiarReferencias(Figura copia)
        +Area() double*
        +MoverA(x, y)
        +CambiarColor(color)
    }
    class Circulo {
        +Radio
    }
    class Rectangulo {
        +Ancho
        +Alto
    }
    class Triangulo {
        +Base
        +Altura
    }
    class Punto {
        +X
        +Y
        +Copiar() Punto
    }
    class RegistroPrototipos {
        +Registrar(nombre, Figura)
        +Crear(nombre) Figura
    }
    class LienzoBLL {
        +Agregar(Figura)
        +Duplicar(Figura) Figura
    }
    Figura <|-- Circulo
    Figura <|-- Rectangulo
    Figura <|-- Triangulo
    Figura --> Punto
    RegistroPrototipos o--> Figura : modelos
    LienzoBLL o--> Figura
```

### Decisiones

- **Copia profunda.** `MemberwiseClone()` hace una copia *superficial*: el clon compartiría el mismo `Punto` y, al mover la copia, se movería el original. Por eso `Clonar()` copia también la posición. Si una subclase agrega campos referencia, los copia en el hook `CopiarReferencias`. La demo lo comprueba con `ReferenceEquals(...) == False`.
- **No se usa `ICloneable`.** Su `Clone()` devuelve `object` y no aclara si la copia es superficial o profunda. Un `Clonar()` propio, tipado, es más claro.
- **Registro de prototipos.** Es un catálogo de figuras modelo, que se piden por nombre. Siempre entrega un clon, así que el modelo guardado nunca se altera.

### Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Figura` y sus subclases, con la lógica de clonado y las validaciones. |
| `BLL` | `RegistroPrototipos` y `LienzoBLL`. `Duplicar` clona la figura y corre la copia para que no quede encima del original. |
| `UI` | La demo. |

Se abre `FigurasPrototype\FigurasPrototype.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
3. Modifico una copia: el original no cambia (copia profunda)
  Original: Círculo    rojo   en (0, 0)     radio 5, área 78,54
  Copia:    Círculo    azul   en (200, 200) radio 5, área 78,54
  ¿Comparten la posición? False
```

---

## 2. Proxy de protección: archivos con permisos

**Por qué Proxy:** el enunciado pide *"controlar el acceso **sin modificar la clase que maneja los archivos**"* y *"validar los permisos **antes de delegar la llamada al objeto real**"*. Eso es un **Proxy de protección**: un objeto con la **misma interfaz** que el real, que se interpone, controla y recién después delega.

### Diagrama

```mermaid
classDiagram
    class IGestorArchivos {
        <<interface>>
        +Leer(nombre) string
        +Escribir(nombre, contenido)
        +Eliminar(nombre)
    }
    class GestorArchivosDisco {
        -carpetaRaiz : string
    }
    class GestorArchivosProxy {
        -real : IGestorArchivos
        -usuario : Usuario
        -Verificar(Permiso, nombre)
    }
    class Usuario {
        +Nombre
        +Permisos : Permiso
        +Puede(Permiso) bool
    }
    class Permiso {
        <<enumeration Flags>>
        Lectura
        Escritura
        Eliminacion
    }
    IGestorArchivos <|.. GestorArchivosDisco : Real Subject
    IGestorArchivos <|.. GestorArchivosProxy : Proxy
    GestorArchivosProxy --> IGestorArchivos : delega
    GestorArchivosProxy --> Usuario
    Usuario --> Permiso
```

### Decisiones

- **El objeto real no se toca.** `GestorArchivosDisco` no sabe nada de usuarios ni permisos.
- **La seguridad es una regla de negocio**, así que el proxy vive en la **BLL**. El acceso a disco es la **DAL**.
- **El cliente no distingue proxy de objeto real:** recibe un `IGestorArchivos`.
- **Errores claros.** Sin permiso, se lanza `AccesoDenegadoException`, con el usuario, el permiso que faltó y el archivo.
- **Los permisos son `[Flags]`**, así que se combinan: `Lectura | Escritura`.
- **Guarda contra rutas maliciosas.** El gestor real no deja salir de su carpeta raíz: un nombre como `..\..\algo` se rechaza.

**Ojo con Decorator.** La estructura es casi igual: misma interfaz y un objeto envuelto. La diferencia está en la **intención**:
- **Proxy** *controla el acceso* al objeto: puede impedir que la llamada llegue.
- **Decorator** *agrega comportamiento* y siempre delega.

### Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `IGestorArchivos`, `Usuario`, `Permiso` y `AccesoDenegadoException`. |
| `DAL` | `GestorArchivosDisco`, el objeto real que usa `System.IO`. |
| `BLL` | `GestorArchivosProxy`, el control de permisos. |
| `UI` | La demo con tres usuarios. Usa una carpeta temporal y la borra al terminar. |

Se abre `ArchivosProxy\ArchivosProxy.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Invitado (permisos: Lectura)
  Leer      OK: "Versión inicial"
  Escribir  DENEGADO: Invitado no tiene permiso de Escritura sobre "informe.txt".
  Eliminar  DENEGADO: Invitado no tiene permiso de Eliminacion sobre "informe.txt".

> Editor (permisos: Lectura, Escritura)
  Leer      OK: "Versión inicial"
  Escribir  OK
  Eliminar  DENEGADO: Editor no tiene permiso de Eliminacion sobre "informe.txt".

> Admin (permisos: Todos)
  Leer      OK: "Editado por Editor"
  Escribir  OK
  Eliminar  OK
```
