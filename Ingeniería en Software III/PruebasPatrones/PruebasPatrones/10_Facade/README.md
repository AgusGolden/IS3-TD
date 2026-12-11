# 10 · Facade (Estructural)

> **En una frase:** una clase con **un método simple** que, por dentro, coordina **varios subsistemas** complejos para que el cliente no tenga que hacerlo.

> Los nombres reales llevan el prefijo `P10_Facade_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Una operación de negocio requiere llamar a **varios servicios en un orden preciso** y manejar los errores entre ellos.

- **Sin el patrón:** la UI, o cada pantalla, llama a Stock, después a Pago, después a Envío, y si el pago falla tiene que acordarse de liberar el stock. Esa lógica termina copiada en varios lugares.
- **Con el patrón:** la UI llama a `facade.FinalizarCompra(pedido)` y la fachada se encarga de todo.

## 2. El ejemplo de este proyecto

Una tienda online finaliza una compra coordinando tres subsistemas:
1. **Stock**: reserva las unidades. Hay 5 teclados y 2 monitores.
2. **Pago**: cobra. Rechaza montos mayores a $200.000, el límite de la tarjeta.
3. **Envío**: programa el despacho y devuelve un código de seguimiento.

La demo prueba **tres caminos**:
- todo sale bien;
- el **pago se rechaza**, y la fachada **deshace la reserva de stock**;
- **no hay stock**, y ni siquiera se intenta cobrar.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Facade** | `CompraFacade.FinalizarCompra(pedido)` | BLL |
| **Subsistemas** | `StockService`, `PagoService`, `EnvioService` | Services |
| Datos de entrada | `PedidoCompra` | Domain |
| **Client** | `DemoFacade`: solo conoce la fachada | UI |

## 4. Cómo funciona paso a paso

```csharp
public string FinalizarCompra(PedidoCompra pedido)
{
    // 0. validar datos del pedido
    if (!_stock.ReservarStock(pedido.Producto, pedido.Cantidad))
        return "Sin stock disponible.";                       // corta antes de cobrar

    if (!_pago.Cobrar(pedido.MontoTotal))
    {
        _stock.LiberarReserva(pedido.Producto, pedido.Cantidad);   // compensa lo ya hecho
        return "Pago rechazado. Se liberó la reserva de stock.";
    }

    string tracking = _envio.ProgramarDespacho(pedido.DireccionEnvio);
    return "Compra completada. Seguimiento: " + tracking;
}
```

**El orden y la compensación cuando algo falla** son justamente lo que la fachada le ahorra al cliente.

## 5. Lo que vas a ver (opción 10)

```text
-- Compra 1: todo sale bien --
[Subsistema Stock] Reservadas 1 u. de 'Teclado Mecánico'. Quedan 4.
[Subsistema Pago] Cobro de $85.000,00 aprobado.
[Subsistema Envío] Despacho programado hacia 'Av. Corrientes 1234, CABA'.
[Facade] Compra completada con éxito. Código de seguimiento: TRACK-9941
-- Compra 2: el pago se rechaza y la fachada deshace la reserva --
[Subsistema Stock] Reservadas 2 u. de 'Monitor 27"'. Quedan 0.
[Subsistema Pago] Cobro de $640.000,00 RECHAZADO (supera el límite de $200.000,00).
[Subsistema Stock] Liberada la reserva de 2 u. de 'Monitor 27"'. Quedan 2.
[Facade] Pago rechazado. Se liberó la reserva de stock.
-- Compra 3: no hay stock suficiente, ni siquiera se intenta cobrar --
[Subsistema Stock] Solo hay 2 u. de 'Monitor 27"' (se pidieron 3).
[Facade] Sin stock disponible.
```

## 6. Cómo reconocerlo en un enunciado

- "el cliente **no debería conocer** la complejidad de los subsistemas"
- "una **interfaz única / simplificada** para…", "un **punto de entrada** que coordina…"
- "proceso que involucra **varios servicios**": compra, alta de cliente con verificación y mail, generación de presupuesto con PDF

## 7. Receta para un ejercicio nuevo

1. Identificá los **subsistemas** (clases de servicio, cada uno con su responsabilidad).
2. Creá la **fachada** con un método por operación de alto nivel (`RegistrarCliente`, `GenerarPresupuesto`).
3. En cada método: validar → llamar a los subsistemas en orden → **compensar si algo falla** → devolver un resultado simple.
4. El cliente (UI) solo usa la fachada.

```csharp
public class AltaClienteFacade
{
    private readonly ValidadorDni _dni = new ValidadorDni();
    private readonly ClienteRepository _repo = new ClienteRepository();
    private readonly ServicioMail _mail = new ServicioMail();

    public string Registrar(Cliente c)
    {
        if (!_dni.EsValido(c.Dni)) return "DNI inválido";
        _repo.Guardar(c);
        _mail.EnviarBienvenida(c.Email);
        return "Cliente registrado";
    }
}
```

## 8. A tener en cuenta

- La fachada **no reemplaza** a los subsistemas: el que necesite algo avanzado todavía puede usarlos directo.
- Cuidado con que la fachada se vuelva un "objeto que hace todo". Si crece mucho, conviene dividirla en varias fachadas por tema.
- En este ejemplo la fachada crea los servicios con `new`. En un sistema real conviene recibirlos por constructor, para poder probarla con servicios falsos.

## 9. No confundir con

- **Adapter (06):** adapta **un** componente a una interfaz que ya existe. Facade crea una interfaz **nueva y más simple** sobre **varios** componentes.
- **Mediator (17):** también coordina objetos, pero estos **se conocen con el mediador y le hablan**. En Facade los subsistemas **no saben** que la fachada existe.
