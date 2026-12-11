# Ejercicio de motivación (inventado): inscripción a materias

La facultad tiene varios sistemas, que creció de a uno por área:

- **Legajos:** si el alumno existe y es regular.
- **Tesorería:** cuotas impagas. Se tolera hasta una.
- **Plan de estudios:** las correlativas de cada materia.
- **Horarios:** con qué comisiones ya está inscripto el alumno y si se superponen.
- **Cupos:** cuántos lugares libres tiene cada comisión.
- **Registro:** el alta y la baja de inscripciones, con un comprobante numerado.
- **Correo:** el aviso al alumno.

Hoy, para inscribir a un alumno, la pantalla de autogestión llama a cada sistema por su cuenta, en un orden que **solo conoce el que la programó**. Hay errores frecuentes:
- se reserva el cupo antes de validar la deuda;
- se informa un problema por vez, y el alumno tiene que reintentar cinco veces;
- si un alumno pide tres comisiones y la tercera falla, las dos primeras quedan tomadas.

Además, el área de Bedelía quiere hacer **la misma inscripción desde otra pantalla** y no quiere repetir toda esa coordinación.

Requerimientos:

1. Ofrecer una **operación simple**: "inscribir al legajo X en estas comisiones" y "dar de baja al legajo X de esta comisión".
2. Antes de tocar nada, validar **todo** e informar **todos** los motivos de rechazo juntos:
   - que el alumno sea regular;
   - la deuda;
   - las correlativas;
   - el cupo;
   - que no esté ya inscripto en la misma materia;
   - que no haya superposición, ni con lo que ya tiene ni entre las comisiones que pide juntas.
3. La inscripción a varias comisiones es **todo o nada**.
4. Al confirmar: reservar los cupos, registrar con comprobante y avisar por mail. La baja libera el cupo.
5. **Los sistemas de cada área siguen existiendo:** Tesorería, por ejemplo, los sigue usando directamente para otras cosas.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Reemplaza a los subsistemas?
3. Diagrama de clases.
4. Implementación en capas, con casos de prueba de cada regla.
