using System;
using System.Text;
using BLL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var registro = new RegistroPrototipos();
            registro.Registrar("circulo-chico", new Circulo(new Punto(0, 0), "rojo", 5));
            registro.Registrar("boton", new Rectangulo(new Punto(0, 0), "gris", 120, 40));
            registro.Registrar("flecha", new Triangulo(new Punto(0, 0), "negro", 10, 15));

            var lienzo = new LienzoBLL();

            Titulo("1. Creo figuras a partir de los prototipos registrados");
            foreach (string nombre in registro.Nombres)
                lienzo.Agregar(registro.Crear(nombre));
            Listar(lienzo);

            Titulo("2. Duplico todas las figuras del lienzo sin saber de qué clase son");
            int cantidadOriginal = lienzo.Figuras.Count;
            for (int i = 0; i < cantidadOriginal; i++)
                lienzo.Duplicar(lienzo.Figuras[i]);
            Listar(lienzo);

            Titulo("3. Modifico una copia: el original no cambia (copia profunda)");
            Figura original = lienzo.Figuras[0];
            Figura copia = lienzo.Figuras[cantidadOriginal];
            copia.MoverA(200, 200);
            copia.CambiarColor("azul");
            Console.WriteLine($"  Original: {Describir(original)}");
            Console.WriteLine($"  Copia:    {Describir(copia)}");
            Console.WriteLine($"  ¿Comparten la posición? {ReferenceEquals(original.Posicion, copia.Posicion)}");

            Titulo("4. El prototipo del registro tampoco cambió");
            Console.WriteLine($"  Nuevo desde \"circulo-chico\": {Describir(registro.Crear("circulo-chico"))}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Listar(LienzoBLL lienzo)
        {
            foreach (Figura figura in lienzo.Figuras)
                Console.WriteLine($"  - {Describir(figura)}");
        }

        private static string Describir(Figura f)
            => $"{f.Tipo,-10} {f.Color,-6} en {f.Posicion,-10} {f.Medidas()}, área {f.Area():0.##}";

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine(texto);
        }
    }
}
