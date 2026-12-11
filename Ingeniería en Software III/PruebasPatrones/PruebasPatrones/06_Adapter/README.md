# 06 · Adapter (Estructural)

> **En una frase:** un "traductor" que hace que una clase con una **interfaz incompatible** se pueda usar como si tuviera la interfaz que tu sistema espera.

> Los nombres reales llevan el prefijo `P06_Adapter_`. Acá se abrevian.

---

## 1. ¿Qué problema resuelve?

Tu sistema trabaja con una interfaz propia, pero tenés que usar una **librería externa o un sistema viejo** que no podés modificar y que tiene otros nombres, otros parámetros u otras unidades.

- **Sin el patrón:** la BLL llama directo a la librería externa: convierte a centavos, interpreta el `"OK_200"`… Si cambia el proveedor, hay que reescribir la BLL.
- **Con el patrón:** la BLL usa **tu** interfaz `IPasarelaPago.Pagar(cliente, montoArs)`. Un adaptador traduce esa llamada al formato de la API externa.

## 2. El ejemplo de este proyecto

Hay que cobrar un servicio. El sistema espera `bool Pagar(string cliente, decimal montoArs)`, pero la API de pagos externa ofrece `string EjecutarTransaccionEnCentavos(long centavos, string titular)` y responde `"OK_200"`.

El adaptador:
- convierte los **pesos en centavos**;
- **reordena** los parámetros;
- traduce la respuesta `"OK_200"` en `true`/`false`.

## 3. Las piezas

| Rol del patrón | Clase del ejemplo | Capa |
|---|---|---|
| **Target** (la interfaz que espera tu sistema) | `IPasarelaPago` | Services |
| **Adaptee** (lo externo/incompatible) | `ApiPagoExterno` | Services |
| **Adapter** | `PagoExternoAdapter`: implementa `IPasarelaPago` y adentro usa `ApiPagoExterno` | Services |
| **Client** | `CobroBLL`: solo conoce `IPasarelaPago` | BLL |

Va en **Services** porque es integración con algo externo, es decir, infraestructura y no reglas de negocio.

## 4. Cómo funciona paso a paso

```csharp
public class PagoExternoAdapter : IPasarelaPago          // ① "tiene la forma" que espera el sistema
{
    private readonly ApiPagoExterno _api;                 // ② envuelve al objeto incompatible
    public PagoExternoAdapter(ApiPagoExterno api) { _api = api; }

    public bool Pagar(string cliente, decimal montoArs)
    {
        long centavos = (long)Math.Round(montoArs * 100);            // ③ traduce unidades
        string r = _api.EjecutarTransaccionEnCentavos(centavos, cliente);  // ④ llama con SU firma
        return r == "OK_200";                                         // ⑤ traduce la respuesta
    }
}
```

UI: `new CobroBLL(new PagoExternoAdapter(new ApiPagoExterno()))`. La BLL nunca se entera de que existe la API externa.

## 5. Lo que vas a ver (opción 6)

```text
[API Externa] Cobrando 450050 centavos a 'María Gómez'...     <- $4500,50 traducido a centavos
[BLL] Cobro confirmado.                                         <- "OK_200" traducido a true
```

## 6. Cómo reconocerlo en un enunciado

- "integrar una **librería externa / sistema legacy / API de un tercero**"
- "la interfaz **no es compatible** con la nuestra", "**no podemos modificar** su código"
- "en el futuro podríamos **cambiar de proveedor**"

## 7. Receta para un ejercicio nuevo

1. Definí **tu** interfaz (Target), con los nombres y tipos que le convienen a tu sistema.
2. Creá una clase `XxxAdapter : TuInterfaz` que reciba el objeto externo por constructor.
3. En cada método, traducí parámetros → llamá al externo → traducí la respuesta.
4. La BLL recibe la interfaz por constructor. Para cambiar de proveedor, escribís **otro adapter** y la BLL no cambia.

```csharp
public interface IServicioClima { double TemperaturaCelsius(string ciudad); }

public class OpenWeatherAdapter : IServicioClima
{
    private readonly OpenWeatherClient _cliente;
    public OpenWeatherAdapter(OpenWeatherClient c) { _cliente = c; }
    public double TemperaturaCelsius(string ciudad)
    {
        double kelvin = _cliente.GetTemp(ciudad.ToUpper());   // API externa: mayúsculas y Kelvin
        return kelvin - 273.15;
    }
}
```

## 8. A tener en cuenta

- El adapter **no agrega funcionalidad**: solo traduce. Si empieza a tener reglas de negocio, esas reglas van en otro lado.
- Las validaciones de entrada (monto positivo, cliente no vacío) conviene hacerlas en el adapter, antes de llamar al externo.
- Puede haber **varios adapters** de la misma interfaz, uno por proveedor.

## 9. No confundir con

- **Decorator (09):** mantiene **la misma** interfaz y **suma** comportamiento. Adapter **cambia** la interfaz.
- **Proxy (12):** mantiene **la misma** interfaz y **controla el acceso**.
- **Facade (10):** simplifica **varios** subsistemas detrás de una interfaz nueva. Adapter adapta **uno** a una interfaz que ya existe.
