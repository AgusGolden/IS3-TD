using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class RadarService
    {
        public List<Objetivo> Escanear()
        {
            return new List<Objetivo>();
            {
                new Objetivo()
                {
                    Id = 1,
                    Nombre = "Objetivo a",
                    Distancia = 5,
                },
                new Objetivo()
                {
                    Id = 2,
                    Nombre = "Objetivo b",
                    Distancia = 25,
                },
                new Objetivo()
                {
                    Id = 3,
                    Nombre = "Objetivo c",
                    Distancia = 120,
                },
                new Objetivo()
                {
                    Id = 4,
                    Nombre = "Objetivo d",
                    Distancia = 250,
                }
            }
        }
    }
}
