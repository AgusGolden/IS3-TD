using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_FlyWeight
{
    public class FlyweightFactory
    {
        List<IVehiculo> vehiculos = new List<IVehiculo>();
        public VehiculoConcreto AgregarVehiculo(VehiculoFW vFW, VehiculoConcreto vC)
        {
            bool yaExiste = false;
            int indexVehiculo = 0;

            foreach(IVehiculo v in vehiculos)
            {
                if(v.ObtenerNombre() == vFW.ObtenerNombre())
                {
                    yaExiste = true;
                    indexVehiculo = vehiculos.IndexOf(v);
                    break;
                }
            }

            if(yaExiste) { vC.VehiculoBase = vehiculos[indexVehiculo] as VehiculoFW; }
            else
            {
                vehiculos.Add(vFW);
                vC.VehiculoBase = vehiculos[vehiculos.Count - 1] as VehiculoFW;
            }

            return vC;
        }

        public void ListarFlyweights()
        {
            foreach(IVehiculo v in vehiculos)
            {
                Console.WriteLine(v.MostrarDatos());
            }
        }

        public void ListarPorMarca()
        {
            var marcasUnicas = vehiculos
            .Select(v => (v as VehiculoFW).Marca) // Selecciona la marca de cada vehículo
            .Distinct() // Filtra las marcas únicas
            .ToList(); // Convierte el resultado a una lista

            foreach (var marca in marcasUnicas)
            {
                Console.WriteLine(marca);
            }

        }
        
    }
}
