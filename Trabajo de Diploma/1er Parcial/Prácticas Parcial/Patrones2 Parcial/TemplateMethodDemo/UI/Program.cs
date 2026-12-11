using BLL.Template;
Console.WriteLine("=== Template Method Demo ===");
var csv=new CsvExporter(); var json=new JsonExporter();
var p1=Path.Combine(Path.GetTempPath(),"demo.csv"); var p2=Path.Combine(Path.GetTempPath(),"demo.json");
csv.Export(p1); json.Export(p2);
Console.WriteLine($"CSV -> {p1}"); Console.WriteLine($"JSON -> {p2}");