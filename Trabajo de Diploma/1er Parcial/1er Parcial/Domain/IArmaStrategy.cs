using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public interface IArmaStrategy
    {
        string Nombre { get; }
        bool Disparo (Objetivo objetivo );
    }
}