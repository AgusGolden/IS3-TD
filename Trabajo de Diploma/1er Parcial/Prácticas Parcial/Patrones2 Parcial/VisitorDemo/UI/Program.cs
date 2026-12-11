using BE.Models; using BLL.Visitor;
Console.WriteLine("=== Visitor Demo ===");
var figs=new List<IShape>{ new Circulo{Radio=10}, new Rectangulo{Ancho=5,Alto=7} };
var area=new AreaVisitor(); var per=new PerimetroVisitor();
figs.ForEach(f=>f.Accept(area)); figs.ForEach(f=>f.Accept(per));
Console.WriteLine($"Área total: {area.Total:F2}"); Console.WriteLine($"Perímetro total: {per.Total:F2}");