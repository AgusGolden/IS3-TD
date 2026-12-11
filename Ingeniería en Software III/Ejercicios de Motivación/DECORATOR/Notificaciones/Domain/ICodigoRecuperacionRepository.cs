namespace Domain
{
    public interface ICodigoRecuperacionRepository
    {
        /// <summary>Guarda el código; si el email ya tenía uno, lo reemplaza.</summary>
        void Guardar(CodigoRecuperacion codigo);

        /// <summary>Devuelve el código pendiente del email, o null si no tiene.</summary>
        CodigoRecuperacion Obtener(string email);

        void Eliminar(string email);
    }
}
