namespace Services.Seguridad
{
    public interface IEncriptador
    {
        string Encriptar(string textoPlano);
        string Desencriptar(string textoEncriptado);
    }
}
