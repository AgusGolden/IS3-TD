# Factory Method: importador de extractos bancarios

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: un estudio contable importa extractos de varias entidades, cada una con su formato, y los consolida.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Creacional.** El proceso es siempre el mismo. Lo que cambia es *qué objeto* (qué lector de archivo) hay que crear para cada entidad.

**2) ¿Qué patrón conviene?**
**Factory Method.** Define una interfaz para crear un objeto, pero deja que **las subclases decidan qué clase instanciar**.

Las pistas del enunciado:
- "**El proceso de importación es el mismo** para todas": va **una sola vez** en la clase base (el *Creator*).
- "**cada entidad, su propio formato**": la única pieza que varía es el lector, así que se crea en un método que las subclases redefinen.
- "**se van a sumar entidades** sin tocar el proceso": entidad nueva = subclase nueva (principio abierto/cerrado).

**¿Quién decide qué objeto se crea?** La **subclase**: `ImportadorBancoAndino.CrearLector()` devuelve un `LectorAnchoFijo`. El `Importar()` de la base trabaja contra `ILectorExtracto` y nunca sabe cuál le tocó.

**¿En qué se diferencia de una "factory simple" con un `switch`?**
- **Con un `switch`,** una clase central decide según un parámetro, y cada entidad nueva obliga a modificarla.
- **Con Factory Method,** la decisión se *hereda*: cada creador concreto sabe qué lector crear **y cómo configurarlo**. El Banco del Sur y la Cooperativa usan el mismo `LectorCsv`, pero con separador, formato de fecha y cultura distintos.

**¿En qué se diferencia de Template Method?** Tienen la misma forma (un algoritmo en la base y un método que redefinen las subclases). Pero en Factory Method ese método **crea un objeto**: es la versión creacional de la misma idea.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `ImportadorExtractos/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class ImportadorExtracto {
        <<abstract>>
        +Banco : string*
        #CrearLector() ILectorExtracto*
        +Importar(contenido, hoy) ResultadoImportacion
    }
    class ImportadorBancoDelSur {
        #CrearLector() ILectorExtracto
    }
    class ImportadorBancoAndino {
        #CrearLector() ILectorExtracto
    }
    class ImportadorBilleteraPampa {
        #CrearLector() ILectorExtracto
    }
    class ImportadorCooperativaLitoral {
        #CrearLector() ILectorExtracto
    }
    class ILectorExtracto {
        <<interface>>
        +Formato : string
        +Leer(banco, contenido) IEnumerable~RegistroLeido~
    }
    class LectorCsv {
        -separador
        -formatoFecha
        -cultura
        -tieneEncabezado
    }
    class LectorAnchoFijo
    class LectorClaveValor
    class MovimientoDAL {
        +Existe(banco, referencia) bool
        +Insertar(Movimiento)
    }
    class Movimiento {
        +Banco
        +Fecha
        +Descripcion
        +Importe
        +Referencia
    }
    class ResultadoImportacion {
        +Importados
        +Duplicados
        +Errores
        +NetoImportado
    }

    ImportadorExtracto <|-- ImportadorBancoDelSur
    ImportadorExtracto <|-- ImportadorBancoAndino
    ImportadorExtracto <|-- ImportadorBilleteraPampa
    ImportadorExtracto <|-- ImportadorCooperativaLitoral
    ImportadorExtracto ..> ILectorExtracto : usa
    ImportadorExtracto --> MovimientoDAL
    ImportadorExtracto ..> ResultadoImportacion : devuelve
    ILectorExtracto <|.. LectorCsv
    ILectorExtracto <|.. LectorAnchoFijo
    ILectorExtracto <|.. LectorClaveValor
    ImportadorBancoDelSur ..> LectorCsv : crea
    ImportadorCooperativaLitoral ..> LectorCsv : crea
    ImportadorBancoAndino ..> LectorAnchoFijo : crea
    ImportadorBilleteraPampa ..> LectorClaveValor : crea
    ILectorExtracto ..> Movimiento : produce
```

| Participante GoF | En el ejercicio |
|---|---|
| Creator | `ImportadorExtracto`: el proceso completo y el método abstracto `CrearLector()`. |
| ConcreteCreator | Un importador por entidad. |
| Product | `ILectorExtracto`. |
| ConcreteProduct | `LectorCsv`, `LectorAnchoFijo` y `LectorClaveValor`. |

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Movimiento` (rechaza importe cero y referencia vacía), `RegistroLeido` y `ResultadoImportacion`. |
| `Services` | Los **lectores**: interpretar CSV, ancho fijo o clave=valor es un problema técnico de formato, no una regla del negocio. |
| `DAL` | `MovimientoDAL` en memoria, con la clave única (entidad, referencia). |
| `BLL` | Los **importadores** (Creator y ConcreteCreators). Aplican las reglas de negocio: fecha futura, duplicados y resumen. También `MovimientoBLL`, para el consolidado. |
| `UI` | Un archivo de ejemplo por entidad, cada uno con líneas buenas y malas. |

**El lector no valida reglas de negocio.** Solo dice "esta línea es un movimiento" o "esta línea está mal formada". Que la fecha no sea futura o que no esté duplicado lo decide la BLL, así la regla está escrita una sola vez para todas las entidades.

## Casos de prueba

Se abre `ImportadorExtractos\ImportadorExtractos.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

La fecha de "hoy" está fija en el 07/12/2026, así la salida es siempre la misma.

```
> Cada importador crea su propio lector (Factory Method)
  Banco del Sur [CSV (';', dd/MM/yyyy)]
    importados: 3, duplicados: 0, con error: 2, neto: $ 1.147.279,45
      ! línea 5: fecha futura (31/12/2026)
      ! línea 6: importe inválido '-'
  Banco Andino [Ancho fijo (yyyyMMdd|D/C|centavos|ref)]
    importados: 2, duplicados: 0, con error: 3, neto: $ 437.500,00
      ! línea 3: tipo 'X' desconocido (D = débito, C = crédito)
      ! línea 4: El importe no puede ser cero.
      ! línea 5: registro de 6 caracteres (mínimo 31)
  Billetera Pampa [Bloques clave=valor (ISO)]
    importados: 2, duplicados: 0, con error: 1, neto: -$ 6.750,75
      ! línea 11: falta la clave 'detalle'
  Cooperativa Litoral [CSV (',', yyyy-MM-dd)]
    importados: 2, duplicados: 0, con error: 0, neto: -$ 3.799,50

> Se vuelve a importar el mismo archivo del Banco del Sur
    importados: 0, duplicados: 3, con error: 2, neto: $ 0,00

> Movimientos consolidados (un solo formato, vengan de donde vengan)
  01/12  Banco Andino        TRANSFERENCIA RECIBIDA         $ 450.000,00  AND0000001
  01/12  Banco del Sur       Sueldo noviembre             $ 1.250.000,00  SUR-1001
  ...
  Saldo neto                                           $ 1.574.229,20
```

**Verificación del saldo:** 1.147.279,45 + 437.500 − 6.750,75 − 3.799,50 = **1.574.229,20**.
