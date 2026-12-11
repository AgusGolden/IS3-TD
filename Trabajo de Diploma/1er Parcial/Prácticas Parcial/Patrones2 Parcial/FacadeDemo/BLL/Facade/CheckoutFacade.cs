using BE.Models;
namespace BLL.Facade;
public class CheckoutFacade
{
    private readonly Inventario _i=new(); private readonly Pagos _p=new(); private readonly Envio _e=new();
    public bool Comprar(Orden o){ if(!_i.Reservar(o.Sku,o.Cant)) return false; if(!_p.Cobrar(o)) return false; _e.Despachar(o); return true; }
}