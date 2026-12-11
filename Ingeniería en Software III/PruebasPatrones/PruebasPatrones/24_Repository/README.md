# 24 · Repository + Factory (Arquitectura / acceso a datos)

> **En una frase:** la BLL guarda y busca objetos de negocio a través de una **interfaz que parece una colección** (`Agregar`, `BuscarPorId`, `ListarTodos`…), sin saber si los datos están en memoria, en un archivo o en SQL. Una **Factory** decide qué implementación usar.

> No es un patrón GoF, pero está en la teoría de la materia (*Repaso Patrones de Diseño*) y es **lo que piden los parciales** (1er parcial: "Repository + Factory con cualquier backend"). Los nombres reales llevan el prefijo `P24_Repository_`.

---

## 1. ¿Qué problema resuelve?

- **Sin el patrón:** la BLL tiene `File.ReadAllLines(...)` o `SqlCommand` mezclados con las reglas de negocio. Cambiar de archivo a SQL obliga a reescribir la BLL, y no se puede probar la lógica sin la base real.
- **Con el patrón:**
  - el **Repository** esconde *cómo* se guardan los datos detrás de una interfaz;
  - la **Factory** concentra *cuál* implementación se usa (según `App.config`);
  - la BLL solo conoce la interfaz.

## 2. El ejemplo de este proyecto

Un **catálogo de productos** (id, nombre, precio) con alta, aumento de precio, baja y listado. Hay dos implementaciones del repositorio:
- **Memoria**: una `List` en RAM.
- **Archivo**: un `.txt` con una línea por producto. Los datos **quedan guardados entre ejecuciones**.

La demo:
1. muestra qué repositorio eligió la Factory leyendo el `App.config`;
2. ejecuta **la misma BLL** con Memoria y con Archivo, con el mismo resultado;
3. crea un repositorio **nuevo** sobre el mismo archivo y encuentra los datos guardados.

## 3. Las piezas y por qué está cada una en su capa

| Pieza | Clase del ejemplo | Capa | Por qué ahí |
|---|---|---|---|
| Entidad | `Producto` (valida nombre y precio) | Domain | Es el negocio puro |
| **Repository (contrato)** | `IProductoRepository` | **Domain** | Así la BLL lo usa **sin referenciar la DAL** |
| Repository concreto | `ProductoRepositoryMemoria`, `ProductoRepositoryArchivo` | DAL | Detalle técnico de persistencia |
| Mapper | `ProductoMapper` (objeto ⇄ línea `1;Mouse;15000`) | DAL (`internal`) | Solo lo usa el repositorio de archivo |
| **Factory** | `RepositoryFactory.Crear(tipo)` / `CrearDesdeConfiguracion()` | DAL | **Único** lugar que hace `new` de las clases concretas |
| Enum de tipos | `TipoPersistencia { Memoria, Archivo }` | DAL | |
| Reglas de negocio | `ProductoBLL` (recibe `IProductoRepository` por constructor) | BLL | No conoce ni Memoria ni Archivo |
| Composición | `DemoRepository` (pide el repo a la Factory y lo inyecta en la BLL) | UI | Es quien "arma" la aplicación |

```text
 UI ──usa──► Factory (DAL) ──crea──► RepositoryArchivo (DAL) ──implementa──► IProductoRepository (Domain)
  │                                                                                   ▲
  └──new ProductoBLL(repo)──► ProductoBLL (BLL) ──────────────depende de─────────────┘
```

## 4. Cómo funciona paso a paso

```csharp
// Domain: el contrato
public interface IProductoRepository
{
    void Agregar(Producto p);
    Producto BuscarPorId(int id);                 // null si no existe
    IList<Producto> ListarTodos();
    void Actualizar(Producto p);
    bool Eliminar(int id);
}

// DAL: la Factory lee el App.config
public static IProductoRepository CrearDesdeConfiguracion()
{
    string valor = ConfigurationManager.AppSettings["P24_TipoRepositorio"];   // "Memoria" o "Archivo"
    // valida el valor y llama a Crear(tipo):
    //   Memoria → new ProductoRepositoryMemoria()
    //   Archivo → new ProductoRepositoryArchivo(ruta)
}

// BLL: reglas de negocio usando SOLO la interfaz
public string AumentarPrecio(int id, decimal porcentaje)
{
    if (porcentaje <= 0 || porcentaje > 50) return "El aumento debe estar entre 0% y 50%.";   // regla
    var p = _repositorio.BuscarPorId(id);
    p.Precio = p.Precio * (1 + porcentaje / 100m);
    _repositorio.Actualizar(p);                                                              // persistir
    ...
}

// UI: composición
var bll = new ProductoBLL(RepositoryFactory.CrearDesdeConfiguracion());
```

**Configuración** (`PruebasPatrones/App.config`). Se copia junto al `.exe` como `PruebasPatrones.exe.config`:

```xml
<add key="P24_TipoRepositorio" value="Archivo" />   <!-- Memoria | Archivo -->
<add key="P24_RutaArchivo" value="productos.txt" />
```

Si ponés un valor inválido (por ejemplo `Oracle`), la Factory lanza un error claro: *"no es válido. Use Memoria o Archivo"*.

## 5. Lo que vas a ver (opción 24)

```text
Repositorio elegido por App.config: P24_Repository_ProductoRepositoryArchivo
-- BLL usando repositorio en MEMORIA --
Alta: #1 Mouse ($15.000,00)
Alta: #2 Teclado ($42.000,00)
Alta: #3 Auriculares ($30.000,00)
No se dio de alta: ya existe el producto #1.          <- regla de negocio
Aumento de 10%: #2 Teclado ($46.200,00)
El aumento debe estar entre 0% y 50%.                 <- regla de negocio
Baja del producto #3.
Catálogo: #1 Mouse ($15.000,00), #2 Teclado ($46.200,00) | Valor total: $61.200,00
-- BLL usando repositorio en ARCHIVO --
...(idéntico: la BLL no nota la diferencia)...
-- Nueva instancia leyendo el mismo archivo --
  #1 Mouse ($15.000,00)
  #2 Teclado ($46.200,00)
Contenido del archivo:
  1;Mouse;15000
  2;Teclado;46200.0
```

## 6. Cómo reconocerlo en un enunciado

- "aplicar **Repository**", "**DAO**", "**capa de acceso a datos**", "**persistir** en memoria / archivo / XML / SQL"
- "debe poder **cambiarse el origen de datos**", "elegir la persistencia **por configuración**"
- "operaciones **ABM / CRUD**": Agregar, Buscar, Listar, Actualizar, Eliminar

## 7. Receta para un parcial (paso a paso)

1. **Domain**: la entidad (con validaciones en sus propiedades) y `IXxxRepository` con las operaciones CRUD.
2. **DAL**:
   - `XxxRepositoryMemoria` con una `List<Xxx>`;
   - un segundo backend (`XxxRepositoryArchivo` con un mapper, o `XxxRepositorySql`);
   - `enum TipoPersistencia`;
   - `RepositoryFactory` con `switch (tipo)` y la lectura de `ConfigurationManager.AppSettings[...]`. Agregá la referencia a `System.Configuration` en el proyecto.
3. **BLL**: `XxxBLL(IXxxRepository repo)` con las **reglas** (duplicados, límites, cálculos). No escribe SQL ni archivos.
4. **UI**: `var bll = new XxxBLL(RepositoryFactory.CrearDesdeConfiguracion());` y el menú.
5. **App.config** de la UI: `<appSettings><add key="TipoRepositorio" value="Memoria" /></appSettings>`.

```csharp
public static class RepositoryFactory
{
    public static IClienteRepository Crear()
    {
        switch (ConfigurationManager.AppSettings["TipoRepositorio"])
        {
            case "Memoria": return new ClienteRepositoryMemoria();
            case "Sql":     return new ClienteRepositorySql(ConfigurationManager.ConnectionStrings["Db"].ConnectionString);
            default: throw new ConfigurationErrorsException("TipoRepositorio inválido");
        }
    }
}
```

**Si piden que el repositorio sea único** (una sola instancia compartida), la Factory puede guardarlo en un campo `static` y devolver siempre el mismo. Eso es combinarlo con Singleton (01).

## 8. A tener en cuenta

- **La interfaz va en Domain (o BLL), nunca en DAL.** Si estuviera en DAL, la BLL tendría que referenciar la DAL y se pierde el desacople.
- `BuscarPorId` devuelve `null` si no existe, y la BLL decide qué hacer. La regla de "no duplicar" puede estar en la BLL (mensaje amigable) **y** en el repo (protección final).
- `ListarTodos` devuelve una **copia**, para que nadie modifique la lista interna desde afuera.
- Para archivos usá `CultureInfo.InvariantCulture` al escribir y leer números. Si no, `46200,0` y `46200.0` se confunden según la configuración regional de Windows.
- Una ruta relativa se resuelve contra la carpeta del `.exe` (`AppDomain.CurrentDomain.BaseDirectory`), no contra la carpeta desde donde se ejecutó el programa.

## 9. No confundir con

- **DAO:** muy parecido. El DAO suele estar más pegado a **una tabla** (`ClienteDAO` con `Insert`, `Update`, `Delete`), mientras que el Repository está orientado al **objeto de negocio** y se usa como si fuera una colección. En los parciales, cualquiera de los dos nombres sirve si se respeta la separación en capas.
- **Abstract Factory (02):** si hay **varios** repositorios que tienen que cambiar juntos (Clientes + Pedidos + Productos en SQL o en memoria), la Factory simple se convierte en una Abstract Factory con un método por repositorio.
