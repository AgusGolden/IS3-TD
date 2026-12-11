using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class RecordDisparo
    {
        public int Id {get; set;}
        public string IdObjetivo { get; set; }
        public string Arma { get; set; }
        public string Distancia { get; set; }
        public string Golpe { get; set; }
        public string Momento { get; set; }
    }
}
