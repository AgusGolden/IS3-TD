using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Services
{
    public class DestructorBinico : IArmaStrategy
    {
        public string Nombre => "Rayo láser destructor biónico";

        public bool Disparo(Objetivo objetivo)
        {
            var random = new Random();
            return random.NextDouble() < 0.9;
        }
    }
}
