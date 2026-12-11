# 02 · Abstract Factory (Creacional)

> **En una frase:** una fábrica que crea **una familia completa de objetos que van juntos**, y cambiando de fábrica cambiás toda la familia de una vez.

> Los nombres reales llevan el prefijo `P02_AbstractFactory_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

A veces hay **varios objetos que tienen que ser compatibles entre sí**. Por ejemplo, el repositorio de Clientes y el de Pedidos: o los dos usan SQL, o los dos usan memoria. Mezclarlos sería un error.

- **Sin el patrón:** la BLL hace `new SqlClienteRepository()` y `new SqlPedidoRepository()`. Para pasar a memoria hay que tocar cada `new`, y es fácil olvidarse uno.
- **Con el patrón:** la BLL recibe **una fábrica** y le pide los repositorios. Cambiar de familia es cambiar **una sola línea**: qué fábrica se le pasa.

## 2. El ejemplo de este proyecto

Un sistema registra un cliente y su pedido. Hay dos "motores" de persistencia: **Memoria** (lista en RAM) y **SQL Server**, que está simulado imprimiendo el `EXEC` que haría.

La demo ejecuta la **misma BLL** dos veces: primero con la fábrica de Memoria y después con la de SQL.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **AbstractFactory** | `IRepositoryFactory` (`CrearClienteRepository()`, `CrearPedidoRepository()`) | Domain |
| **AbstractProduct** | `IClienteRepository`, `IPedidoRepository` | Domain |
| **ConcreteFactory** | `MemoryRepositoryFactory`, `SqlRepositoryFactory` | DAL |
| **ConcreteProduct** | `MemoryClienteRepository`, `MemoryPedidoRepository`, `SqlClienteRepository`, `SqlPedidoRepository` | DAL |
| **Client** | `GestionPedidosBLL` | BLL |
| Composición | `DemoAbstractFactory` (elige la fábrica concreta) | UI |

**Clave de capas:** las *interfaces* están en Domain y las *implementaciones* en DAL. La BLL solo conoce Domain, así que **no puede depender de SQL aunque quiera**: el compilador no la deja. La UI es quien elige la fábrica concreta y se la pasa a la BLL.

## 4. Cómo funciona paso a paso

```text
UI:  new GestionPedidosBLL( new SqlRepositoryFactory() )      ← única línea que decide "SQL"
            │
BLL:  _clienteRepo = factory.CrearClienteRepository();   → SqlClienteRepository
      _pedidoRepo  = factory.CrearPedidoRepository();    → SqlPedidoRepository   (misma familia garantizada)
      ...
      _clienteRepo.Guardar(cliente);   // la BLL no sabe si es SQL o memoria
```

## 5. Lo que vas a ver (opción 2)

```text
-- Usando familia Memoria --
[DAL - Memoria] Cliente 'Mateo' guardado en lista en RAM.
[DAL - Memoria] Pedido 'Cambio de pantalla' guardado en lista en RAM.
-- Cambiando a familia SQL Server --
[DAL - SQL Server] EXEC sp_Cliente_Insert @Nombre='Mateo'
[DAL - SQL Server] EXEC sp_Pedido_Insert @Desc='Cambio de pantalla'
```

Fijate que la BLL es la misma y lo único que cambió fue la fábrica.

## 6. Cómo reconocerlo en un enunciado

- "el sistema debe soportar **distintos motores** (SQL, XML, memoria) y cada uno tiene **su conjunto de DAOs**"
- "**familias** de objetos relacionados", "temas visuales: Claro / Oscuro (botón + ventana + menú)"
- "cambiar de proveedor completo **sin tocar la lógica de negocio**"

## 7. Receta para un ejercicio nuevo

1. Listá los **productos** de la familia (ej. `IClienteDAO`, `IProductoDAO`, `IVentaDAO`) → interfaces en Domain.
2. Creá la **fábrica abstracta** con un método `CrearX()` por producto → interfaz en Domain.
3. Por cada variante (SQL, XML…), implementá **todos** los productos y **una** fábrica concreta → DAL.
4. La BLL recibe la fábrica por constructor y solo usa interfaces.
5. La UI (o un `App.config`) decide qué fábrica concreta usar.

```csharp
public interface IDaoFactory { IClienteDao CrearClienteDao(); IVentaDao CrearVentaDao(); }

public class SqlDaoFactory : IDaoFactory
{
    public IClienteDao CrearClienteDao() => new SqlClienteDao();
    public IVentaDao   CrearVentaDao()   => new SqlVentaDao();
}

public class VentaBLL
{
    private readonly IClienteDao _clientes; private readonly IVentaDao _ventas;
    public VentaBLL(IDaoFactory f) { _clientes = f.CrearClienteDao(); _ventas = f.CrearVentaDao(); }
}
```

## 8. A tener en cuenta

- **Agregar una familia nueva es fácil**: una fábrica más con sus productos, sin tocar nada existente.
- **Agregar un producto nuevo cuesta más**: hay que sumar el método a la interfaz y a *todas* las fábricas.
- Si solo hay **un** producto, no hace falta Abstract Factory: alcanza con un Factory simple (ver 24_Repository) o con Factory Method (03).

## 9. No confundir con

- **Factory Method (03):** crea **un** producto, y la decisión la toma una **subclase** (herencia). Abstract Factory crea **varios** productos relacionados mediante un **objeto fábrica** (composición).
- **Factory "simple"** (un `switch` que devuelve un objeto según un enum o el config): no es un patrón GoF, pero es lo más usado en los parciales. Lo tenés en 24_Repository.
