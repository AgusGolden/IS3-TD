using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Componentes;

namespace BLL.Builders
{
    /// <summary>Reglas de negocio del armado. Junta TODOS los problemas en un solo mensaje.</summary>
    public static class ValidadorCompatibilidad
    {
        public const decimal MargenFuente = 1.3m;   // la fuente debe superar el consumo en un 30 %

        public static void Validar(Procesador cpu, PlacaMadre placa, IList<ModuloMemoria> memorias,
            IList<Almacenamiento> discos, PlacaVideo video, Fuente fuente, Gabinete gabinete)
        {
            var errores = new List<string>();

            if (cpu == null) errores.Add("falta el procesador");
            if (placa == null) errores.Add("falta la placa madre");
            if (memorias.Count == 0) errores.Add("falta al menos un módulo de memoria");
            if (discos.Count == 0) errores.Add("falta al menos un disco");
            if (fuente == null) errores.Add("falta la fuente");
            if (gabinete == null) errores.Add("falta el gabinete");

            if (cpu != null && placa != null && cpu.Socket != placa.Socket)
                errores.Add($"el socket del procesador ({cpu.Socket}) no coincide con el de la placa ({placa.Socket})");
            if (placa != null)
            {
                foreach (ModuloMemoria m in memorias.Where(m => m.Tipo != placa.TipoMemoria).Distinct())
                    errores.Add($"la memoria {m.Codigo} es {m.Tipo} y la placa usa {placa.TipoMemoria}");
                if (memorias.Count > placa.SlotsMemoria)
                    errores.Add($"hay {memorias.Count} módulos de memoria y la placa tiene {placa.SlotsMemoria} ranuras");
            }
            if (gabinete != null && discos.Count > gabinete.BahiasAlmacenamiento)
                errores.Add($"hay {discos.Count} discos y el gabinete tiene {gabinete.BahiasAlmacenamiento} bahías");
            if (cpu != null && !cpu.GraficaIntegrada && video == null)
                errores.Add($"el {cpu.Descripcion} no tiene gráfica integrada: hace falta una placa de video");

            if (fuente != null)
            {
                int consumo = new Componente[] { cpu, placa, video, gabinete }.Where(c => c != null).Sum(c => c.ConsumoWatts)
                              + memorias.Sum(m => m.ConsumoWatts) + discos.Sum(d => d.ConsumoWatts);
                int requerido = (int)Math.Ceiling(consumo * MargenFuente);
                if (fuente.PotenciaWatts < requerido)
                    errores.Add($"la fuente de {fuente.PotenciaWatts} W no alcanza (consumo {consumo} W + 30 % = {requerido} W)");
            }

            if (errores.Count > 0)
                throw new InvalidOperationException("Equipo incompatible: " + string.Join("; ", errores) + ".");
        }
    }
}
