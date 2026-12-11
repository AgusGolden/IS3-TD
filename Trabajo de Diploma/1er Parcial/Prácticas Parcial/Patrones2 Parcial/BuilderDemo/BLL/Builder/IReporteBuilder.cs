using BE.Models;
namespace BLL.Builder;
public interface IReporteBuilder{ IReporteBuilder ConTitulo(string t); IReporteBuilder ConPortada(); IReporteBuilder ConIndices(); IReporteBuilder AgregarSeccion(string s); Reporte Build(); }