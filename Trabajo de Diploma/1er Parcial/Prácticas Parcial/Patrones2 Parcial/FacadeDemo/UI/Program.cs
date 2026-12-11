using BE.Models; using BLL.Facade;
Console.WriteLine("=== Facade Demo ===");
var ok=new CheckoutFacade().Comprar(new Orden{Sku="SKU1",Cant=2,Direccion="CABA"});
Console.WriteLine($"Compra OK: {ok}");