using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Datos;
using Entidades;

namespace Negocio
{
    public class TurnoNegocio
    {
        private readonly TurnoDatos dao = new TurnoDatos();
        private readonly MedicoDatos medicoDao = new MedicoDatos();
        private readonly PacienteDatos pacienteDao = new PacienteDatos();

        public int ObtenerCantidadTurnos()
        {
            return dao.ObtenerCantidadRegistros();
        }

        public bool EsIdValido(int id)
        {
            return id > 0;
        }

        // los legajos se cargan como "MP-001", "MP-002", etc. el ">=10" original era un
        // copy-paste del chequeo de DNI y nunca iba a dar true con un legajo real
        public bool EsLegajoValido(string legajo)
        {
            return !string.IsNullOrWhiteSpace(legajo) && legajo.Trim().Length >= 4 && legajo.Trim().Length <= 10;
        }

        public bool DarDeBaja(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            Turno turno = dao.ObtenerPorId(id);
            if (turno == null)
            {
                return false;
            }

            if (turno.IdEstadoTurno != 1)
            {
                throw new ArgumentException("Solo se pueden dar de baja turnos en estado Pendiente.");
            }

            return dao.BajaLogica(id) > 0;
        }

        public List<Turno> Listar(string texto, int idEspecialidad, string legajo, byte idEstadoTurno, DateTime? desde, DateTime? hasta)
        {
            return dao.Listar(texto, idEspecialidad, legajo, idEstadoTurno, desde, hasta);
        }

        public Turno ObtenerPorId(int idTurno)
        {
            if (idTurno <= 0)
            {
                return null;
            }

            return dao.ObtenerPorId(idTurno);
        }

        public List<FranjaHoraria> ObtenerAgendaDia(string legajo, DateTime fecha)
        {
            if (!EsLegajoValido(legajo))
            {
                return new List<FranjaHoraria>();
            }

            return dao.ObtenerAgendaDia(legajo, fecha);
        }

        public List<TimeSpan> ObtenerHorariosDisponibles(string legajo, DateTime fecha)
        {
            if (!EsLegajoValido(legajo))
            {
                return new List<TimeSpan>();
            }

            return dao.ObtenerHorariosDisponibles(legajo, fecha);
        }

        public int Alta(Turno turno)
        {
            ValidarTurno(turno);

            List<TimeSpan> disponibles = dao.ObtenerHorariosDisponibles(turno.Legajo, turno.Fecha);

            if (!disponibles.Contains(turno.Hora))
            {
                throw new ArgumentException("El horario seleccionado ya no está disponible. Elija otro.", nameof(turno));
            }

            MedicoEdicion medico = medicoDao.ObtenerPorLegajo(turno.Legajo);
            if(medico == null)
            {
                throw new ArgumentException("El medico seleccionado no existe o se encuentra inactivo.", nameof(turno));
            }
            if(medico.IdEspecialidad != turno.IdEspecialidad)
            {
                throw new ArgumentException("El medico seleccionado no pertenece a la especialidad seleccionada.", nameof(turno));
            }

            try
            {
                return dao.Alta(turno);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new ArgumentException("El médico ya tiene un turno asignado en esa fecha y horario.", nameof(turno));
            }
        }

        private void ValidarTurno(Turno turno)
        {

            if (turno == null)
            {
                throw new ArgumentNullException(nameof(turno));
            }

            if (!EsLegajoValido(turno.Legajo))
            {
                throw new ArgumentException("Seleccione un médico.", nameof(turno));
            }

            if (turno.IdEspecialidad <= 0)
            {
                throw new ArgumentException("Seleccione una especialidad.", nameof(turno));
            }

            if (turno.IdPaciente <= 0)
            {
                throw new ArgumentException("Seleccione un paciente.", nameof(turno));
            }

            if (!pacienteDao.ExistePacienteActivo(turno.IdPaciente))
            {
                throw new ArgumentException("El paciente seleccionado no existe o está inactivo.", nameof(turno));
            }

            if (turno.Fecha.Date < DateTime.Today)
            {
                throw new ArgumentException("La fecha del turno no puede ser anterior a hoy.", nameof(turno));
            }

            // Para el dia de hoy tampoco se puede asignar un horario que ya paso
            if (turno.Fecha.Date == DateTime.Today && turno.Hora < DateTime.Now.TimeOfDay)
            {
                throw new ArgumentException("No se puede asignar un horario que ya pasó para el día de hoy.", nameof(turno));
            }
        }

        // idEspecialidad en 0 = informe de todas las especialidades juntas
        public InformeAsistencia ObtenerInformeAsistencia(DateTime fechaDesde, DateTime fechaHasta, int idEspecialidad)
        {
            if (fechaDesde.Date > fechaHasta.Date)
            {
                throw new ArgumentException("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.");
            }

            return dao.ObtenerInformeAsistencia(fechaDesde, fechaHasta, idEspecialidad);
        }

        public List<InformeEspecialidad> ObtenerInformePorEspecialidad(DateTime fechaDesde, DateTime fechaHasta, int idEspecialidad)
        {
            if (fechaDesde.Date > fechaHasta.Date)
            {
                throw new ArgumentException("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.");
            }

            return dao.ObtenerInformePorEspecialidad(fechaDesde, fechaHasta, idEspecialidad);
        }

        public bool RegistrarAsistencia(int idTurno, string legajo, int idEstadoTurno, string observacion)
        {
            if (idTurno <= 0 || !EsLegajoValido(legajo))
            {
                return false;
            }

            if (idEstadoTurno != 2 && idEstadoTurno != 3)
            {
                throw new ArgumentException("El estado del turno debe ser Presente (2) o Ausente (3).");
            }

            if (idEstadoTurno == 2 && string.IsNullOrWhiteSpace(observacion))
            {
                throw new ArgumentException("Debe ingresar una observación de consulta para los turnos presentes.");
            }

            Turno turno = dao.ObtenerPorId(idTurno);
            if(turno == null)
            {
                return false;
            }

            if (turno.IdEstadoTurno != 1)
            {
                throw new ArgumentException("El turno ya tiene la asistencia registrada.");
            }

            if(turno.Fecha.Date > DateTime.Today)
            {
                throw new ArgumentException("No se puede registrar una asistencia para un turno que aún no ha ocurrido.");
            }

            if (turno.Fecha.Date == DateTime.Today && turno.Hora > DateTime.Now.TimeOfDay)
            {
                throw new ArgumentException("No se puede registrar una asistencia para un turno que aún no ha ocurrido.");
            }

            string obsFinal = idEstadoTurno == 2 ? observacion.Trim() : null;

            return dao.RegistrarAsistencia(idTurno, legajo, idEstadoTurno, obsFinal) > 0;
        }
    }
}