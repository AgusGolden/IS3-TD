using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL
{

    // DESACTIVADO (implementar a futuro)


    /*
    // gestionar el almacenamiento, la recuperación, la actualización y la eliminación de instancias de Boleto.
    public sealed class BoletoRepositoryMemory : IBoletoRepository<Boleto>
    {
        
        #region singleton
        private readonly static BoletoRepositoryMemory _instance = new BoletoRepositoryMemory();
        public static BoletoRepositoryMemory Instance
        {
            get
            {
                return _instance;
            }
        }
        private BoletoRepositoryMemory()
        {
            _boletos = new List<Boleto>();
        }
        #endregion


        private readonly List<Boleto> _boletos;
        
        public void Add(Boleto boleto)
        {
            _boletos.Add(boleto);
        }

        public Boleto GetById(int id)
        {
            return _boletos.FirstOrDefault(b => b.Numero == id);
        }

        public List<Boleto> GetAll()
        {
            // devuelve nueva listacon los mismos boletos pero en otra instancia
            return new List<Boleto>(_boletos);
        }

        public bool Update(Boleto boleto)
        {
            var index = _boletos.FindIndex(b => b.Numero == boleto.Numero);
            if (index >= 0)
            {
                // actualiza el boleto en la posición index
                _boletos[index] = boleto;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            var boleto = GetById(id);
            if (boleto == null)
            {
                return false;
            }
            return _boletos.Remove(boleto);
        }
    }*/
}
