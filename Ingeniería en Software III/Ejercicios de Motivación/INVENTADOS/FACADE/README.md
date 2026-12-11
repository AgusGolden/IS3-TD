# Facade: inscripción a materias

**Enunciado:** [`ENUNCIADO.md`](ENUNCIADO.md). Ejercicio inventado: inscribir a un alumno requiere coordinar seis subsistemas de distintas áreas de la facultad.

## Respuestas

**1) ¿Qué categoría de problema es?**
**Estructural.** El problema es cómo **organizar el acceso** a un conjunto de subsistemas que ya existen, para que el cliente no tenga que conocerlos a todos ni el orden en que se usan.

**2) ¿Qué patrón conviene?**
**Facade.** Provee una **interfaz unificada y simple** a un conjunto de interfaces de un subsistema. Define una interfaz de más alto nivel que lo hace más fácil de usar.

Las pistas del enunciado:
- "un orden que **solo conoce el que la programó**": la coordinación tiene que estar **en un solo lugar**.
- "**la misma inscripción desde otra pantalla**": la autogestión y Bedelía comparten la fachada, y no se repite la orquestación.
- "una **operación simple**": `Inscribir(legajo, comisiones...)` y `DarDeBaja(legajo, comision)`.

**¿Reemplaza a los subsistemas?** **No.** La fachada **no los oculta ni los encapsula**: siguen siendo públicos, y Tesorería puede usar `TesoreriaBLL` directamente. La fachada es un **atajo** para el caso de uso común, no una capa obligatoria. Tampoco agrega reglas propias: solo **coordina** las de cada subsistema.

**¿En qué se diferencia de Mediator?**
- **En Facade**, los subsistemas **no conocen** a la fachada, y la comunicación va en un solo sentido (de la fachada a los subsistemas).
- **En Mediator**, los colegas **sí conocen** al mediador y le avisan de sus eventos: la comunicación es en los dos sentidos.

**3) Diagrama de clases:** abajo.

**4) Implementación:** en `InscripcionMaterias/`.

## Diagrama de clases

```mermaid
classDiagram
    direction LR
    class UI {
        <<Client>>
    }
    class InscripcionFacade {
        <<Facade>>
        +Inscribir(legajo, comisiones...) ResultadoInscripcion
        +DarDeBaja(legajo, comision) ResultadoInscripcion
        +Oferta() IReadOnlyList~Comision~
    }
    class LegajoBLL {
        +Obtener(legajo) Alumno
        +ValidarRegular(Alumno) string
    }
    class TesoreriaBLL {
        +ValidarDeuda(legajo) string
    }
    class CorrelatividadBLL {
        +ValidarCorrelativas(Alumno, Materia) string
    }
    class HorarioBLL {
        +ValidarSuperposicion(legajo, comisiones)
        +ValidarMateriaRepetida(legajo, comisiones)
    }
    class CupoBLL {
        +ValidarCupo(Comision) string
        +Reservar(Comision)
        +Liberar(Comision)
    }
    class RegistroInscripcionBLL {
        +Registrar(legajo, Comision) Inscripcion
        +Eliminar(legajo, comision) bool
    }
    class INotificador {
        <<interface>>
        +Enviar(destinatario, asunto, cuerpo)
    }
    class GeneradorComprobantes {
        +Siguiente() string
    }
    UI --> InscripcionFacade
    InscripcionFacade --> LegajoBLL
    InscripcionFacade --> TesoreriaBLL
    InscripcionFacade --> CorrelatividadBLL
    InscripcionFacade --> HorarioBLL
    InscripcionFacade --> CupoBLL
    InscripcionFacade --> RegistroInscripcionBLL
    InscripcionFacade --> INotificador
    RegistroInscripcionBLL --> GeneradorComprobantes
```

**Qué hace la fachada en `Inscribir`, en orden:**
1. **Datos básicos:** que existan el legajo y cada comisión.
2. **Validaciones de cada subsistema.** Junta **todos** los motivos: regular, deuda, correlativas, cupo, materia repetida y superposición (con lo ya inscripto y entre lo pedido).
3. **Si hubo algún motivo, rechaza sin tocar nada.**
4. **Efectos, todo o nada:** reserva el cupo y registra, comisión por comisión. Si algo falla a mitad de camino (por ejemplo, otro alumno tomó el último lugar entre la validación y la reserva), **deshace** lo ya hecho.
5. **Avisa** al alumno por mail con los comprobantes.

**Sin la fachada,** cada pantalla tendría que repetir esos cinco pasos, en ese orden, con sus siete dependencias.

## Capas

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | `Alumno`, `Materia` (con sus correlativas), `Comision` (cupo, superposición, reservar/liberar), `Inscripcion` y `ResultadoInscripcion`. |
| `DAL` | `AlumnoDAL`, `ComisionDAL`, `InscripcionDAL` y `CuotaDAL`, en memoria. |
| `Services` | `INotificador` (con un notificador de mail simulado que guarda lo enviado) y `GeneradorComprobantes`: servicios técnicos que no son del negocio académico. |
| `BLL` | **`Subsistemas/`**: las seis BLL, una por área, cada una con sus reglas. **`InscripcionFacade`**: la coordinación. |
| `UI` | Solo conoce la fachada. |

## Casos de prueba

Se abre `InscripcionMaterias\InscripcionMaterias.sln` en Visual Studio (2019, 2022 o 2026) y se ejecuta con F5: `UI` ya es el proyecto de inicio.

```
> Inscripciones: la UI solo conoce la fachada
  OK        Valentina se anota en Programación II y Bases de Datos: INS-2027-00001, INS-2027-00002
  RECHAZADO Valentina intenta Análisis II (lunes 19 h: se pisa con PRG2-A):
              - MAT2-A (lunes 19:00-22:00) se superpone con PRG2-A, en la que ya está inscripto
  RECHAZADO Valentina intenta la otra comisión de Programación II:
              - ya está inscripto en Programación II (PRG2-A)
  RECHAZADO Lucas: 3 cuotas impagas y sin Programación I:
              - tiene 3 cuotas impagas (se tolera hasta 1)
              - para Programación II le falta aprobar PRG1
  RECHAZADO Camila: 1 cuota impaga (se tolera), le falta Álgebra para BD:
              - para Bases de Datos le falta aprobar ALG
  OK        Camila corrige el pedido: INS-2027-00003, INS-2027-00004
  RECHAZADO Joaquín: dado de baja como alumno:
              - el legajo 1004 no es alumno regular
  OK        Tomás ocupa el último lugar de BD-A: INS-2027-00005
  RECHAZADO Martina pide Inglés y BD-A (llena): no se anota en NINGUNA:
              - la comisión BD-A no tiene cupo (2/2)
  RECHAZADO Martina: pide dos comisiones que se pisan entre sí:
              - MAT2-A y PRG2-A se superponen entre sí

> Baja y reinscripción: la baja libera el cupo
  RECHAZADO Camila no está en BD-A:
              - el legajo 1003 no está inscripto en BD-A
  OK        Valentina se da de baja de BD-A
  OK        Martina reintenta BD-A: INS-2027-00006
```

Al final se listan la oferta (ocupados/cupo) y los mails que dejó el notificador simulado.

**Lucas muestra que se informan todos los motivos juntos:** la deuda y la correlativa salen en una sola respuesta.
