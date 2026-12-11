using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DAL;
using Domain.Compras;
using Domain.Expresiones;
using Services.Parser;

namespace BLL
{
    /// <summary>
    /// CLIENTE del Interpreter: parsea cada regla UNA vez (el árbol queda en caché) y después
    /// la interpreta contra el contexto de cada compra.
    /// Reglas de negocio: las acumulables se suman; de las no acumulables se toma la mejor;
    /// el descuento total tiene un tope.
    /// </summary>
    public class MotorPromociones
    {
        public const decimal TopeDescuento = 0.35m;

        public static readonly string[] Variables =
            { "total", "cantidad_items", "categorias", "es_socio", "provincia", "medio_pago", "dia" };

        private readonly ReglaDAL _dal = new ReglaDAL();
        private readonly ParserReglas _parser = new ParserReglas(Variables);
        private readonly List<Tuple<ReglaPromocion, IExpresion>> _compiladas = new List<Tuple<ReglaPromocion, IExpresion>>();
        private readonly List<string> _erroresDeCarga = new List<string>();

        public MotorPromociones()
        {
            foreach (ReglaPromocion regla in _dal.ObtenerTodas())
            {
                try
                {
                    _compiladas.Add(Tuple.Create(regla, _parser.Parsear(regla.Condicion)));
                }
                catch (ErrorSintaxis ex)
                {
                    _erroresDeCarga.Add($"{regla.Nombre}: {ex.Message}");
                }
            }
        }

        public IReadOnlyList<string> ErroresDeCarga => _erroresDeCarga;

        public IEnumerable<Tuple<ReglaPromocion, IExpresion>> Reglas => _compiladas;

        /// <summary>Valida la sintaxis ANTES de guardar: una regla mal escrita nunca llega a la base.</summary>
        public void AgregarRegla(string nombre, string condicion, decimal descuento, bool acumulable)
        {
            if (descuento <= 0 || descuento > TopeDescuento)
                throw new ArgumentException($"El descuento debe estar entre 0 % y {TopeDescuento:P0}.");
            IExpresion arbol;
            try
            {
                arbol = _parser.Parsear(condicion);
            }
            catch (ErrorSintaxis ex)
            {
                throw new ArgumentException($"Condición inválida: {ex.Message}", ex);
            }
            var regla = new ReglaPromocion(nombre, condicion, descuento, acumulable);
            _dal.Insertar(regla);
            _compiladas.Add(Tuple.Create(regla, arbol));
        }

        public ResultadoPromociones Evaluar(Compra compra)
        {
            Contexto contexto = CrearContexto(compra);
            var aplicadas = new List<ReglaPromocion>();
            var avisos = new List<string>();

            foreach (Tuple<ReglaPromocion, IExpresion> r in _compiladas)
            {
                try
                {
                    if (r.Item2.Interpretar(contexto) is bool cumple)
                    {
                        if (cumple) aplicadas.Add(r.Item1);
                    }
                    else
                    {
                        avisos.Add($"'{r.Item1.Nombre}' no da verdadero/falso: se ignora");
                    }
                }
                catch (ErrorEvaluacion ex)
                {
                    avisos.Add($"'{r.Item1.Nombre}' no se pudo evaluar: {ex.Message}");
                }
            }

            decimal acumulables = aplicadas.Where(a => a.Acumulable).Sum(a => a.Descuento);
            ReglaPromocion mejor = aplicadas.Where(a => !a.Acumulable).OrderByDescending(a => a.Descuento).FirstOrDefault();
            if (mejor != null)
                aplicadas.RemoveAll(a => !a.Acumulable && a != mejor);   // solo queda la mejor no acumulable

            decimal descuento = Math.Min(TopeDescuento, acumulables + (mejor?.Descuento ?? 0m));
            if (acumulables + (mejor?.Descuento ?? 0m) > TopeDescuento)
                avisos.Add($"el descuento se limitó al tope de {TopeDescuento:P0}");

            return new ResultadoPromociones(compra.Total, aplicadas, avisos, descuento);
        }

        private static Contexto CrearContexto(Compra compra)
            => new Contexto()
                .Con("total", compra.Total)
                .Con("cantidad_items", (decimal)compra.Items.Sum(i => i.Cantidad))
                .Con("categorias", new HashSet<string>(compra.Items.Select(i => i.Categoria), StringComparer.OrdinalIgnoreCase))
                .Con("es_socio", compra.EsSocio)
                .Con("provincia", compra.Provincia)
                .Con("medio_pago", compra.MedioPago)
                .Con("dia", CultureInfo.GetCultureInfo("es-AR").DateTimeFormat.GetDayName(compra.Fecha.DayOfWeek));
    }
}
