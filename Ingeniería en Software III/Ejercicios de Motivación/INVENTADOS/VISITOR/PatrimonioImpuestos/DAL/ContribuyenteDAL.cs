using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using Domain.Bienes;

namespace DAL
{
    public class ContribuyenteDAL
    {
        private static readonly List<Contribuyente> _tabla = new List<Contribuyente>
        {
            new Contribuyente("20-28111222-3", "Laura Méndez", new Bien[]
            {
                new Inmueble("Casa en Rosario (vivienda)", "16-03-112233", 180000000m, casaHabitacion: true),
                new Inmueble("Departamento alquilado", "16-03-445566", 95000000m, casaHabitacion: false),
                new Automotor("Auto familiar", "AF123BC", 2022, 28000000m),
                new CuentaBancaria("Caja de ahorro en pesos", "Banco del Sur", Moneda.ARS, 6000000m, enElPais: true),
                new CuentaBancaria("Caja de ahorro en dólares", "Banco del Sur", Moneda.USD, 40000m, enElPais: true),
                new PlazoFijo("Plazo fijo en pesos", 20000000m, 0.35m, new DateTime(2026, 11, 1), new DateTime(2027, 1, 30)),
                new TenenciaAcciones("Acciones Andes Energía", "ANDES", 5000, 3200m, Moneda.ARS, emisorArgentino: true),
                new TenenciaAcciones("Acciones Globex (exterior)", "GLBX", 1000, 150m, Moneda.USD, emisorArgentino: false),
            }),
            new Contribuyente("27-33444555-6", "Martín Quiroga", new Bien[]
            {
                new Inmueble("Casa en Mendoza (vivienda)", "M-998877", 420000000m, casaHabitacion: true),
                new Inmueble("Lote en la costa", "", 60000000m, casaHabitacion: false),           // sin partida
                new Automotor("Camioneta", "AB12", 2027, 45000000m),                                // dominio y modelo inválidos
                new CuentaBancaria("Cuenta en el exterior", "Global Bank", Moneda.USD, 250000m, enElPais: false),
                new PlazoFijo("Plazo fijo mal cargado", 10000000m, 0.30m, new DateTime(2027, 2, 1), new DateTime(2027, 3, 1)),
                new TenenciaAcciones("Acciones sin cotización", "XYZ", 100, 0m, Moneda.ARS, emisorArgentino: true),
            }),
            new Contribuyente("23-30999888-4", "Sofía Paz", new Bien[]
            {
                new Inmueble("Departamento en CABA (vivienda)", "C-554433", 300000000m, casaHabitacion: true),
                new CuentaBancaria("Cuenta de inversión en el exterior", "Global Bank", Moneda.USD, 1000000m, enElPais: false),
            }),
        };

        public IReadOnlyList<Contribuyente> ObtenerTodos() => _tabla.ToList();
    }
}
