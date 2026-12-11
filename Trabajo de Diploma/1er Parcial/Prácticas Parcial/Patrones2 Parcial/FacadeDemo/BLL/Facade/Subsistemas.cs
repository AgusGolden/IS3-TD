using BE.Models;
namespace BLL.Facade;
public class Inventario{ public bool Reservar(string sku,int cant)=>true; }
public class Pagos{ public bool Cobrar(Orden o)=>true; }
public class Envio{ public void Despachar(Orden o)=>Console.WriteLine($"Enviado a {o.Direccion}"); }