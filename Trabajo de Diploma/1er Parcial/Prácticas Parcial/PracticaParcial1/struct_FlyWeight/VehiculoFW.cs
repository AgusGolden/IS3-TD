using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_FlyWeight
{
    public class VehiculoFW : IVehiculo
    {
        public string Marca { get; set; }

        public string Modelo { get; set; }

        public string Color { get; set; }

        public string MostrarDatos()
        {
            return $"{Marca} {Modelo} {Color}";
        }

        public string ObtenerNombre()
        {
            return $"{Marca}_{Modelo}_{Color}";
        }


    }
}
