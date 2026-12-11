using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_FlyWeight
{
    public class VehiculoConcreto : IVehiculo
    {
        public string Matricula { get; set; }
        public int DNIConductor { get; set; }

        public VehiculoFW VehiculoBase { get; set; }

        public VehiculoConcreto()
        {
            
        }

        public string MostrarDatos()
        {
            return $"{VehiculoBase.Marca} {VehiculoBase.Modelo} {VehiculoBase.Color} {Matricula} // Dueño: {DNIConductor}";
        }

        public string ObtenerNombre()
        {
            return $"";
        }
    }
}
