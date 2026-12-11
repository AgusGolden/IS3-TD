using BE.Models;
namespace BLL.Builder;
public class ReporteDirector
{
    private readonly IReporteBuilder _b;
    public ReporteDirector(IReporteBuilder b)=>_b=b;
    public Reporte Ejecutivo()=>_b.ConTitulo("Reporte Ejecutivo").ConPortada().ConIndices().AgregarSeccion("Resumen").AgregarSeccion("KPIs").Build();
    public Reporte Tecnico()=>_b.ConTitulo("Reporte Técnico").AgregarSeccion("Intro").AgregarSeccion("Detalle").AgregarSeccion("Tests").Build();
}