# Guía práctica de patrones de diseño en capas

Solución de consola en C# (.NET Framework 4.8) para **entender y practicar** los 23 patrones GoF más **Repository + Factory**, cada uno con un ejemplo chico, separado en capas y listo para usar como base de un ejercicio de examen.

---

## Cómo usar esta guía

1. **Abrí la carpeta del patrón** (por ejemplo `PruebasPatrones/14_Command/`) y leé su `README.md`. Todos tienen las mismas secciones:

   | Sección | Para qué te sirve |
   |---|---|
   | **En una frase** | Tener la idea en 10 segundos |
   | 1. ¿Qué problema resuelve? | Ver qué se complica *sin* el patrón y qué cambia *con* él |
   | 2. El ejemplo de este proyecto | De qué se trata la demo (y de qué ejercicio de clase sale) |
   | 3. Las piezas | Tabla **rol del patrón → clase → capa** |
   | 4. Cómo funciona paso a paso | El código clave, comentado |
   | 5. Lo que vas a ver | La salida real de la demo, explicada |
   | 6. Cómo reconocerlo en un enunciado | Frases típicas de examen |
   | 7. Receta para un ejercicio nuevo | Pasos + **esqueleto de código** reutilizable |
   | 8. A tener en cuenta | Errores comunes y buenas prácticas |
   | 9. No confundir con | Diferencias con los patrones parecidos |

2. **Ejecutá la demo** y compará la salida con la sección 5.
3. **Mirá el código**: cada clase tiene comentarios que indican qué rol del patrón cumple.

## Cómo ejecutar

```powershell
dotnet build PruebasPatrones.slnx
```

```powershell
& .\Capas\bin\PruebasPatrones.UI\Debug\net48\PruebasPatrones.exe
```

Se abre un menú: elegís el número del patrón, `99` ejecuta todos y `0` sale. Para ver todas las demos de una vez sin el menú:

```powershell
& .\Capas\bin\PruebasPatrones.UI\Debug\net48\PruebasPatrones.exe --all
```

En Visual Studio: abrir `PruebasPatrones.slnx` e iniciar el proyecto **PruebasPatrones.UI**.

## Arquitectura en capas

Cada capa es un **proyecto (ensamblado) distinto**, así que **el compilador impide** que una capa use otra que no le corresponde. Por ejemplo, si la BLL intenta usar algo de la DAL, no compila.

| Capa | Contiene | Puede usar |
|---|---|---|
| `Domain` | Entidades e interfaces del negocio (contratos de repositorios, Observer, State…) | nada |
| `Services` | Servicios transversales o técnicos: configuración, envío de mensajes, APIs externas | nada |
| `DAL` | Acceso a datos: repositorios concretos, mappers, factories de persistencia | `Domain` |
| `BLL` | Reglas de negocio y casos de uso | `Domain`, `Services` |
| `UI` | Demos y menú. **Es el punto de composición**: decide qué implementación concreta se inyecta en cada BLL | todas |

**Regla de oro:** las *interfaces* van en Domain y las *implementaciones técnicas* en DAL o Services. La BLL recibe interfaces por constructor y la UI elige las implementaciones (patrones 02 y 24).

Cada patrón usa **solo las capas que necesita**. La lista de capas de cada uno está en la sección 3 de su README.

### Convención de nombres

Cada clase empieza con `Pnn_Patron_` (por ejemplo `P14_Command_PanelControlIncendios`). El prefijo `P` existe porque C# no permite que un nombre empiece con un número. Así se evita que dos ejemplos choquen y se encuentra cualquier clase rápido. En los README se usan los nombres cortos (`PanelControlIncendios`).

### Configuración

`PruebasPatrones/App.config` se copia junto al ejecutable. Hoy lo usa el patrón 24: `P24_TipoRepositorio = Memoria | Archivo`.

---

## Mapa rápido

### Creacionales: cómo se crean los objetos

| # | Patrón | Ejemplo | Lo reconocés cuando dice… |
|---|---|---|---|
| 01 | Singleton | Configuración global del sistema | "una **única instancia** compartida" |
| 02 | Abstract Factory | Repositorios Memoria vs SQL (familias) | "**familias** de objetos que cambian juntas" |
| 03 | Factory Method | Emisión de Factura / Recibo | "mismo proceso, la **subclase decide qué crear**" |
| 04 | Builder | Armado de PC Gamer / Oficina | "construir **paso a paso**, partes **opcionales**" |
| 05 | Prototype | Duplicar figuras (copia superficial vs profunda) | "**clonar / duplicar** objetos existentes" |

### Estructurales: cómo se combinan clases y objetos

| # | Patrón | Ejemplo | Lo reconocés cuando dice… |
|---|---|---|---|
| 06 | Adapter | API de pagos externa en centavos | "integrar algo **externo / legacy incompatible**" |
| 07 | Bridge | Tipos de mensaje × canales de envío | "**dos dimensiones** que se combinan (N×M)" |
| 08 | Composite | Permisos Familia / Patente | "**árbol**, parte-todo, grupos que contienen grupos" |
| 09 | Decorator | Notificaciones con extras apilables | "agregar funcionalidades **opcionales y combinables**" |
| 10 | Facade | Finalizar compra: stock + pago + envío | "**interfaz simple** sobre varios subsistemas" |
| 11 | Flyweight | 1000 árboles con 2 tipos compartidos | "**miles** de objetos, ahorrar **memoria**" |
| 12 | Proxy | Acceso a archivos según permisos | "**controlar el acceso**, carga diferida, caché" |

### De comportamiento: cómo se comunican y se reparten el trabajo

| # | Patrón | Ejemplo | Lo reconocés cuando dice… |
|---|---|---|---|
| 13 | Chain of Responsibility | Aprobación de préstamos por monto | "**quién aprueba** depende del monto, pasa al siguiente" |
| 14 | Command | Panel contra incendios con deshacer | "**deshacer**, historial, botones que disparan acciones" |
| 15 | Interpreter | Calculadora de sumas y restas | "evaluar **expresiones**, gramática simple" |
| 16 | Iterator | Recorrer un catálogo de libros | "**recorrer** sin exponer la estructura" |
| 17 | Mediator | Sala de chat | "muchos objetos se comunican, **centralizar**" |
| 18 | Memento | Checkpoints de salud de un personaje | "**restaurar** un estado anterior, checkpoint" |
| 19 | Observer | Revistas y suscriptores | "**suscribirse**, notificar automáticamente" |
| 20 | State | Ciclo de vida de una orden de reparación | "el comportamiento **depende del estado**, transiciones" |
| 21 | Strategy | Disparo de alarma según abono | "**algoritmos intercambiables** elegidos por el cliente" |
| 22 | Template Method | Construcción de casas | "**mismos pasos y mismo orden**, cada tipo los hace distinto" |
| 23 | Visitor | Impuestos y exportación de productos | "**nuevas operaciones** sin modificar las clases" |

### Arquitectura / acceso a datos

| # | Patrón | Ejemplo | Lo reconocés cuando dice… |
|---|---|---|---|
| 24 | Repository + Factory | Catálogo de productos en Memoria o Archivo (según `App.config`) | "**persistencia**, ABM/CRUD, **cambiar el origen de datos**" |

### Ejercicios de clase en los que se basan

| Ejercicio (carpeta en Descargas) | Patrón en esta guía |
|---|---|
| COMMAND · *Patrones de diseño 01.pdf* | 14 Command |
| STRATEGY - STATE · *Patrones de diseño 02.pdf* | 21 Strategy (y 20 State) |
| CHAIN OF RESPONSIBILITY · *Patrones de diseño 1.pdf* | 13 Chain of Responsibility |
| TEMPLATE METHOD · *Patrones de diseño 2.pdf* | 22 Template Method |
| PROTOTYPE y PROXY · *Patrones.pdf* | 05 Prototype, 12 Proxy |
| MEMENTO y OBSERVER · *Ejercicios de motivación.pdf* | 18 Memento, 19 Observer |
| DECORATOR · *Ejercicios de motivación 13-06.pdf* | 09 Decorator |
| DAO y FACTORY · *Ejercicio de motivacion 16-05.pdf* / 1er parcial | 24 Repository + Factory (y 02, 03) |

---

## ¿Qué patrón uso? Guía rápida para un enunciado

1. **¿El problema es cómo *crear* objetos?** → Creacional.
   - ¿Uno solo en todo el sistema? → **Singleton**
   - ¿Copiar uno existente? → **Prototype**
   - ¿Armarlo en pasos o con muchas partes opcionales? → **Builder**
   - ¿Una subclase decide qué crear dentro de un proceso? → **Factory Method**
   - ¿Varios objetos relacionados que cambian juntos? → **Abstract Factory**
2. **¿El problema es cómo *combinar* o *envolver* objetos?** → Estructural.
   - ¿Interfaz incompatible? → **Adapter**
   - ¿Sumar extras? → **Decorator**
   - ¿Controlar el acceso? → **Proxy**
   - ¿Árbol? → **Composite**
   - ¿Simplificar varios subsistemas? → **Facade**
   - ¿Dos dimensiones que se combinan? → **Bridge**
   - ¿Miles de objetos repetidos? → **Flyweight**
3. **¿El problema es *quién hace qué* o *cómo se comunican*?** → Comportamiento.
   - ¿Pasa por niveles hasta que alguien lo resuelve? → **Chain**
   - ¿Acciones con deshacer o historial? → **Command**
   - ¿Volver a un estado guardado? → **Memento**
   - ¿Avisar a suscriptores? → **Observer**
   - ¿Ciclo de vida con estados? → **State**
   - ¿Algoritmo intercambiable? → **Strategy**
   - ¿Mismos pasos con variantes? → **Template Method**
   - ¿Coordinar muchos objetos? → **Mediator**
   - ¿Recorrer? → **Iterator**
   - ¿Nuevas operaciones sobre tipos estables? → **Visitor**
   - ¿Evaluar expresiones? → **Interpreter**
4. **¿Hay que guardar o leer datos?** → **Repository** (+ **Factory** para elegir la implementación).

## Cómo distinguir patrones parecidos

| Se confunden | Diferencia clave |
|---|---|
| **Factory Method** vs **Abstract Factory** | FM: **1 producto**, decide una **subclase** (herencia). AF: **familia** de productos, la crea un **objeto fábrica** (composición). |
| **Adapter** vs **Decorator** vs **Proxy** | Adapter **cambia** la interfaz. Decorator **mantiene** la interfaz y **suma** comportamiento apilable. Proxy **mantiene** la interfaz y **controla el acceso**. |
| **State** vs **Strategy** | State: los **estados cambian solos** (ciclo de vida). Strategy: **el cliente elige** el algoritmo desde afuera. |
| **Strategy** vs **Template Method** | Strategy reemplaza el algoritmo **entero** con **composición** (se cambia en ejecución). Template varía **pasos** con **herencia**. |
| **Command** vs **Memento** (para deshacer) | Command deshace con la **operación inversa**. Memento **restaura una foto** del estado. |
| **Observer** vs **Mediator** | Observer: el sujeto **avisa** a los suscriptores, en un solo sentido. Mediator: **coordina** en los dos sentidos y tiene reglas. |
| **Composite** vs **Decorator** | Composite: **muchos hijos**, representa una jerarquía. Decorator: **un** envuelto, suma comportamiento. |
| **Chain** vs **Decorator** | Chain: normalmente **uno** resuelve y corta. Decorator: **todos** actúan. |
| **Facade** vs **Mediator** | En Facade los subsistemas **no conocen** a la fachada. En Mediator los participantes **sí** conocen al mediador. |
| **Repository** vs **DAO** | DAO: más pegado a **una tabla** (Insert/Update/Delete). Repository: orientado al **objeto de negocio**, se usa como si fuera una colección. |

## Checklist de buenas prácticas para el examen

- [ ] Cada clase en la **capa correcta**: interfaces en Domain y detalles técnicos en DAL o Services.
- [ ] La BLL recibe sus dependencias **por constructor** y como **interfaces**, sin hacer `new` de clases de la DAL.
- [ ] **Validaciones** en constructores y propiedades (nulls, montos negativos, duplicados).
- [ ] La UI no tiene reglas de negocio: solo pide datos, llama a la BLL y muestra resultados.
- [ ] Nombres que muestren el rol: `XxxRepository`, `XxxFactory`, `XxxCommand`, `EstadoXxx`, `XxxDecorator`.
- [ ] Poder **explicar con una frase** por qué elegiste el patrón: qué problema tendrías sin él.
