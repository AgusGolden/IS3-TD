using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Prototype
{
    internal class AdminPrototipos
    {
        private Dictionary<string, Celula> prototipos = new Dictionary<string, Celula>();

        public AdminPrototipos()
        {
            CelulaAnimal CA1 = new CelulaAnimal();
            CA1.size = 5;
            CA1.velocidadMovimiento = 10;
            prototipos.Add("CelulaAnimalRapida", CA1);

            CelulaAnimal CA2 = new CelulaAnimal();
            CA2.size = 7;
            CA2.velocidadMovimiento = 2;
            prototipos.Add("CelulaAnimalLenta", CA2);

            CelulaVegetal CV1 = new CelulaVegetal();
            CV1.size = 35;
            CV1.TieneCloroplastos = true;
            prototipos.Add("CelulaVegetalConCloroplastos", CV1);

            CelulaVegetal CV2 = new CelulaVegetal();
            CV2.size = 32;
            CV2.TieneCloroplastos = false;
            prototipos.Add("CelulaVegetalSinCloroplastos", CV2);
        }

        public void AgregarNuevoPrototipo(string key, Celula NuevaCelula)
        {
            prototipos.Add(key, NuevaCelula);
        }

        public Celula ClonarPrototipo(string key)
        {
            return prototipos[key].Clonar();
        }
    }
}
