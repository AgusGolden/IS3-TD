using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using Domain;

namespace BLL
{
    /// <summary>
    /// CONCRETE MEDIATOR. Concentra TODAS las reglas de la subasta y la comunicación:
    /// valida cada oferta, avisa al que quedó superado, a los demás y al auditor, extiende el cierre
    /// si alguien oferta sobre la hora, y adjudica. Los participantes no se conocen entre sí.
    ///
    /// Las ofertas se procesan en una COLA: si un postor automático contraoferta mientras se está
    /// avisando, su oferta espera su turno (no hay recursión ni avisos fuera de orden).
    /// </summary>
    public class SalaSubasta : IMediadorSubasta
    {
        public const decimal PorcentajeGarantia = 0.10m;
        public static readonly TimeSpan VentanaAntiFrancotirador = TimeSpan.FromMinutes(1);
        public static readonly TimeSpan Extension = TimeSpan.FromMinutes(2);

        private readonly Lote _lote;
        private readonly List<Participante> _participantes = new List<Participante>();
        private readonly Queue<Tuple<Participante, decimal, DateTime>> _pendientes = new Queue<Tuple<Participante, decimal, DateTime>>();
        private readonly GarantiaDAL _garantias = new GarantiaDAL();
        private readonly AdjudicacionDAL _adjudicaciones = new AdjudicacionDAL();
        private bool _procesando;

        public SalaSubasta(Lote lote)
        {
            _lote = lote ?? throw new ArgumentNullException(nameof(lote));
        }

        public Lote Lote => _lote;

        public string Lider => _lote.MejorOferta?.Postor;

        public decimal MinimoSiguiente
            => _lote.MejorOferta == null ? _lote.PrecioBase : _lote.MejorOferta.Monto + Incremento(_lote.MejorOferta.Monto);

        /// <summary>5 % de la mejor oferta, redondeado hacia arriba a $100, con un mínimo de $1.000.</summary>
        public static decimal Incremento(decimal mejor) => Math.Max(1000m, Math.Ceiling(mejor * 0.05m / 100m) * 100m);

        public void Registrar(Participante participante)
        {
            if (_participantes.Any(p => p.Nombre == participante.Nombre))
                throw new InvalidOperationException($"{participante.Nombre} ya está en la sala.");
            _participantes.Add(participante);
            participante.Unirse(this);
        }

        public void Ofertar(Participante postor, decimal monto, DateTime ahora)
        {
            _pendientes.Enqueue(Tuple.Create(postor, monto, ahora));
            if (_procesando) return;   // la está procesando el ciclo de abajo, más arriba en la pila

            _procesando = true;
            try
            {
                while (_pendientes.Count > 0)
                {
                    Tuple<Participante, decimal, DateTime> p = _pendientes.Dequeue();
                    Procesar(p.Item1, p.Item2, p.Item3);
                }
            }
            finally
            {
                _procesando = false;
            }
        }

        private void Procesar(Participante postor, decimal monto, DateTime ahora)
        {
            string motivo = Validar(postor, monto, ahora);
            if (motivo != null)
            {
                Avisar(postor, TipoAviso.Rechazada, $"{Dinero(monto)}: {motivo}", ahora);
                AvisarObservadores(TipoAviso.Rechazada, $"{postor.Nombre} {Dinero(monto)}: {motivo}", ahora);
                return;
            }

            Participante anterior = _participantes.FirstOrDefault(p => p.Nombre == Lider);
            _lote.RegistrarOferta(new Oferta(postor.Nombre, monto, ahora));

            AvisarObservadores(TipoAviso.NuevaOferta, $"{postor.Nombre} lidera con {Dinero(monto)}", ahora);
            foreach (Participante p in _participantes.Where(p => p.PuedeOfertar && p != postor && p != anterior))
                Avisar(p, TipoAviso.NuevaOferta, $"nueva mejor oferta: {Dinero(monto)}", ahora);
            if (anterior != null)
                Avisar(anterior, TipoAviso.Superado, $"{Dinero(monto)} supera tu oferta; mínimo para volver: {Dinero(MinimoSiguiente)}", ahora);

            // Anti-francotirador: una oferta en el último minuto extiende el cierre.
            if (_lote.Cierre - ahora <= VentanaAntiFrancotirador)
            {
                _lote.ExtenderCierre(ahora + Extension);
                foreach (Participante p in _participantes)
                    Avisar(p, TipoAviso.CierreExtendido, $"el cierre pasa a las {_lote.Cierre:HH:mm:ss}", ahora);
            }
        }

        private string Validar(Participante postor, decimal monto, DateTime ahora)
        {
            if (!_participantes.Contains(postor)) return "no está registrado en la sala";
            if (!postor.PuedeOfertar) return "este participante no puede ofertar";
            if (_lote.Estado != EstadoLote.Abierto || ahora > _lote.Cierre) return "la subasta está cerrada";
            if (postor.Nombre == Lider) return "ya tiene la mejor oferta";
            if (monto < MinimoSiguiente) return $"el mínimo es {Dinero(MinimoSiguiente)}";
            decimal garantia = _garantias.Saldo(postor.Nombre);
            if (garantia < monto * PorcentajeGarantia)
                return $"la garantía ({Dinero(garantia)}) no cubre el {PorcentajeGarantia:P0} de la oferta";
            return null;
        }

        public void Cerrar(DateTime ahora)
        {
            if (ahora < _lote.Cierre)
                throw new InvalidOperationException($"Todavía no es la hora de cierre ({_lote.Cierre:HH:mm:ss}).");

            _lote.Cerrar();
            _adjudicaciones.Insertar(_lote);

            if (_lote.Estado == EstadoLote.Desierto)
            {
                AvisarObservadores(TipoAviso.Perdiste, "subasta desierta", ahora);
                return;
            }
            AvisarObservadores(TipoAviso.Ganaste, $"adjudicado a {Lider} por {Dinero(_lote.MejorOferta.Monto)}", ahora);
            foreach (Participante p in _participantes.Where(p => p.PuedeOfertar))
                Avisar(p, p.Nombre == Lider ? TipoAviso.Ganaste : TipoAviso.Perdiste,
                    $"{_lote.Descripcion} por {Dinero(_lote.MejorOferta.Monto)}", ahora);
        }

        private static void Avisar(Participante p, TipoAviso tipo, string mensaje, DateTime ahora) => p.Recibir(tipo, mensaje, ahora);

        private void AvisarObservadores(TipoAviso tipo, string mensaje, DateTime ahora)
        {
            foreach (Participante p in _participantes.Where(p => !p.PuedeOfertar))
                p.Recibir(tipo, mensaje, ahora);
        }

        private static string Dinero(decimal monto) => monto.ToString("C0", System.Globalization.CultureInfo.GetCultureInfo("es-AR"));
    }
}
