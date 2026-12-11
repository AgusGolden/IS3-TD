using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using DAL;
using Services.Bitacora;
using Services.Configuracion;
using Services.Sesion;

namespace BLL
{
    /// <summary>
    /// Ninguna operación recibe "quién la hace": lo obtiene del SessionManager.
    /// Los permisos son regla de negocio, por eso se validan acá y no en la UI.
    /// </summary>
    public class TurnoBLL
    {
        private readonly TurnoDAL _dal = new TurnoDAL();

        public Turno Asignar(Paciente paciente, string medico, DateTime inicio)
        {
            Usuario actual = Exigir(Rol.Recepcionista, Rol.Administrador);
            ConfiguracionClinica cfg = ConfiguracionClinica.Instancia;
            DateTime fin = inicio.AddMinutes(cfg.DuracionTurnoMinutos);

            if (inicio.Hour < cfg.HoraApertura || fin > inicio.Date.AddHours(cfg.HoraCierre))
                throw new InvalidOperationException($"La clínica atiende de {cfg.HoraApertura} a {cfg.HoraCierre} h.");
            if (_dal.ObtenerPorMedico(medico).Any(t => t.SeSuperponeCon(inicio, fin)))
                throw new InvalidOperationException($"{medico} ya tiene un turno que se superpone con las {inicio:HH:mm}.");

            var turno = new Turno(_dal.ProximoId(), paciente, medico, inicio, cfg.DuracionTurnoMinutos, actual.NombreUsuario);
            _dal.Insertar(turno);
            Bitacora.Instancia.Registrar($"Turno {turno.Id} asignado a {paciente.Nombre} con {medico} a las {inicio:HH:mm}.");
            return turno;
        }

        public void Atender(int idTurno)
        {
            Usuario actual = Exigir(Rol.Medico);
            Turno turno = Obtener(idTurno);
            if (turno.Medico != actual.NombreUsuario)
                throw new UnauthorizedAccessException($"El turno {idTurno} es de {turno.Medico}: solo lo puede atender ese médico.");
            turno.MarcarAtendido();
            Bitacora.Instancia.Registrar($"Turno {idTurno} atendido.");
        }

        public void Cancelar(int idTurno)
        {
            Exigir(Rol.Recepcionista, Rol.Administrador);
            Obtener(idTurno).Cancelar();
            Bitacora.Instancia.Registrar($"Turno {idTurno} cancelado.");
        }

        /// <summary>Un médico ve su agenda; recepción y administración pueden ver la de cualquiera.</summary>
        public IEnumerable<Turno> Agenda(string medico)
        {
            Usuario actual = SessionManager.Instancia.UsuarioRequerido();
            if (actual.Rol == Rol.Medico && actual.NombreUsuario != medico)
                throw new UnauthorizedAccessException("Un médico solo puede consultar su propia agenda.");
            return _dal.ObtenerPorMedico(medico);
        }

        private Turno Obtener(int id)
            => _dal.ObtenerPorId(id) ?? throw new KeyNotFoundException($"No existe el turno {id}.");

        private static Usuario Exigir(params Rol[] roles)
        {
            Usuario actual = SessionManager.Instancia.UsuarioRequerido();
            if (!roles.Contains(actual.Rol))
            {
                Bitacora.Instancia.Registrar("Acceso denegado a una operación de turnos.");
                throw new UnauthorizedAccessException(
                    $"Un {actual.Rol} no puede hacer esta operación (requiere: {string.Join(" o ", roles)}).");
            }
            return actual;
        }
    }
}
