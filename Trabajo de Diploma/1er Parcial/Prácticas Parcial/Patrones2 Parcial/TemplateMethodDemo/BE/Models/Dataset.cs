namespace BE.Models;
public class Registro{ public string Clave{get;set;}=""; public decimal Valor{get;set;} }
public static class DatosDePrueba{ public static List<Registro> Get()=>new(){ new Registro{Clave="A",Valor=10}, new Registro{Clave="B",Valor=20}, new Registro{Clave="C",Valor=30}, }; }