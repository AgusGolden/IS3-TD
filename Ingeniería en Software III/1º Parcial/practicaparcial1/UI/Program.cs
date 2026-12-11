using BLL;
using DOMAIN;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;

namespace UI
{
    internal class Program
    {
        private const string FormatoFecha = "dd/MM/yyyy";

        static void Main(string[] args)
        {
            try
            {
                Ejecutar();
            }
            catch (ConfigurationErrorsException ex)
            {
                Console.WriteLine("Error de configuracion: " + ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error al acceder a los datos: " + ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Los datos guardados tienen un formato invalido: " + ex.Message);
            }
            catch (OperationCanceledException ex)
            {
                Console.WriteLine();
                Console.WriteLine(ex.Message);
            }
        }

        private static void Ejecutar()
        {
            BoletoBLL boletoBLL = BoletoBLL.Crear();
            Venta venta = new Venta();

            Console.WriteLine("========== VENTA DE BOLETOS ==========");
            Console.WriteLine("Para comenzar, cargue un boleto Turista y uno Ejecutivo.");

            // Punto 2 de la consigna: como minimo una instancia de cada tipo,
            // con los datos ingresados por el usuario.
            Boleto turista = VenderBoleto(boletoBLL, venta, TipoBoleto.Turista);
            Boleto ejecutivo = VenderBoleto(boletoBLL, venta, TipoBoleto.Ejecutivo);

            Console.WriteLine();
            Console.WriteLine("========== BOLETOS CARGADOS ==========");
            MostrarBoleto(turista);
            MostrarBoleto(ejecutivo);

            EjecutarMenu(boletoBLL, venta);

            Console.WriteLine();
            MostrarVenta(venta);
            Console.WriteLine("Hasta luego.");
        }

        private static void EjecutarMenu(BoletoBLL boletoBLL, Venta venta)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MENU ==========");
                Console.WriteLine("1 - Vender otro boleto");
                Console.WriteLine("2 - Listar boletos guardados");
                Console.WriteLine("3 - Buscar boleto");
                Console.WriteLine("4 - Actualizar boleto");
                Console.WriteLine("5 - Anular boleto");
                Console.WriteLine("6 - Ver venta actual");
                Console.WriteLine("0 - Finalizar");

                int opcion = LeerEntero("Opcion: ", 0, 6);
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        MostrarBoleto(VenderBoleto(boletoBLL, venta, LeerTipoBoleto()));
                        break;
                    case 2:
                        ListarBoletos(boletoBLL);
                        break;
                    case 3:
                        BuscarBoleto(boletoBLL);
                        break;
                    case 4:
                        ActualizarBoleto(boletoBLL, venta);
                        break;
                    case 5:
                        AnularBoleto(boletoBLL, venta);
                        break;
                    case 6:
                        MostrarVenta(venta);
                        break;
                    case 0:
                        return;
                }
            }
        }

        // ---------- Operaciones ----------

        private static Boleto VenderBoleto(BoletoBLL boletoBLL, Venta venta, TipoBoleto tipo)
        {
            Console.WriteLine();
            Console.WriteLine("--- Nuevo boleto " + tipo + " ---");

            while (true)
            {
                int numero = LeerEntero("Numero de boleto: ", 1, int.MaxValue);

                if (boletoBLL.Buscar(numero) != null)
                {
                    Console.WriteLine("Ya existe un boleto con el numero " + numero + ". Ingrese otro.");
                    continue;
                }

                DateTime fechaSalida = LeerFecha("Fecha de salida (" + FormatoFecha + "): ");
                int tiempoEnDias = LeerEntero("Duracion del viaje en dias: ", 1, 3650);
                double costoEmbarque = LeerDouble("Costo de embarque $: ");

                Boleto boleto = boletoBLL.Vender(venta, tipo, numero, fechaSalida, tiempoEnDias, costoEmbarque);

                if (boleto != null)
                {
                    Console.WriteLine("Boleto vendido correctamente.");
                    return boleto;
                }

                Console.WriteLine("No se pudo guardar el boleto. Intente nuevamente.");
            }
        }

        private static void ListarBoletos(BoletoBLL boletoBLL)
        {
            Console.WriteLine("0 - Todos");
            Console.WriteLine("1 - Turista");
            Console.WriteLine("2 - Ejecutivo");
            int opcion = LeerEntero("Que boletos desea listar: ", 0, 2);

            List<Boleto> boletos = opcion == 0
                ? boletoBLL.ListarTodos()
                : boletoBLL.ListarPorTipo((TipoBoleto)opcion);

            if (boletos.Count == 0)
            {
                Console.WriteLine("No hay boletos para el filtro seleccionado.");
                return;
            }

            foreach (Boleto boleto in boletos)
            {
                MostrarBoleto(boleto);
            }
        }

        private static void BuscarBoleto(BoletoBLL boletoBLL)
        {
            int numero = LeerEntero("Numero de boleto a buscar: ", 1, int.MaxValue);
            Boleto boleto = boletoBLL.Buscar(numero);

            if (boleto == null)
            {
                Console.WriteLine("No existe ningun boleto con ese numero.");
                return;
            }

            MostrarBoleto(boleto);
        }

        private static void ActualizarBoleto(BoletoBLL boletoBLL, Venta venta)
        {
            int numero = LeerEntero("Numero de boleto a actualizar: ", 1, int.MaxValue);

            if (boletoBLL.Buscar(numero) == null)
            {
                Console.WriteLine("No existe ningun boleto con ese numero.");
                return;
            }

            Console.WriteLine("Ingrese los nuevos datos (el numero y el tipo se mantienen).");
            DateTime fechaSalida = LeerFecha("Fecha de salida (" + FormatoFecha + "): ");
            int tiempoEnDias = LeerEntero("Duracion del viaje en dias: ", 1, 3650);
            double costoEmbarque = LeerDouble("Costo de embarque $: ");

            Boleto actualizado = boletoBLL.Actualizar(venta, numero, fechaSalida, tiempoEnDias, costoEmbarque);

            if (actualizado == null)
            {
                Console.WriteLine("No se pudo actualizar el boleto.");
                return;
            }

            Console.WriteLine("Boleto actualizado correctamente.");
            MostrarBoleto(actualizado);
        }

        private static void AnularBoleto(BoletoBLL boletoBLL, Venta venta)
        {
            int numero = LeerEntero("Numero de boleto a anular: ", 1, int.MaxValue);

            Console.WriteLine(boletoBLL.Anular(venta, numero)
                ? "Boleto anulado correctamente."
                : "No existe ningun boleto con ese numero.");
        }

        // ---------- Presentacion ----------

        private static void MostrarBoleto(Boleto boleto)
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("Numero: " + boleto.Numero);
            Console.WriteLine("Tipo: " + boleto.Tipo);
            Console.WriteLine("Fecha de salida: " + boleto.FechaSalida.ToString(FormatoFecha));
            Console.WriteLine("Dias de viaje: " + boleto.TiempoEnDias);
            Console.WriteLine("Costo de embarque: " + FormatearImporte(boleto.CostoEmbarque));
            Console.WriteLine("Costo del boleto: " + FormatearImporte(boleto.CostoBoleto()));
            Console.WriteLine("Fecha de regreso: " + boleto.CalcularRegreso().ToString(FormatoFecha));
        }

        private static void MostrarVenta(Venta venta)
        {
            List<Boleto> boletos = venta.ListarTodos();

            Console.WriteLine("========== VENTA ACTUAL ==========");
            Console.WriteLine("Fecha de venta: " + venta.FechaVenta.ToString(FormatoFecha + " HH:mm"));
            Console.WriteLine("Cantidad de boletos: " + boletos.Count);

            foreach (Boleto boleto in boletos)
            {
                Console.WriteLine("  #" + boleto.Numero + " " + boleto.Tipo
                    + " - " + FormatearImporte(boleto.CostoBoleto())
                    + " - regreso " + boleto.CalcularRegreso().ToString(FormatoFecha));
            }

            Console.WriteLine("Total de la venta: " + FormatearImporte(venta.Total));
        }

        private static string FormatearImporte(double importe)
        {
            return "$" + importe.ToString("N2", CultureInfo.CurrentCulture);
        }

        // ---------- Lectura de datos ----------

        // Si la entrada se cierra (por ejemplo, Ctrl+Z), se termina el programa
        // en lugar de quedar pidiendo datos indefinidamente.
        private static string LeerLinea()
        {
            string linea = Console.ReadLine();

            if (linea == null)
            {
                throw new OperationCanceledException("Se cerro la entrada de datos.");
            }

            return linea;
        }

        private static TipoBoleto LeerTipoBoleto()
        {
            Console.WriteLine("1 - Turista");
            Console.WriteLine("2 - Ejecutivo");
            return (TipoBoleto)LeerEntero("Tipo de boleto: ", 1, 2);
        }

        private static int LeerEntero(string mensaje, int minimo, int maximo)
        {
            while (true)
            {
                Console.Write(mensaje);
                int valor;

                if (int.TryParse(LeerLinea(), out valor) && valor >= minimo && valor <= maximo)
                {
                    return valor;
                }

                Console.WriteLine("Valor invalido. Debe ser un numero entre " + minimo + " y " + maximo + ".");
            }
        }

        private static double LeerDouble(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                double valor;

                if (double.TryParse(LeerLinea(), NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
                    && valor >= 0)
                {
                    return valor;
                }

                Console.WriteLine("Valor invalido. Ingrese un importe mayor o igual a 0.");
            }
        }

        private static DateTime LeerFecha(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                DateTime fecha;

                if (DateTime.TryParseExact(LeerLinea(), FormatoFecha, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out fecha))
                {
                    return fecha;
                }

                Console.WriteLine("Fecha invalida. Use el formato " + FormatoFecha + ".");
            }
        }
    }
}
