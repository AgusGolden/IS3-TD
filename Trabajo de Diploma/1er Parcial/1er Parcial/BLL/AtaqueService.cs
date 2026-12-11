using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class AtaqueService
    {
        private readonly IArmaRepository _repo;
        private readonly SelectorArma _selector;

        public AtaqueService (IArmaRepository repo, SelectorArma selector)
        {
            _repo = repo;
            _selector = selector;
        }

        public RecordDisparo DisparoDesde (Objetivo objetivo)
        {
            var strategy = _selector.Select(objetivo.Distancia);

            RecordDisparo record = new RecordDisparo ();

            if (strategy == null)
            {
                record = new RecordDisparo
                {
                    IdObjetivo = objetivo.Id,
                    Arma = "FUERA DE ALCANCE",
                    Distancia = objetivo.Distancia,
                    Golpe = false,
                    Momento = DateTime.UtcNow
                };
            }
            else
            {
                bool hit = strategy.Disparo(objetivo);
                record = new RecordDisparo
                {
                    IdObjetivo = objetivo.Id,
                    Arma = strategy.Nombre,
                    Distancia = objetivo.Distancia,
                    Golpe = hit,
                    Momento = DateTime.UtcNow
                };
            }

            _repo GuardarDisparo(record);
            return record;
        }
    }
    
}
