using System;

namespace Domain
{
    [Flags]
    public enum Permiso
    {
        Ninguno = 0,
        Lectura = 1,
        Escritura = 2,
        Eliminacion = 4,
        Todos = Lectura | Escritura | Eliminacion
    }
}
