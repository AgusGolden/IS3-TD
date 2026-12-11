# 03 · Factory Method (Creacional)

> **En una frase:** la clase base tiene el proceso completo, pero **deja que cada subclase decida qué objeto crear** dentro de ese proceso.

> Los nombres reales llevan el prefijo `P03_FactoryMethod_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Tenés un proceso que siempre es igual (validar → crear documento → emitir), pero **el tipo de objeto que se crea cambia** según el caso.

- **Sin el patrón:** dentro del proceso hay un `switch (tipo) { case Factura: new Factura(); case Recibo: new Recibo(); }`. Cada tipo nuevo obliga a modificar ese método.
- **Con el patrón:** el proceso llama a un método abstracto `CrearComprobante()`. Cada subclase lo implementa con su `new`. Para un tipo nuevo agregás **una subclase** y no tocás el proceso.

## 2. El ejemplo de este proyecto

Un sistema emite comprobantes. El flujo `ProcesarEmision(monto)` valida el monto y emite, y es igual para todos. Lo único que cambia es **qué comprobante se crea**: una **Factura** o un **Recibo**.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Product** | `IComprobante` (`Emitir(monto)`) | Domain |
| **ConcreteProduct** | `Factura`, `Recibo` | Domain |
| **Creator** | `CreadorComprobante`: tiene `ProcesarEmision()` y el método abstracto `CrearComprobante()` | BLL |
| **ConcreteCreator** | `CreadorFactura`, `CreadorRecibo` | BLL |

## 4. Cómo funciona paso a paso

```csharp
public abstract class CreadorComprobante
{
    protected abstract IComprobante CrearComprobante();     // ← EL "factory method"

    public string ProcesarEmision(decimal monto)            // proceso común, escrito UNA vez
    {
        if (monto <= 0) throw ...;
        IComprobante c = CrearComprobante();               // no sabe si es Factura o Recibo
        return c.Emitir(monto);
    }
}

public class CreadorFactura : CreadorComprobante
{
    protected override IComprobante CrearComprobante() => new Factura();   // la subclase decide
}
```

En la demo, `creador = new CreadorFactura()` y luego `creador = new CreadorRecibo()`. Se llama al **mismo** `ProcesarEmision` y el resultado cambia.

## 5. Lo que vas a ver (opción 3)

```text
[Factura] Emitida por $15.000,00 (incluye discriminación de IVA).
[Recibo] Emitido por $8.500,00 (constancia de pago).
```

## 6. Cómo reconocerlo en un enunciado

- "el **proceso general es el mismo**, pero el objeto que se crea **varía según el tipo**"
- "en el futuro se agregarán **nuevos tipos** (de transporte, de documento, de boleto…) sin modificar lo existente"
- "cada **subclase** sabe qué producto crear"

> En el 1er parcial (boletos **Turista / Ejecutivo**) se usó exactamente esto: `CreadorBoleto` con `CreadorBoletoTurista` y `CreadorBoletoEjecutivo`.

## 7. Receta para un ejercicio nuevo

1. Interfaz o clase abstracta del **producto** (`IBoleto`, `INotificacion`…) con las subclases concretas → Domain.
2. Clase abstracta **Creador** con `protected abstract IProducto Crear...()` y un método público que hace el proceso y usa ese método → BLL.
3. Un **Creador concreto** por cada producto, que solo hace `return new X(...)`.
4. Si hay que elegir el creador según un enum, se agrega un pequeño `switch` que devuelve el creador adecuado. Ese `switch` queda en un solo lugar.

```csharp
public abstract class CreadorBoleto
{
    protected abstract Boleto CrearBoleto(int numero, DateTime salida);
    public Boleto Procesar(int numero, DateTime salida)
    {
        Boleto b = CrearBoleto(numero, salida);
        // pasos comunes: validar, calcular, registrar...
        return b;
    }
}
public class CreadorBoletoTurista : CreadorBoleto
{
    protected override Boleto CrearBoleto(int n, DateTime s) => new Turista(n, s);
}
```

## 8. A tener en cuenta

- Lo importante es que **el método de creación es abstracto y lo implementa la subclase**. Un método estático con un `switch` adentro **no es** Factory Method: es un Factory simple.
- El Creator **no es solo una fábrica**: tiene lógica propia (`ProcesarEmision`), y crear el objeto es una parte de esa lógica.

## 9. No confundir con

- **Abstract Factory (02):** crea **familias** de varios productos con un objeto fábrica. Factory Method crea **un** producto mediante herencia.
- **Template Method (22):** Factory Method es en realidad un Template Method donde el "paso variable" es **crear un objeto**.
