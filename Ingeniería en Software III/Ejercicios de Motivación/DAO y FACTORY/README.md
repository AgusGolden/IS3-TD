# DAO + Factory: exchange de criptomonedas

**Enunciado:** `Ejercicio de motivacion 16-05.pdf`. Hay dos tipos de cuenta:
- **cajas de ahorro en $**, identificadas por CBU y CUIT;
- **wallets BTC**, identificadas por una dirección.

Las operaciones son depósitos, transferencias y conversiones ($ ↔ BTC). Todo se persiste con **DAO + Factory**, en 4 capas.

## 1) Domain Model

```mermaid
classDiagram
    class Cuenta {
        <<abstract>>
        +Id : Guid
        +Saldo : decimal (private set)
        +Moneda : Moneda*
        +Identificador : string*
        +TipoCuenta : string*
        +Acreditar(monto)
        +Debitar(monto)
    }
    class CajaAhorro {
        +Cbu : string
        +Cuit : string
    }
    class WalletBtc {
        +Direccion : string
    }
    class Operacion {
        <<abstract>>
        +Id : Guid
        +Fecha : DateTime
        +Tipo : string*
        +Involucra(identificador) bool*
    }
    class Deposito {
        +CuentaDestino
        +Monto
        +Moneda
    }
    class Transferencia {
        +CuentaOrigen
        +CuentaDestino
        +Monto
        +Moneda
    }
    class Conversion {
        +CuentaOrigen
        +MontoDebitado
        +MonedaOrigen
        +CuentaDestino
        +MontoAcreditado
        +MonedaDestino
        +PrecioBtcEnPesos
    }
    class Moneda {
        <<enumeration>>
        ARS (2 decimales)
        BTC (8 decimales)
    }
    Cuenta <|-- CajaAhorro
    Cuenta <|-- WalletBtc
    Cuenta --> Moneda
    Operacion <|-- Deposito
    Operacion <|-- Transferencia
    Operacion <|-- Conversion
```

**Decisiones del modelo:**
- **El saldo solo cambia con `Acreditar` y `Debitar`.** Ambos validan que el monto sea positivo, que respete la precisión de la moneda (centavos o satoshis) y que haya saldo suficiente.
- **`CajaAhorro` normaliza CBU y CUIT.** Acepta guiones y espacios, guarda solo los dígitos y valida el largo (22 y 11).
- **Las operaciones guardan los identificadores de las cuentas**, no los objetos, como lo haría una tabla. La conversión guarda además la **cotización usada**, para poder auditarla.

## 2) DAO + Factory

- **DAO:** `ICuentaDao` e `IOperacionDao` encapsulan *cómo* y *dónde* se guarda cada entidad. La BLL llama a `Insertar`, `Actualizar` y `ObtenerPorCuenta` sin saber si detrás hay memoria o SQL Server.
- **Factory:** `IDaoFactory` entrega una **familia** de DAOs coherente entre sí; con `MemoriaDaoFactory`, todos comparten el mismo almacén. Estructuralmente es un **Abstract Factory**. `DaoFactoryProvider` elige cuál usar según `App.config`.

```mermaid
classDiagram
    class IDaoFactory {
        <<interface>>
        +CrearCuentaDao() ICuentaDao
        +CrearOperacionDao() IOperacionDao
    }
    class ICuentaDao {
        <<interface>>
        +Insertar(Cuenta)
        +Actualizar(Cuenta)
        +ObtenerPorIdentificador(id) Cuenta
        +ObtenerTodas()
    }
    class IOperacionDao {
        <<interface>>
        +Insertar(Operacion)
        +ObtenerPorCuenta(id)
    }
    class MemoriaDaoFactory
    class CuentaDaoMemoria {
        <<internal>>
    }
    class OperacionDaoMemoria {
        <<internal>>
    }
    class DaoFactoryProvider {
        +Crear(TipoPersistencia)$ IDaoFactory
    }
    class CuentaBLL
    class OperacionBLL

    IDaoFactory <|.. MemoriaDaoFactory
    ICuentaDao <|.. CuentaDaoMemoria
    IOperacionDao <|.. OperacionDaoMemoria
    MemoriaDaoFactory ..> CuentaDaoMemoria : crea
    MemoriaDaoFactory ..> OperacionDaoMemoria : crea
    DaoFactoryProvider ..> MemoriaDaoFactory
    CuentaBLL --> IDaoFactory
    OperacionBLL --> IDaoFactory
```

**Para agregar SQL Server**, solo cambian la DAL y la configuración:
1. Crear `SqlServerDaoFactory`, `CuentaDaoSql` y `OperacionDaoSql` en la DAL.
2. Sumar `SqlServer` a `TipoPersistencia` y su `case` en `DaoFactoryProvider`.
3. Poner `<add key="Persistencia" value="SqlServer" />` en `App.config`.

La BLL, el Domain y la UI no se tocan.

## 3) Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Entidades y sus reglas, más los **contratos** de persistencia (`ICuentaDao`, `IOperacionDao`, `IDaoFactory`). |
| `DAL` | Implementaciones de los DAOs (`internal`: afuera no se ven), la factory concreta y el provider. |
| `BLL` | `CuentaBLL` y `OperacionBLL`, con las reglas de cada operación (ver abajo). |
| `Services` | El servicio de cotización (`ICotizacionService` y `CotizacionFijaService`): un proveedor externo de precios, no una regla de negocio. |
| `UI` | La raíz de composición: lee `App.config`, elige la factory y corre los casos de prueba. |

**Reglas de negocio en `OperacionBLL`:**
- Una **transferencia** solo va entre cuentas de **la misma moneda**, y nunca a la misma cuenta.
- Una **conversión** solo va entre monedas **distintas**. El monto convertido se **trunca** a la precisión de la moneda destino, así el exchange nunca regala fracciones.
- **Primero se valida y después se modifica**: si falta saldo, la operación falla antes de tocar cualquier cuenta.

**Cotización:** `ICotizacionService`. Hoy usa `CotizacionFijaService` (1 BTC = $100.000.000, desde `App.config`). Una implementación real consultaría una API, sin cambiar `OperacionBLL`.

## 4) Casos de prueba

Se abre `ExchangeCripto\ExchangeCripto.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Caja de ahorro en $
  OK        Depósito de $ 1.000.000 en CA1
  OK        Transferencia de $ 250.000 de CA1 a CA2
  OK        Conversión de $ 500.000 de CA1 a Wallet 1

> Wallet BTC
  OK        Depósito de 0,01 BTC en Wallet 1
  OK        Transferencia de 0,005 BTC de Wallet 1 a Wallet 2
  OK        Conversión de 0,002 BTC de Wallet 1 a CA1

> Casos que deben rechazarse
  RECHAZADO Transferir $ de CA2 a una wallet: Una transferencia es entre cuentas de la misma moneda (ARS -> BTC)...
  RECHAZADO Transferir más de lo que hay en CA2: Saldo insuficiente...
  RECHAZADO Depositar BTC con más de 8 decimales: BTC admite hasta 8 decimales.

> Saldos finales
  Caja de ahorro $  011059…234561              $ 450.000,00
  Caja de ahorro $  017009…890125              $ 250.000,00
  Wallet BTC        bc1qxy…hx0wlh            0,00800000 BTC
  Wallet BTC        bc1qar…wf5mdq            0,00500000 BTC
```

**Verificación de las cuentas:**
- **CA1:** 1.000.000 − 250.000 − 500.000 + 200.000 (por 0,002 BTC) = **450.000**.
- **Wallet 1:** 0,005 (por $500.000) + 0,01 − 0,005 − 0,002 = **0,008 BTC**.
