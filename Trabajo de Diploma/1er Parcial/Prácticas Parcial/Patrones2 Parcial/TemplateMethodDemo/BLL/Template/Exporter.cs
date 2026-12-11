using BE.Models;
namespace BLL.Template;
public abstract class Exporter
{
    public void Export(string path){ var data=LoadData(); data=Transform(data); var text=Serialize(data); Save(path,text); }
    protected virtual List<Registro> LoadData()=>DatosDePrueba.Get();
    protected virtual List<Registro> Transform(List<Registro> data)=>data;
    protected abstract string Serialize(List<Registro> data);
    protected virtual void Save(string path,string text)=>File.WriteAllText(path,text);
}
public class CsvExporter:Exporter{ protected override string Serialize(List<Registro> data)=>string.Join(Environment.NewLine,data.Select(d=>$"{d.Clave},{d.Valor}")); }
public class JsonExporter:Exporter{ protected override string Serialize(List<Registro> data)=>System.Text.Json.JsonSerializer.Serialize(data); }