using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    internal interface IObjectMapper<T> where T : class
    {
        T Fill(object[] values);
    }
}
