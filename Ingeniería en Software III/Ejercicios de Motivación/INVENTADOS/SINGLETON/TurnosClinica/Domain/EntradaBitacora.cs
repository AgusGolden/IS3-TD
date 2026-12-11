using System;

namespace Domain
{
    public class EntradaBitacora
    {
        public EntradaBitacora(long numero, DateTime fecha, string usuario, string mensaje)
        {
            Numero = numero;
            Fecha = fecha;
            Usuario = usuario;
            Mensaje = mensaje;
        }

        public long Numero { get; }
        public DateTime Fecha { get; }
        public string Usuario { get; }
        public string Mensaje { get; }

        public override string ToString() => $"#{Numero:000} {Fecha:HH:mm:ss} [{Usuario}] {Mensaje}";
    }
}
