using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public static class DestinoLogic
    {
        public static List<Domain.Destino> ListarDestinos()
        {
            List<Domain.Destino> destinos = DataAccess.Factory.DataAccessFactory.DestinoRepository.GetAll();
            return destinos;
        }
    }
}
