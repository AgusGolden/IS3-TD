using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PrimerParcial_Campo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userInput = 5;

            List<Destino> destinos = Logic.DestinoLogic.ListarDestinos();

            Console.WriteLine("********* VENTA DE BOLETOS *********");

            do
            {
                Console.WriteLine("\nElija la opción deseada:");
                Console.WriteLine("1. Compra de boletos");
                Console.WriteLine("2. Listar ventas del sistema");
                Console.WriteLine("0. Salir");
                
                try
                {
                    userInput = Int32.Parse(Console.ReadLine());
                    
                    if (userInput != 0 && userInput != 1 && userInput != 2)
                        throw new Exception();

                    switch(userInput)
                    {
                        case 0:
                            Console.WriteLine("Hasta la próxima!");
                            Environment.Exit(0);
                            break;

                        case 1:
                            Destino destino = SeleccionarDestino(destinos);
                            
                            DateTime fechaSalida = SeleccionarFechaSalida();
                            
                            List<Boleto> boletos = CrearBoletos(fechaSalida, destino);
                            
                            Venta venta = new Venta();
                            
                            foreach(Boleto boleto in boletos)
                            {
                                venta.Agregar(boleto);
                            }

                            ListarVenta(venta);

                            Console.WriteLine("Elija la opción deseada:");
                            Console.WriteLine("1. Confirmar");
                            Console.WriteLine("2. Cancelar");
                            
                            userInput = Int32.Parse(Console.ReadLine());

                            if (userInput == 1)
                            {
                                Logic.VentaLogic.Crear(venta);
                                Console.WriteLine("********* VENTA FINALIZADA *********\n");
                            }
                            else if (userInput == 2)
                                break;
                            else
                                throw new Exception();
                            break;
                        
                        case 2:
                            List<Venta> ventas = Logic.VentaLogic.ListarTodas();
                            foreach (var item in ventas)
                                ListarVenta(item);

                            Console.WriteLine("\n************ RESUMEN FINALIZADO ************\n");

                            break;

                        default:
                            throw new Exception();
                    }
                } 
                catch 
                {
                    Console.WriteLine("--- ¡Opción incorrecta! ---\n");
                }
            }
            while (userInput != 0);
        }

        static List<Boleto> CrearBoletos(DateTime fechaSalida, Destino destino)
        {
            List<Boleto> boletos = new List<Boleto>();
            int userInput = 0;

            while(userInput != 2)
            {
                TipoBoleto tipoBoleto = SeleccionarTipoBoleto();

                Boleto boleto = Logic.BoletoFactory.CrearBoleto(tipoBoleto, fechaSalida, destino);
                boletos.Add(boleto);

                Console.WriteLine("\n*** RESUMEN DEL BOLETO ***");
                Console.WriteLine($"Destino: {boleto.Destino.Nombre}");
                Console.WriteLine($"Fecha Salida: {boleto.FechaSalida:dd/MM/yyyy HH:mm}");
                Console.WriteLine($"Fecha Llegada: {boleto.CalcularRegreso():dd/MM/yyyy HH:mm}");
                Console.WriteLine($"Precio: ${boleto.CostoBoleto()}");

                Console.WriteLine("\nDesea agregar otro boleto a la compra? ");
                Console.WriteLine("1. Si");
                Console.WriteLine("2. No");

                userInput = Int32.Parse(Console.ReadLine());
            }

            return boletos;
        }

        static void ListarVenta(Venta venta)
        {
            Console.WriteLine("\n********* RESUMEN DE LA VENTA *********");
            Console.WriteLine($"Destino: {venta.ListarTodos()[0].Destino.Nombre}");
            Console.WriteLine($"Fecha Venta: {venta.FechaVenta:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Fecha Salida: {venta.ListarTodos()[0].FechaSalida:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Fecha Llegada: {venta.ListarTodos()[0].CalcularRegreso():dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Cantidad boletos: {venta.ListarTodos().Count}");
            Console.WriteLine($"Precio total: ${venta.PrecioTotal}\n");
        }

        static TipoBoleto SeleccionarTipoBoleto()
        {
            Console.WriteLine("\nElija el tipo de boleto:");

            foreach (TipoBoleto tipo in Enum.GetValues(typeof(TipoBoleto)))
            {
                Console.WriteLine($"{(int)tipo} - {tipo}");
            }

            Console.Write("\nIngrese el número del tipo de boleto: ");

            int.TryParse(Console.ReadLine(), out int tipoNumero);

            return (TipoBoleto)tipoNumero;
        }

        static Destino SeleccionarDestino(List<Destino> destinos)
        {
            Console.WriteLine("\nElija el destino:");

            foreach (Destino d in destinos)
            {
                Console.WriteLine($"{d.Id}. {d.Nombre} - Tiempo en días: {d.TiempoEnDias}");
            }

            Console.Write("\nIngrese el número del destino: ");

            try
            {
                int idDestino = int.Parse(Console.ReadLine());
                Destino destino = destinos.Find(item => item.Id == idDestino);
                
                if (destino == null)
                {
                    Console.WriteLine("--- ¡Destino incorrecto! ---\n");
                    destino = SeleccionarDestino(destinos);
                }

                return destino;
            }
            catch
            {
                Console.WriteLine("--- ¡Destino incorrecto! ---\n");
                return SeleccionarDestino(destinos);
            }
        }

        static DateTime SeleccionarFechaSalida()
        {
            Dictionary<int, DateTime> fechas = new Dictionary<int, DateTime>()
            {
                { 1, DateTime.ParseExact("10/04/2024 00:00","dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture) },
                { 2, DateTime.ParseExact("10/04/2024 16:30","dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture) },
                { 3, DateTime.ParseExact("10/04/2024 20:00","dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture) },
            };

            Console.WriteLine("\nElija la fecha:");

            foreach (var fecha in fechas)
            {
                Console.WriteLine($"{fecha.Key}. {fecha.Value:dd/MM/yyyy HH:mm}");
            }

            Console.Write("\nIngrese el número de fecha: ");

            try
            {
                DateTime fecha;
                int idFecha = int.Parse(Console.ReadLine());

                if (!fechas.ContainsKey(idFecha))
                {
                    Console.WriteLine("--- ¡Fecha incorrecta! ---\n");
                    fecha = SeleccionarFechaSalida();
                }
                else
                {
                    fecha = fechas[idFecha];
                }

                return fecha;
            }
            catch
            {
                Console.WriteLine("--- ¡Fecha incorrecta! ---\n");
                return SeleccionarFechaSalida();
            }
        }
    }
}
