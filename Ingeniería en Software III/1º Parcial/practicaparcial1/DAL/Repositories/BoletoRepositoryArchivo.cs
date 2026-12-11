using DAL.Mappers;
using DOMAIN;
using DOMAIN.Repositories;
using System.Collections.Generic;
using System.IO;

namespace DAL.Repositories
{
    // Persiste los boletos en un archivo de texto plano: una linea por boleto.
    // Los datos sobreviven al cierre de la aplicacion.
    public class BoletoRepositoryArchivo : IBoletoRepository
    {
        private readonly string rutaArchivo;

        public BoletoRepositoryArchivo(string rutaArchivo)
        {
            this.rutaArchivo = rutaArchivo;
        }

        public bool Agregar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            List<Boleto> boletos = Leer();

            if (BuscarEn(boletos, unBoleto.Numero) != null)
            {
                return false;
            }

            boletos.Add(unBoleto);
            Guardar(boletos);
            return true;
        }

        public Boleto Buscar(int numeroBoleto)
        {
            return BuscarEn(Leer(), numeroBoleto);
        }

        public bool Actualizar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            List<Boleto> boletos = Leer();
            Boleto existente = BuscarEn(boletos, unBoleto.Numero);

            if (existente == null)
            {
                return false;
            }

            boletos[boletos.IndexOf(existente)] = unBoleto;
            Guardar(boletos);
            return true;
        }

        public bool Eliminar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            List<Boleto> boletos = Leer();
            Boleto existente = BuscarEn(boletos, unBoleto.Numero);

            if (existente == null)
            {
                return false;
            }

            boletos.Remove(existente);
            Guardar(boletos);
            return true;
        }

        public List<Boleto> ListarTodos()
        {
            return Leer();
        }

        private List<Boleto> Leer()
        {
            List<Boleto> boletos = new List<Boleto>();

            if (!File.Exists(rutaArchivo))
            {
                return boletos;
            }

            foreach (string linea in File.ReadAllLines(rutaArchivo))
            {
                if (!string.IsNullOrWhiteSpace(linea))
                {
                    boletos.Add(BoletoMapper.DesdeLinea(linea));
                }
            }

            return boletos;
        }

        private void Guardar(List<Boleto> boletos)
        {
            List<string> lineas = new List<string>();

            foreach (Boleto boleto in boletos)
            {
                lineas.Add(BoletoMapper.ALinea(boleto));
            }

            File.WriteAllLines(rutaArchivo, lineas);
        }

        private static Boleto BuscarEn(List<Boleto> boletos, int numeroBoleto)
        {
            foreach (Boleto boleto in boletos)
            {
                if (boleto.Numero == numeroBoleto)
                {
                    return boleto;
                }
            }

            return null;
        }
    }
}
