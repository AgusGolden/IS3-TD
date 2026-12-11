using BE.Models; using BLL.Chain;
Console.WriteLine("=== Chain of Responsibility Demo ===");
var chain=new LiderHandler(); chain.SetNext(new GerenteHandler()).SetNext(new DirectorHandler());
foreach(var m in new[]{500m,5000m,50000m,500000m}){ var ok=chain.Handle(new Solicitud{Monto=m}); Console.WriteLine($"Monto {m}: {(ok?"Aprobado":"Rechazado")}"); }