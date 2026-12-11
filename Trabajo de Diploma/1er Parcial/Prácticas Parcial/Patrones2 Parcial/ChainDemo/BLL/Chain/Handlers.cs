using BE.Models;
namespace BLL.Chain;
public abstract class Handler{ protected Handler? _next; public Handler SetNext(Handler next){_next=next; return next;} public virtual bool Handle(Solicitud s)=>_next?.Handle(s)??false; }
public class LiderHandler:Handler{ public override bool Handle(Solicitud s){ if(s.Monto<=1000){Console.WriteLine("Líder aprueba."); return true;} return base.Handle(s);} }
public class GerenteHandler:Handler{ public override bool Handle(Solicitud s){ if(s.Monto<=10000){Console.WriteLine("Gerente aprueba."); return true;} return base.Handle(s);} }
public class DirectorHandler:Handler{ public override bool Handle(Solicitud s){ if(s.Monto<=100000){Console.WriteLine("Director aprueba."); return true;} Console.WriteLine("Rechazado por monto."); return false; } }