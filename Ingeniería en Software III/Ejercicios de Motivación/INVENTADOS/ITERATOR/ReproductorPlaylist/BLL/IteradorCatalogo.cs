using System;
using System.Collections.Generic;
using DAL;
using Domain;
using Domain.Iteradores;

namespace BLL
{
    /// <summary>
    /// ITERATOR sobre otra estructura totalmente distinta: el catálogo paginado de la base.
    /// Trae la página siguiente RECIÉN cuando se la necesita (carga diferida): si el cliente
    /// corta antes, no se leen las demás. Para el cliente es igual que recorrer una playlist.
    /// </summary>
    public sealed class IteradorCatalogo : IIterador<Cancion>
    {
        private readonly CatalogoDAL _dal;
        private readonly int _tamanioPagina;
        private IReadOnlyList<Cancion> _paginaActual = new Cancion[0];
        private int _numeroPagina = -1;
        private int _indice;
        private bool _agotado;

        public IteradorCatalogo(CatalogoDAL dal, int tamanioPagina)
        {
            if (tamanioPagina <= 0) throw new ArgumentException("El tamaño de página debe ser positivo.");
            _dal = dal ?? throw new ArgumentNullException(nameof(dal));
            _tamanioPagina = tamanioPagina;
        }

        public bool HaySiguiente()
        {
            if (_indice < _paginaActual.Count) return true;
            if (_agotado) return false;

            _paginaActual = _dal.ObtenerPagina(++_numeroPagina, _tamanioPagina);
            _indice = 0;
            if (_paginaActual.Count < _tamanioPagina) _agotado = true;
            return _paginaActual.Count > 0;
        }

        public Cancion Siguiente()
        {
            if (!HaySiguiente()) throw new InvalidOperationException("No hay más canciones en el catálogo.");
            return _paginaActual[_indice++];
        }

        public void Reiniciar()
        {
            _paginaActual = new Cancion[0];
            _numeroPagina = -1;
            _indice = 0;
            _agotado = false;
        }
    }
}
