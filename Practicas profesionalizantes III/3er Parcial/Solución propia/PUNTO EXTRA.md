# Punto extra (solo diseño): EjecutarVideojuego()

Patrón: **State**. El comportamiento de `EjecutarVideojuego()` depende del estado de la batería (Conectada / Desconectada), así que se evita el `if (conectado)` y se delega en un objeto de estado.

- `IEstadoBateria` con `EjecutarVideojuego()`.
- `EstadoConectada`: ejecuta el videojuego.
- `EstadoDesconectada`: no lo ejecuta (informa que requiere conexión a la tensión).
- `Bateria` guarda `IEstadoBateria _estado`; el setter de `Conectado` cambia `_estado` (`new EstadoConectada()` / `new EstadoDesconectada()`), notifica a los suscriptores y `EjecutarVideojuego()` hace `_estado.EjecutarVideojuego()`.
- Para agregar un estado nuevo (p. ej. "Batería baja") se crea otra clase, sin tocar las existentes (Open/Closed).
