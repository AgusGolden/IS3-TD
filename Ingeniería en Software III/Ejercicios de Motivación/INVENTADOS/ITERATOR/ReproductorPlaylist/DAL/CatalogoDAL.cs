using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    /// <summary>
    /// Catálogo grande (simula una base con miles de canciones). Solo se puede leer por PÁGINAS,
    /// como se haría con OFFSET/FETCH en SQL. Cuenta cuántas páginas se pidieron.
    /// </summary>
    public class CatalogoDAL
    {
        public const int TotalCanciones = 1000;
        private static readonly List<Cancion> _tabla = Generar();

        public int PaginasLeidas { get; private set; }

        public IReadOnlyList<Cancion> ObtenerPagina(int pagina, int tamanio)
        {
            if (pagina < 0 || tamanio <= 0) throw new ArgumentException("Página o tamaño inválidos.");
            PaginasLeidas++;
            return _tabla.Skip(pagina * tamanio).Take(tamanio).ToList();
        }

        public Cancion Obtener(int id) => _tabla.FirstOrDefault(c => c.Id == id);

        private static List<Cancion> Generar()
        {
            string[] generos = { "rock", "jazz", "folklore", "pop", "tango", "electrónica" };
            string[] artistas = { "Los Andantes", "Trío del Sur", "Ana Brizuela", "Pampa Beat", "Orquesta Arrabal", "Nébula" };
            var random = new Random(2026);
            var lista = new List<Cancion>();
            for (int id = 1; id <= TotalCanciones; id++)
            {
                int g = random.Next(generos.Length);
                lista.Add(new Cancion(id, $"Tema {id:0000}", artistas[g], generos[g], random.Next(120, 480), random.Next(10) == 0));
            }
            return lista;
        }
    }
}
