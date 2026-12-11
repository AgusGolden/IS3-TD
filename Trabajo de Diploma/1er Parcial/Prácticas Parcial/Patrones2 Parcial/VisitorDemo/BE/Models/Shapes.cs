namespace BE.Models;
public interface IShape{ void Accept(IVisitor v); }
public class Circulo:IShape{ public double Radio{get;set;} ; public void Accept(IVisitor v)=>v.Visit(this); }
public class Rectangulo:IShape{ public double Ancho{get;set;} ; public double Alto{get;set;} ; public void Accept(IVisitor v)=>v.Visit(this); }
public interface IVisitor{ void Visit(Circulo c); void Visit(Rectangulo r); }