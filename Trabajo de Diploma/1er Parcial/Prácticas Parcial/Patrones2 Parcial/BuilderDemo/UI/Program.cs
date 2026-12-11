using BLL.Builder;
var d = new ReporteDirector(new ReporteBuilder());
Console.WriteLine("=== Builder Demo ===");
Console.WriteLine(d.Ejecutivo());
Console.WriteLine(d.Tecnico());