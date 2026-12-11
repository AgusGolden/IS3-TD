# Adapter: pasarelas de pago

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: un e-commerce cobra con tres proveedores, y cada uno tiene una librería distinta que no se puede modificar.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Estructural.** Las tres librerías ya existen y funcionan. El problema es que sus **interfaces no encajan** con la que espera el sistema.

**2) ¿Qué patrón conviene?**
**Adapter.** Convierte la interfaz de una clase en otra interfaz que el cliente espera, así trabajan juntas clases que de otro modo no podrían.

Las pistas del enunciado:
- "**no se puede modificar**": no se les puede agregar una interfaz común a las librerías; hay que envolverlas.
- "La lógica de cobro **no debe depender de ningún proveedor**": la BLL habla solo con `IPasarelaPago` (el *Target*).
- "**vocabulario propio**" para los rechazos: cada adapter **traduce**. No solo convierte unidades (centavos, `double`, XML), también convierte errores: códigos, *reason codes* y excepciones pasan a ser un `MotivoRechazo`.
- "**un cuarto proveedor**": es un adapter más, y la BLL no se toca.

**Las dos variantes, una de cada una:**

| Variante | Cómo | En el ejercicio |
|---|---|---|
| **Adapter de objeto** | **Contiene** al adaptado (composición) y le delega. | `PagosYaAdapter` y `CuyoPayAdapter` |
| **Adapter de clase** | **Hereda** del adaptado e implementa el target. | `BancoSurAdapter : BancoSurGateway, IPasarelaPago` |

**El adapter de objeto es el preferido:**
- puede adaptar cualquier subclase del adaptado;
- no expone los métodos del adaptado. El adapter de clase, en cambio, deja visible `Procesar(xml)` a quien lo use como `BancoSurAdapter`.

En C#, el de clase solo es posible si el target es una **interfaz** y el adaptado **no es `sealed`**.

**¿Por qué no Facade?** Facade *simplifica* un subsistema con una interfaz nueva. Adapter *hace compatible* algo existente con una interfaz que **ya está definida** (`IPasarelaPago`).

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `PasarelasPago/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class CobroBLL {
        <<Client>>
        -pasarelas : IReadOnlyList~IPasarelaPago~
        +Cobrar(SolicitudCobro) Cobro
        +Historial()
    }
    class IPasarelaPago {
        <<interface>>
        +Nombre : string
        +MaximoCuotas : int
        +Cobrar(SolicitudCobro) ResultadoCobro
    }
    class PagosYaAdapter {
        -cliente : PagosYaClient
    }
    class CuyoPayAdapter {
        -legacy : CuyoPayLegacy
        -nroComercio : string
    }
    class BancoSurAdapter
    class PagosYaClient {
        <<Adaptee>>
        +Charge(PagosYaRequest) PagosYaResponse
    }
    class CuyoPayLegacy {
        <<Adaptee>>
        +Autorizar(comercio, double, cuotas, tarjeta, out auth) int
    }
    class BancoSurGateway {
        <<Adaptee>>
        +Procesar(xml) string
    }
    class ResultadoCobro {
        +Aprobado
        +Autorizacion
        +Motivo : MotivoRechazo
        +ConvieneReintentarEnOtra : bool
    }
    CobroBLL --> IPasarelaPago
    IPasarelaPago <|.. PagosYaAdapter
    IPasarelaPago <|.. CuyoPayAdapter
    IPasarelaPago <|.. BancoSurAdapter
    PagosYaAdapter o-- PagosYaClient : delega
    CuyoPayAdapter o-- CuyoPayLegacy : delega
    BancoSurGateway <|-- BancoSurAdapter : hereda
    IPasarelaPago ..> ResultadoCobro
```

**Qué traduce cada adapter:**

| | PagosYa | CuyoPay | BancoSur |
|---|---|---|---|
| Importe | pesos → **centavos** `long` | `decimal` → **`double`** | `decimal` → texto `0.00` en XML |
| Respuesta | `Status` + `TransactionId` | código `int` + parámetro `out` | XML `<estado>` / `<auth>` |
| Rechazos | `ReasonCode` en inglés | `51`, `54`, `14`, `12`, `91` | `R-FON`, `R-VEN`, `R-TAR`, `E-CUO` |
| Servicio caído | `WebException` | código `91` | `TimeoutException` |

**¿Y la pérdida de precisión del `double` de CuyoPay?** El Domain garantiza que el importe tiene como máximo 2 decimales, y el adapter es el único que hace la conversión. Si mañana CuyoPay redondeara mal, el problema queda **en un solo lugar**.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `SolicitudCobro` (valida importe, decimales y cuotas), `ResultadoCobro`, `MotivoRechazo` y `Cobro` (con sus intentos). |
| `Services` | Dos carpetas. **`Externos`** simula las tres librerías de terceros, que en la realidad serían DLLs o paquetes NuGet. **`Pagos`** tiene el target `IPasarelaPago` y los tres adapters. Integrar servicios externos es responsabilidad de Services. |
| `DAL` | `CobroDAL`: cobros con sus intentos, en memoria. |
| `BLL` | `CobroBLL` (el *Client*): prioridad, cuotas y cuándo reintentar. Solo conoce `IPasarelaPago`. |
| `UI` | La raíz de composición: el único lugar que instancia los SDKs y sus adapters. |

## Casos de prueba

Se abre `PasarelasPago\PasarelasPago.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Cobros
  Compra simple, 1 cuota
      PagosYa   APROBADO  autorización PY-7001
  18 cuotas: solo BancoSur llega
      BancoSur  APROBADO  autorización BS00091
  PagosYa caído: pasa a CuyoPay
      PagosYa   rechazado ServicioNoDisponible (PagosYa: 503 Service Unavailable)
      CuyoPay   APROBADO  autorización CP-000301
  PagosYa caído y 9 cuotas: CuyoPay no las admite, va a BancoSur
      PagosYa   rechazado ServicioNoDisponible (PagosYa: 503 Service Unavailable)
      BancoSur  APROBADO  autorización BS00091
  Sin fondos: se rechaza y NO se reintenta
      PagosYa   rechazado FondosInsuficientes (insufficient_funds)
  Tarjeta vencida con PagosYa caído (rechaza CuyoPay)
      PagosYa   rechazado ServicioNoDisponible (PagosYa: 503 Service Unavailable)
      CuyoPay   rechazado TarjetaVencida (código 54)
  Todas las pasarelas caídas
      PagosYa   rechazado ServicioNoDisponible (PagosYa: 503 Service Unavailable)
      CuyoPay   rechazado ServicioNoDisponible (código 91)
      BancoSur  rechazado ServicioNoDisponible (BancoSur: el gateway no respondió en 30 s.)
  24 cuotas: ninguna pasarela las admite
      -         rechazado CuotasNoAdmitidas (ninguna pasarela admite 24 cuotas)
  Importe con 3 decimales
      no se envía a ninguna pasarela: El importe admite hasta 2 decimales.
```

**Lo importante:** los tres proveedores dicen "tarjeta vencida", "sin fondos" o "caído" de formas distintas, pero `CobroBLL` recibe siempre el mismo `MotivoRechazo`.
