using BE.Models;
namespace BLL.Visitor;
public class AreaVisitor:IVisitor{ public double Total{get;private set;} public void Visit(Circulo c){Total+=Math.PI*c.Radio*c.Radio;} public void Visit(Rectangulo r){Total+=r.Ancho*r.Alto;} }
public class PerimetroVisitor:IVisitor{ public double Total{get;private set;} public void Visit(Circulo c){Total+=2*Math.PI*c.Radio;} public void Visit(Rectangulo r){Total+=2*(r.Ancho+r.Alto);} }