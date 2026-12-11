# Flyweight: venta de entradas de un estadio

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: 24.100 butacas en memoria que comparten los datos de solo 5 sectores.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Estructural.** El problema es cómo **organizar los objetos** para que una cantidad enorme de ellos quepa en memoria.

**2) ¿Qué patrón conviene?**
**Flyweight.** Usa el **compartimiento** para soportar eficientemente una gran cantidad de objetos de grano fino.

Las pistas del enunciado:
- "**24.100 butacas**" pero solo "**cinco sectores**": hay muchísimos objetos y casi todo su estado se repite.
- "recurso **pesado**" por sector: copiarlo 24.100 veces es lo que hizo explotar el prototipo.
- "se quedó **sin memoria**": el patrón se justifica por una necesidad **medible**, no por elegancia.

**Estado intrínseco y extrínseco:**

| | Qué es | Dónde está | En el ejercicio |
|---|---|---|---|
| **Intrínseco** | Lo que **comparten** y no depende del contexto. | En el flyweight (`TipoSector`), una vez por sector. | nombre, precio base, techado, beneficios, plano de visión |
| **Extrínseco** | Lo que **varía** de una butaca a otra o de una operación a otra. | Afuera: en la butaca o como parámetro. | fila, número, vendida; el evento |

La operación del flyweight **recibe el estado extrínseco por parámetro**: `TipoSector.Precio(fila, evento)`.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `EntradasEstadio/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class TipoSector {
        <<Flyweight>>
        +Nombre
        +PrecioBase
        +Techado
        +Beneficios : IReadOnlyList~string~
        -planoVision : byte[]
        +Precio(fila, Evento) decimal
    }
    class SectorFactory {
        <<FlyweightFactory>>
        -pool : Dictionary~string, TipoSector~
        +Obtener(nombre) TipoSector
        +InstanciasCreadas : int
    }
    class Butaca {
        <<Context>>
        +Sector : TipoSector
        +Fila : int
        +Numero : int
        +Vendida : bool
        +Vender()
        +Precio(Evento) decimal
    }
    class Evento {
        +Nombre
        +Multiplicador
    }
    class EstadioBLL {
        +Vender(evento, sector, fila, numero)
        +VenderGeneral(evento, sector, cantidad)
        +Recaudado(evento)
    }
    class SectorDAL {
        +Obtener(nombre) DefinicionSector
        +LeerPlano(nombre) byte[]
    }
    SectorFactory o-- "5" TipoSector : comparte
    SectorFactory ..> SectorDAL : la primera vez
    Butaca "24.100" --> "1" TipoSector
    EstadioBLL --> SectorFactory
    EstadioBLL o-- Butaca
    TipoSector ..> Evento : extrínseco
```

**Decisiones:**
- **`TipoSector` es inmutable y `sealed`.** Lo comparten miles de butacas: si alguien pudiera cambiarle el precio, lo cambiaría para todas. Los beneficios son `IReadOnlyList`, y el plano se copia al construir y no se expone.
- **La factory es la única forma de obtener un sector.** La primera vez lee la definición y el plano de la DAL; después devuelve **la misma instancia**. Está protegida con `lock`, por si la consultan varios hilos.
- **La butaca no es un flyweight, es el contexto:** guarda su estado extrínseco (fila, número, vendida) y **una referencia** al sector. Pesa unos pocos bytes en vez de más de 2 KB.
- **El evento es estado extrínseco de la operación,** no de la butaca: la misma butaca cuesta distinto en una fecha de liga y en un clásico.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `TipoSector` (flyweight), `Butaca` (contexto), `Evento` y `DefinicionSector`. |
| `DAL` | `SectorDAL` (definiciones y lectura del plano) y `VentaDAL`. |
| `BLL` | `SectorFactory` (el pool) y `EstadioBLL` (armado del estadio, venta numerada y general, recaudación). |
| `UI` | Casos de prueba y la **medición de memoria**. `UI\Comparacion\ButacaSinFlyweight` existe solo para comparar. |

No hay `Services`: no hay nada transversal ni externo.

## Casos de prueba

Se abre `EntradasEstadio\EntradasEstadio.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Se arma el estadio
  Butacas: 24.100
  Pedidos a la factory: 24.100  ->  instancias de TipoSector creadas: 5
  ¿Popular local F1 N1 y Popular local F40 N300 comparten el mismo objeto sector? True

> Memoria: mismo estadio con y sin Flyweight
  Con Flyweight:   2,6 MB   (5 planos de 2.048 bytes)
  Sin Flyweight:  50,3 MB   (24.100 planos, uno por butaca)
  Ahorro: 95 %

> Precio = estado intrínseco (sector) + extrínseco (fila y evento)
  Platea techada     fila  3:  liga   $ 56.250   clásico   $ 84.375
  Platea techada     fila 20:  liga   $ 45.000   clásico   $ 67.500
  Popular local      fila  1:  liga   $ 15.000   clásico   $ 22.500
  Palco VIP          fila  2:  liga  $ 150.000   clásico  $ 225.000

> Venta para el clásico
  OK        Platea techada F3 N10: $ 84.375
  RECHAZADO Platea techada F3 N10 otra vez: La butaca Platea techada F3 N10 ya está vendida.
  OK        Palco VIP F2 N1: $ 225.000
  RECHAZADO Platea descubierta F99 N1 (no existe): No existe la butaca Platea descubierta F99 N1.
  OK        2.000 populares visitantes: $ 39.375.000
  RECHAZADO 2.000 populares visitantes más (quedan 1.000): En Popular visitante quedan 1000 lugares y se piden 2000.
```

**Sobre la medición:** los MB se miden con `GC.GetTotalMemory(true)` y pueden variar un poco entre ejecuciones. La diferencia, en cambio, es siempre de ese orden.

**Verificación de los 2.000 populares visitantes en el clásico:**
- Las 5 primeras filas son 750 lugares a $ 22.500 (12.000 × 1,5 × 1,25) = $ 16.875.000.
- Los otros 1.250 lugares van a $ 18.000 = $ 22.500.000.
- Total: **$ 39.375.000**.
