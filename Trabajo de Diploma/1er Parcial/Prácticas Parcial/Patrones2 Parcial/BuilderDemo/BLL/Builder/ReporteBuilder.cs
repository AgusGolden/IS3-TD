using BE.Models;
namespace BLL.Builder;
public class ReporteBuilder : IReporteBuilder
{
    private readonly Reporte _r = new();
    public IReporteBuilder ConTitulo(string t){_r.Titulo=t; return this;}
    public IReporteBuilder ConPortada(){_r.ConPortada=true; return this;}
    public IReporteBuilder ConIndices(){_r.ConIndices=true; return this;}
    public IReporteBuilder AgregarSeccion(string s){_r.Secciones.Add(s); return this;}
    public Reporte Build()=>_r;
}