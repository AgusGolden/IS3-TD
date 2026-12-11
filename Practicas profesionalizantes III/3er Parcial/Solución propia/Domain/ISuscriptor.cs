namespace Domain;

// Observer: contrato que implementa cada suscriptor de la batería.
public interface ISuscriptor
{
    void Actualizar(EstadoBateria estado);
}
