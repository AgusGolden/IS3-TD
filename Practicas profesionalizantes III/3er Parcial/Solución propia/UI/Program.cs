using BLL;
using Domain;

var bateria = new Bateria(40);
var visual = new SuscriptorVisual();
var bitacora = new SuscriptorBitacora(Path.Combine("Logs", "bitacora.txt"));
bateria.Suscribir(visual);
bateria.Suscribir(bitacora);

Console.WriteLine("== Conecto la batería ==");
bateria.Conectado = true;
Console.WriteLine("== La carga sube a 100% ==");
bateria.ModificarCarga(100);
bateria.Conectado = false;
Console.WriteLine("== Desconecto y bajo a 55% ==");
bateria.ModificarCarga(55);
bateria.Conectado = true;
bateria.Conectado = false;
Console.WriteLine("== Desuscribo el visual: solo queda la bitácora ==");
bateria.Desuscribir(visual);
bateria.Conectado = true;

try { bateria.ModificarCarga(150); }
catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Validación OK: {ex.Message}"); }
