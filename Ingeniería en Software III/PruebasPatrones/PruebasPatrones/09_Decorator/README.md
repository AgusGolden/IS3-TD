# 09 · Decorator (Estructural)

> **En una frase:** **envuelve** un objeto con otro que tiene la misma interfaz para **sumarle comportamiento**, y podés apilar todos los envoltorios que quieras.

> Los nombres reales llevan el prefijo `P09_Decorator_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Querés agregar **funcionalidades opcionales y combinables** a un objeto sin modificar su clase.

- **Sin el patrón:** `EmailConPrioridad`, `EmailConPrioridadYBase64`, `EmailConHistorial`, `SmsConPrioridad`… Una subclase por cada combinación posible.
- **Con el patrón:** cada extra es **una clase decoradora**, y las combinaciones se arman al crear el objeto, anidando: `new Historial(new Base64(new Prioridad(new Email())))`.

## 2. El ejemplo de este proyecto

Basado en `Ejercicios de motivación 13-06.pdf`, ejercicio 1: se envía un **código de recuperación de contraseña**. El envío base es por Email (o SMS), y se le pueden sumar extras:
- **PrioridadAlta**: antepone `[PRIORIDAD ALTA]` al mensaje.
- **Base64**: codifica el mensaje.
- **Historial**: registra el envío con la hora.

La demo envía un mensaje simple y después uno con **los tres decoradores apilados**. La BLL es la misma en los dos casos.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Component** | `INotificador` (`Enviar(destinatario, mensaje)`) | Services |
| **ConcreteComponent** | `NotificadorEmail`, `NotificadorSms` | Services |
| **Decorator** (base) | `NotificadorDecorator`: implementa `INotificador` **y** guarda un `INotificador` envuelto | Services |
| **ConcreteDecorator** | `PrioridadAltaDecorator`, `CodificacionBase64Decorator`, `HistorialDecorator` | Services |
| Client | `NotificacionBLL`: recibe un `INotificador` y no sabe si está decorado | BLL |

## 4. Cómo funciona paso a paso

```csharp
public abstract class NotificadorDecorator : INotificador     // ① ES un INotificador...
{
    protected readonly INotificador Envuelto;                  // ② ...y TIENE un INotificador
    protected NotificadorDecorator(INotificador e) { Envuelto = e; }
    public virtual void Enviar(string d, string m) => Envuelto.Enviar(d, m);   // por defecto delega
}

public class PrioridadAltaDecorator : NotificadorDecorator
{
    public PrioridadAltaDecorator(INotificador e) : base(e) { }
    public override void Enviar(string d, string m)
        => base.Enviar(d, "[PRIORIDAD ALTA] " + m);            // ③ agrega algo y delega
}
```

La llamada atraviesa las capas **de afuera hacia adentro**:

```text
Historial ──► Base64 ──► Prioridad ──► Email
(registra)   (codifica)  (antepone)    (envía)
```

Por eso en la salida el `[PRIORIDAD ALTA]` aparece **fuera** del Base64: Prioridad actúa *después* de que Base64 ya codificó el texto. **El orden de los envoltorios cambia el resultado.**

## 5. Lo que vas a ver (opción 9)

```text
[Email -> usuario@mail.com] Tu código de recuperación es: 482910
-- Con decoradores apilados (Prioridad + Base64 + Historial) --
  [Historial] Registrando envío a admin@mail.com (20:00:14)
[Email -> admin@mail.com] [PRIORIDAD ALTA] [BASE64:VHUgY8OzZGlnbyBkZSByZWN1cGVyYWNpw7NuIGVzOiA4MTcyNjQ=]
```

## 6. Cómo reconocerlo en un enunciado

- "agregar **funcionalidades extra** de forma **dinámica / opcional / combinable**"
- "**sin modificar** la clase original", "evitar **muchas subclases** por combinación"
- Casos típicos: extras de un producto (café + leche + crema), descuentos acumulables, cifrado/compresión/log sobre un flujo, adicionales de un servicio.

## 7. Receta para un ejercicio nuevo

1. **Interfaz** común (`IBebida` con `Costo()` y `Descripcion()`).
2. **Componente concreto** base (`Cafe`).
3. **Decorador abstracto** que implementa la interfaz, recibe otra instancia de ella por constructor y delega.
4. Un **decorador concreto** por cada extra, que hace `base.Metodo()` y le suma lo suyo.

```csharp
public interface IBebida { decimal Costo(); string Descripcion(); }
public class Cafe : IBebida { public decimal Costo() => 1000; public string Descripcion() => "Café"; }

public abstract class ExtraDecorator : IBebida
{
    protected readonly IBebida Bebida;
    protected ExtraDecorator(IBebida b) { Bebida = b; }
    public virtual decimal Costo() => Bebida.Costo();
    public virtual string Descripcion() => Bebida.Descripcion();
}
public class ConLeche : ExtraDecorator
{
    public ConLeche(IBebida b) : base(b) { }
    public override decimal Costo() => base.Costo() + 300;
    public override string Descripcion() => base.Descripcion() + " + leche";
}
// var pedido = new ConLeche(new ConLeche(new Cafe()));   // doble leche: $1600
```

## 8. A tener en cuenta

- El decorador **siempre debe delegar** en el envuelto, salvo que a propósito quiera cortar la cadena.
- **El orden importa.** Hay que pensar qué decorador va por fuera y cuál por dentro.
- El cliente (la BLL) recibe la **interfaz** y no tiene que saber si el objeto está decorado.

## 9. No confundir con

- **Proxy (12):** misma interfaz, pero sirve para **controlar el acceso** (permitir, denegar, cachear o cargar recién cuando hace falta), no para sumar funcionalidades. Normalmente hay uno solo, no una pila.
- **Adapter (06):** **cambia** la interfaz. Decorator la mantiene.
- **Composite (08):** un compuesto tiene **muchos** hijos. Un decorador envuelve **uno** solo.
