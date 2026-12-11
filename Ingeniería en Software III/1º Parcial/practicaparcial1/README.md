# Practica Parcial 1 - Boletos

Solucion de consola en C# / .NET Framework 4.7.2 que calcula el costo de un boleto y su fecha de regreso. Esta organizada en cuatro proyectos: UI, BLL, DAL y DOMAIN.

## Como cumple cada punto de la consigna

| Punto | Como se resuelve |
|---|---|
| 1. Componentes UI, BLL, DAL y DomainModel (25) | Un proyecto por capa, con dependencias en un solo sentido (ver abajo). |
| 2. Costo y fecha de regreso de un Turista y un Ejecutivo, con datos ingresados (25) | Al iniciar, la UI pide los datos de un boleto de cada tipo y muestra su costo en $ y su fecha de regreso. |
| 3. Repository + Factory para persistir en cualquier backend (30) | `IBoletoRepository` con dos implementaciones (memoria y archivo de texto). `BoletoRepositoryFactory` elige cual usar segun `App.config`. |
| 4. Buenas practicas (20) | Validaciones en el dominio, la UI solo habla con BLL, constantes con nombre, manejo de errores y entradas invalidas. |

## Estructura

- **DOMAIN**: `Boleto` (abstracta), `Turista`, `Ejecutivo`, `Venta`, `TipoBoleto` e `IBoletoRepository`. No referencia a ningun otro proyecto.
- **DAL**: `BoletoRepositoryMemoria`, `BoletoRepositoryArchivo`, `BoletoMapper` y `BoletoRepositoryFactory`. Referencia a DOMAIN.
- **BLL**: `BoletoBLL` (casos de uso) y las clases de Factory Method que crean los boletos. Referencia a DAL y DOMAIN.
- **UI**: consola con carga de datos y menu. Referencia a BLL y DOMAIN, nunca a DAL.

## Dominio

Respeta el diagrama de clases de la consigna:

- `Boleto` es abstracta y expone `Numero`, `FechaSalida`, `TiempoEnDias` y `CostoEmbarque`, mas los metodos `CalcularRegreso()` y `CostoBoleto()` (abstracto).
- El numero se recibe en el constructor y no puede modificarse despues.
- El dominio valida sus propios datos: numero mayor a 0, duracion mayor a 0 y costo de embarque no negativo.
- `Venta` contiene la lista `boletosVendidos` con los metodos `Agregar`, `Buscar`, `Actualizar`, `Eliminar` y `ListarTodos`. Ademas tiene `FechaVenta` y `Total`.

### Calculo del precio

```
CostoBoleto = 9950 (costo base) + CostoEmbarque + adicional por categoria
```

El adicional es $8400 para Turista y $9800 para Ejecutivo. La consigna indica que el costo de embarque "se debe tener en cuenta para determinar el valor del boleto", por eso se suma al costo base.

## Patrones utilizados

- **Repository**: `IBoletoRepository` (en DOMAIN) define las operaciones. `BoletoRepositoryMemoria` y `BoletoRepositoryArchivo` (en DAL) las implementan.
- **Factory (repositorio)**: `BoletoRepositoryFactory` lee la clave `TipoRepositorio` de `App.config` y construye la implementacion correspondiente. BLL y UI no conocen las clases concretas. Crea una unica instancia y la reutiliza durante toda la ejecucion.
- **Factory Method (boletos)**: `CreadorBoleto` declara el metodo de creacion, y `CreadorBoletoTurista` y `CreadorBoletoEjecutivo` construyen cada tipo. `CreadorBoletoFactory` elige el creador a partir de `TipoBoleto`.
- **Mapper**: `BoletoMapper` convierte un boleto a una linea de texto y viceversa, para el repositorio en archivo.

## Persistencia

Se configura en `UI/App.config`:

```xml
<add key="TipoRepositorio" value="Archivo" />   <!-- Memoria o Archivo -->
<add key="RutaArchivoBoletos" value="boletos.txt" />
```

- **Archivo** (valor por defecto): guarda los boletos en `boletos.txt`, junto al ejecutable. Los datos se conservan entre ejecuciones. Formato de cada linea: `Tipo;Numero;FechaSalida;TiempoEnDias;CostoEmbarque`.
- **Memoria**: los boletos se pierden al cerrar el programa.

Si el valor no es valido, el programa informa el error de configuracion y termina.

## Venta y Repository

`BoletoBLL` mantiene sincronizadas las dos colecciones:

- `Venta` representa la venta en curso: los boletos vendidos en esta ejecucion y su total.
- El repositorio guarda todos los boletos, incluidos los de ejecuciones anteriores si se usa el backend en archivo.

Al vender, actualizar o anular un boleto, `BoletoBLL` aplica el cambio en el repositorio y en la venta.

## Flujo de la UI

1. Pide los datos de un boleto **Turista** y de uno **Ejecutivo**: numero, fecha de salida (`dd/MM/yyyy`), duracion en dias y costo de embarque.
2. Muestra ambos boletos con su **costo en $** y su **fecha de regreso**.
3. Ofrece un menu: vender otro boleto, listar los boletos guardados (todos o por tipo), buscar, actualizar, anular, ver la venta actual y finalizar.
4. Al finalizar muestra el resumen de la venta con su total.

Las entradas invalidas se vuelven a pedir. Si el numero de boleto ya existe, se informa y se pide otro.

## Como abrir

Abrir `practicaparcial1.sln` con Visual Studio y compilar la solucion. El proyecto de inicio es `UI`.
