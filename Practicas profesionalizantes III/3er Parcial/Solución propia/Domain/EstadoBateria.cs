namespace Domain;

// Instantánea inmutable del estado (es lo que se muestra y se serializa).
public record EstadoBateria(DateTime Fecha, bool Conectado, int Carga, int TiempoCarga, int TiempoUso);
