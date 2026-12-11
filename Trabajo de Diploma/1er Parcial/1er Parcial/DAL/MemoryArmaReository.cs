using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL
{
    public class MemoryArmaReository
    {
        private readonly List<RecordDisparo> _RecordDisparo = new List<RecordDisparo>();

        public void GuardarDisparo(RecordDisparo recordDisparo)
        {
            recordDisparo.Id = _RecordDisparo.Any() ? _RecordDisparo.Max(s => s.Id) + 1 : 1;
            _RecordDisparo.Add(recordDisparo);
        }

        public List<RecordDisparo> GetDisparos()
        {
            return new List<RecordDisparo>(_RecordDisparo);
        }


    }
}
