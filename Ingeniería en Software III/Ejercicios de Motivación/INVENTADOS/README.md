# Ejercicios de motivación inventados

Un ejercicio por cada patrón GoF que **no** estaba en los ejercicios originales. Cada uno tiene la misma estructura que los originales:

- **`ENUNCIADO.md`:** el problema, sin nombrar el patrón, con las preguntas de siempre:
  1. categoría;
  2. patrón;
  3. diagrama de clases;
  4. implementación en capas.
- **`README.md`:** la resolución, con las respuestas, el diagrama, la responsabilidad de cada capa y la salida de los casos de prueba.
- **Una solución .NET Framework 4.8** con **un proyecto por capa** (`UI`, `BLL`, `DAL`, `Services`, `Domain`), solo con las capas que el ejercicio necesita.

| Patrón | Categoría | Ejercicio | Capas |
|---|---|---|---|
| [Singleton](SINGLETON/README.md) | Creacional | Turnos de una clínica: sesión, bitácora y configuración únicas | UI, BLL, DAL, Services, Domain |
| [Builder](BUILDER/README.md) | Creacional | Armado de PCs: la misma receta produce la PC o el presupuesto | UI, BLL, DAL, Domain |
| [Factory Method](FACTORY%20METHOD/README.md) | Creacional | Importador de extractos bancarios con un formato por entidad | UI, BLL, DAL, Services, Domain |
| [Adapter](ADAPTER/README.md) | Estructural | Tres pasarelas de pago con librerías que no se pueden modificar | UI, BLL, DAL, Services, Domain |
| [Bridge](BRIDGE/README.md) | Estructural | 3 reportes × 4 formatos (texto, Markdown, CSV, HTML) | UI, BLL, DAL, Services, Domain |
| [Composite](COMPOSITE/README.md) | Estructural | Kits de productos que contienen otros kits | UI, BLL, DAL, Domain |
| [Facade](FACADE/README.md) | Estructural | Inscripción a materias que coordina seis subsistemas | UI, BLL, DAL, Services, Domain |
| [Flyweight](FLYWEIGHT/README.md) | Estructural | 24.100 butacas de un estadio que comparten 5 sectores (se mide la memoria) | UI, BLL, DAL, Domain |
| [Interpreter](INTERPRETER/README.md) | Comportamiento | Motor de promociones con un lenguaje de reglas | UI, BLL, DAL, Services, Domain |
| [Iterator](ITERATOR/README.md) | Comportamiento | Reproductor: playlist en orden, aleatoria y filtrada, y catálogo paginado | UI, BLL, DAL, Domain |
| [Mediator](MEDIATOR/README.md) | Comportamiento | Sala de subastas con postores automáticos y anti-francotirador | UI, BLL, DAL, Domain |
| [Visitor](VISITOR/README.md) | Comportamiento | Patrimonio: valuación, impuesto, validación y declaración jurada | UI, BLL, DAL, Services, Domain |

**Patrones que ya estaban en los ejercicios originales:**
- Chain of Responsibility
- Command
- DAO + Factory (estructuralmente, un Abstract Factory)
- Decorator
- Memento
- Observer
- Prototype
- Proxy
- Strategy
- State
- Template Method

**Para ejecutar:** se abre el `.sln` de cada carpeta en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5. `UI` ya es el proyecto de inicio.

Todos los datos (personas, bancos, proveedores, impuestos, cotizaciones) son **ficticios**.
