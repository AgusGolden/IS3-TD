using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ShotHistoryService
    {
        private readonly IArmaRepository _repo;

        public ShotHistoryService(IArmaRepository repo)
        {
            _repo = repo;
        }

        public List<RecordDisparo> GetAllShots()
        {
            return _repo.GetDisparos();
        }
    }
}
