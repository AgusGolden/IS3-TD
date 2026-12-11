# Ejercicio de motivación (inventado): turnos de una clínica

Una clínica quiere un sistema para gestionar los turnos de sus consultorios. Lo usan tres perfiles:

- **Recepcionista:** asigna y cancela turnos.
- **Médico:** atiende *sus* turnos y consulta *su* agenda.
- **Administrador:** puede hacer todo lo que hace recepción.

Requerimientos:

1. Para operar hay que **iniciar sesión** con usuario y contraseña. La contraseña no se guarda en texto plano.
2. En la aplicación puede haber **una sola sesión activa a la vez**. Si alguien intenta ingresar con otra sesión abierta, se rechaza.
3. Cualquier capa del sistema tiene que poder saber **quién está logueado** sin que la UI se lo pase como parámetro a cada método.
4. Todo lo que pasa (ingresos, egresos, turnos, accesos denegados, intentos fallidos) se registra en una **bitácora única**, con **numeración correlativa sin huecos ni repetidos**, aunque varios hilos registren al mismo tiempo.
5. La duración de los turnos, el horario de la clínica y la cantidad máxima de intentos de login se leen de la **configuración** de la aplicación. Se cargan **una sola vez** y se validan al arrancar.
6. Después de la cantidad máxima de intentos fallidos, el usuario queda **bloqueado**.
7. Un turno no puede superponerse con otro del mismo médico, ni quedar fuera del horario de atención.

**Se pide:**

1. ¿Qué categoría de problema es?
2. ¿Qué patrón conviene? ¿Dónde se aplica y dónde *no* conviene aplicarlo?
3. Diagrama de clases.
4. Implementación en capas (UI, BLL, DAL, Services, Domain), con casos de prueba que demuestren:
   - que hay una única instancia, aunque la pidan muchos hilos a la vez;
   - cada regla de negocio.
