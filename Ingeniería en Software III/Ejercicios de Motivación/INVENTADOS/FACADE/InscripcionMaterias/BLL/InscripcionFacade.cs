using System;
using System.Collections.Generic;
using System.Linq;
using BLL.Subsistemas;
using Domain;
using Services;

namespace BLL
{
    /// <summary>
    /// FACADE: la única puerta de entrada que necesita la UI para inscribir o dar de baja.
    /// Coordina seis subsistemas en el orden correcto: primero valida todo (juntando TODOS los motivos),
    /// después reserva cupos, registra, y si algo falla a mitad de camino deshace lo hecho.
    /// Los subsistemas siguen siendo públicos: otro módulo (por ejemplo, Tesorería) los puede usar directo.
    /// </summary>
    public class InscripcionFacade
    {
        private readonly LegajoBLL _legajos = new LegajoBLL();
        private readonly TesoreriaBLL _tesoreria = new TesoreriaBLL();
        private readonly CorrelatividadBLL _correlativas = new CorrelatividadBLL();
        private readonly HorarioBLL _horarios = new HorarioBLL();
        private readonly CupoBLL _cupos = new CupoBLL();
        private readonly RegistroInscripcionBLL _registro;
        private readonly INotificador _notificador;

        public InscripcionFacade(GeneradorComprobantes comprobantes, INotificador notificador)
        {
            _registro = new RegistroInscripcionBLL(comprobantes);
            _notificador = notificador ?? throw new ArgumentNullException(nameof(notificador));
        }

        public ResultadoInscripcion Inscribir(int legajo, params string[] codigosComision)
        {
            var motivos = new List<string>();

            // 1. Datos básicos
            Alumno alumno = _legajos.Obtener(legajo);
            if (alumno == null)
                return ResultadoInscripcion.Rechazada(new[] { $"no existe el legajo {legajo}" });
            if (codigosComision == null || codigosComision.Length == 0)
                return ResultadoInscripcion.Rechazada(new[] { "no se pidió ninguna comisión" });

            var comisiones = new List<Comision>();
            foreach (string codigo in codigosComision)
            {
                Comision c = _cupos.Obtener(codigo);
                if (c == null) motivos.Add($"no existe la comisión {codigo}");
                else comisiones.Add(c);
            }

            // 2. Validaciones de cada subsistema: se juntan todas para informar de una vez
            Agregar(motivos, _legajos.ValidarRegular(alumno));
            Agregar(motivos, _tesoreria.ValidarDeuda(legajo));
            foreach (Comision c in comisiones)
            {
                Agregar(motivos, _correlativas.ValidarCorrelativas(alumno, c.Materia));
                Agregar(motivos, _cupos.ValidarCupo(c));
            }
            motivos.AddRange(_horarios.ValidarMateriaRepetida(legajo, comisiones));
            motivos.AddRange(_horarios.ValidarSuperposicion(legajo, comisiones));

            if (motivos.Count > 0)
                return ResultadoInscripcion.Rechazada(motivos);

            // 3. Efectos: todo o nada
            var hechas = new List<Inscripcion>();
            try
            {
                foreach (Comision c in comisiones)
                {
                    _cupos.Reservar(c);
                    hechas.Add(_registro.Registrar(legajo, c));
                }
            }
            catch (InvalidOperationException ex)
            {
                foreach (Inscripcion i in hechas)
                {
                    _registro.Eliminar(legajo, i.Comision.Codigo);
                    _cupos.Liberar(i.Comision);
                }
                return ResultadoInscripcion.Rechazada(new[] { "se deshizo la inscripción: " + ex.Message });
            }

            // 4. Aviso al alumno
            _notificador.Enviar(alumno.Email, "Inscripción confirmada",
                string.Join("; ", hechas.Select(i => $"{i.Comision.Materia.Nombre} {i.Comision.Horario} [{i.Comprobante}]")));

            return ResultadoInscripcion.Ok(hechas.Select(i => i.Comprobante));
        }

        public ResultadoInscripcion DarDeBaja(int legajo, string codigoComision)
        {
            Alumno alumno = _legajos.Obtener(legajo);
            Comision comision = _cupos.Obtener(codigoComision);
            if (alumno == null || comision == null || !_registro.Eliminar(legajo, codigoComision))
                return ResultadoInscripcion.Rechazada(new[] { $"el legajo {legajo} no está inscripto en {codigoComision}" });

            _cupos.Liberar(comision);
            _notificador.Enviar(alumno.Email, "Baja confirmada", $"{comision.Materia.Nombre} ({comision.Codigo})");
            return ResultadoInscripcion.Ok(Enumerable.Empty<string>());
        }

        public IReadOnlyList<Comision> Oferta() => _cupos.Listar();

        private static void Agregar(List<string> motivos, string motivo)
        {
            if (motivo != null) motivos.Add(motivo);
        }
    }
}
