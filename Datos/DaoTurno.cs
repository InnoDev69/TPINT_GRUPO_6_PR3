using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Entidades;

namespace Datos
{
    public class DaoTurno
    {
        public int ObtenerCantidadRegistros()
        {
            const string sql = "SELECT COUNT(*) FROM Turnos WHERE EstadoRegistro = 1;";
            return Convert.ToInt32(AccesoDatos.Escalar(sql));
        }

        public int BajaLogica(int id)
        {
            const string consulta = @"UPDATE Turnos
                               SET EstadoRegistro = 0
                               WHERE IdTurno = @IdTurno
                               AND EstadoRegistro = 1;";
            return AccesoDatos.Ejecutar(consulta, new SqlParameter("@IdTurno", id));
        }

        // el texto busca por DNI, nombre o apellido del paciente. idEspecialidad, legajo e
        // idEstadoTurno en 0/vacio significan "sin filtro". desde/hasta son opcionales.
        public List<Turno> Listar(string texto, int idEspecialidad, string legajo, byte idEstadoTurno, DateTime? desde, DateTime? hasta)
        {
            var sql = new StringBuilder(@"
                SELECT  t.IdTurno,
                        t.Fecha,
                        t.Hora,
                        t.Legajo,
                        perMed.Apellido + ', ' + perMed.Nombre AS Medico,
                        t.IdEspecialidad,
                        esp.Descripcion AS Especialidad,
                        t.IdPaciente,
                        perPac.DNI,
                        perPac.Apellido + ', ' + perPac.Nombre AS Paciente,
                        t.IdEstadoTurno,
                        est.Descripcion AS EstadoTurno,
                        t.Observacion
                FROM    Turnos t
                        INNER JOIN Medicos m          ON m.Legajo = t.Legajo
                        INNER JOIN Personas perMed    ON perMed.IdPersona = m.IdPersona
                        INNER JOIN Especialidades esp ON esp.IdEspecialidad = t.IdEspecialidad
                        INNER JOIN Pacientes pac      ON pac.IdPaciente = t.IdPaciente
                        INNER JOIN Personas perPac    ON perPac.IdPersona = pac.IdPersona
                        INNER JOIN EstadosTurno est   ON est.IdEstadoTurno = t.IdEstadoTurno
                WHERE   t.EstadoRegistro = 1
            ");

            var parametros = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                sql.Append(" AND (perPac.DNI LIKE @texto OR perPac.Nombre LIKE @texto OR perPac.Apellido LIKE @texto)");
                parametros.Add(new SqlParameter("@texto", SqlDbType.VarChar, 150) { Value = "%" + texto.Trim() + "%" });
            }

            if (idEspecialidad > 0)
            {
                sql.Append(" AND t.IdEspecialidad = @idEspecialidad");
                parametros.Add(new SqlParameter("@idEspecialidad", SqlDbType.Int) { Value = idEspecialidad });
            }

            if (!string.IsNullOrWhiteSpace(legajo))
            {
                sql.Append(" AND t.Legajo = @legajo");
                parametros.Add(new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() });
            }

            if (idEstadoTurno > 0)
            {
                sql.Append(" AND t.IdEstadoTurno = @idEstadoTurno");
                parametros.Add(new SqlParameter("@idEstadoTurno", SqlDbType.TinyInt) { Value = idEstadoTurno });
            }

            if (desde.HasValue)
            {
                sql.Append(" AND t.Fecha >= @desde");
                parametros.Add(new SqlParameter("@desde", SqlDbType.Date) { Value = desde.Value.Date });
            }

            if (hasta.HasValue)
            {
                sql.Append(" AND t.Fecha <= @hasta");
                parametros.Add(new SqlParameter("@hasta", SqlDbType.Date) { Value = hasta.Value.Date });
            }

            sql.Append(" ORDER BY t.Fecha, t.Hora;");

            return AccesoDatos.Listar(sql.ToString(), dr => MapearTurno(dr), parametros.ToArray());
        }

        public Turno ObtenerPorId(int idTurno)
        {
            const string sql = @"
                SELECT  t.IdTurno,
                        t.Fecha,
                        t.Hora,
                        t.Legajo,
                        perMed.Apellido + ', ' + perMed.Nombre AS Medico,
                        t.IdEspecialidad,
                        esp.Descripcion AS Especialidad,
                        t.IdPaciente,
                        perPac.DNI,
                        perPac.Apellido + ', ' + perPac.Nombre AS Paciente,
                        t.IdEstadoTurno,
                        est.Descripcion AS EstadoTurno,
                        t.Observacion
                FROM    Turnos t
                        INNER JOIN Medicos m          ON m.Legajo = t.Legajo
                        INNER JOIN Personas perMed    ON perMed.IdPersona = m.IdPersona
                        INNER JOIN Especialidades esp ON esp.IdEspecialidad = t.IdEspecialidad
                        INNER JOIN Pacientes pac      ON pac.IdPaciente = t.IdPaciente
                        INNER JOIN Personas perPac    ON perPac.IdPersona = pac.IdPersona
                        INNER JOIN EstadosTurno est   ON est.IdEstadoTurno = t.IdEstadoTurno
                WHERE   t.IdTurno = @idTurno;";

            List<Turno> lista = AccesoDatos.Listar(sql, dr => MapearTurno(dr),
                new SqlParameter("@idTurno", SqlDbType.Int) { Value = idTurno });

            return lista.Count > 0 ? lista[0] : null;
        }

        private static Turno MapearTurno(SqlDataReader dr)
        {
            return new Turno
            {
                IdTurno = Convert.ToInt32(dr["IdTurno"]),
                Fecha = Convert.ToDateTime(dr["Fecha"]),
                Hora = (TimeSpan)dr["Hora"],
                Legajo = dr["Legajo"].ToString(),
                Medico = dr["Medico"].ToString(),
                IdEspecialidad = Convert.ToInt32(dr["IdEspecialidad"]),
                Especialidad = dr["Especialidad"].ToString(),
                IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                DNI = dr["DNI"].ToString(),
                Paciente = dr["Paciente"].ToString(),
                IdEstadoTurno = Convert.ToByte(dr["IdEstadoTurno"]),
                EstadoTurno = dr["EstadoTurno"].ToString(),
                Observacion = dr["Observacion"] == DBNull.Value ? null : dr["Observacion"].ToString()
            };
        }

        public List<FranjaHoraria> ObtenerAgendaDia(string legajo, DateTime fecha)
        {
            int idDia = (int)fecha.DayOfWeek;

            const string sqlRangos = @"
                SELECT HoraDesde, HoraHasta
                FROM   MedicosHorarios
                WHERE  Legajo = @legajo AND IdDia = @idDia
                ORDER BY HoraDesde;";

            List<TimeSpan[]> rangos = AccesoDatos.Listar(sqlRangos,
                dr => new[] { (TimeSpan)dr["HoraDesde"], (TimeSpan)dr["HoraHasta"] },
                new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() },
                new SqlParameter("@idDia", SqlDbType.TinyInt) { Value = idDia });

            const string sqlOcupados = @"
                SELECT  t.Hora,
                        per.Apellido + ', ' + per.Nombre AS Paciente,
                        est.Descripcion AS Estado
                FROM    Turnos t
                        INNER JOIN Pacientes pac    ON pac.IdPaciente = t.IdPaciente
                        INNER JOIN Personas per     ON per.IdPersona = pac.IdPersona
                        INNER JOIN EstadosTurno est ON est.IdEstadoTurno = t.IdEstadoTurno
                WHERE   t.Legajo = @legajo AND t.Fecha = @fecha AND t.EstadoRegistro = 1;";

            List<FranjaHoraria> ocupados = AccesoDatos.Listar(sqlOcupados, dr => new FranjaHoraria
            {
                Hora = (TimeSpan)dr["Hora"],
                Disponible = false,
                Paciente = dr["Paciente"].ToString(),
                Estado = dr["Estado"].ToString()
            },
            new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() },
            new SqlParameter("@fecha", SqlDbType.Date) { Value = fecha.Date });

            var agenda = new List<FranjaHoraria>();

            foreach (TimeSpan[] rango in rangos)
            {
                for (TimeSpan hora = rango[0]; hora < rango[1]; hora = hora.Add(TimeSpan.FromHours(1)))
                {
                    FranjaHoraria ocupado = ocupados.Find(o => o.Hora == hora);
                    agenda.Add(ocupado ?? new FranjaHoraria { Hora = hora, Disponible = true, Paciente = "Disponible", Estado = "Libre" });
                }
            }

            return agenda;
        }

        public List<TimeSpan> ObtenerHorariosDisponibles(string legajo, DateTime fecha)
        {
            var disponibles = new List<TimeSpan>();

            foreach (FranjaHoraria franja in ObtenerAgendaDia(legajo, fecha))
            {
                if (franja.Disponible)
                {
                    disponibles.Add(franja.Hora);
                }
            }

            return disponibles;
        }

        public int Alta(Turno turno)
        {
            const string sql = @"
                INSERT INTO Turnos (Legajo, IdPaciente, IdEspecialidad, Fecha, Hora, Observacion)
                VALUES (@legajo, @idPaciente, @idEspecialidad, @fecha, @hora, @observacion);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object resultado = AccesoDatos.Escalar(sql,
                new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = turno.Legajo.Trim() },
                new SqlParameter("@idPaciente", SqlDbType.Int) { Value = turno.IdPaciente },
                new SqlParameter("@idEspecialidad", SqlDbType.Int) { Value = turno.IdEspecialidad },
                new SqlParameter("@fecha", SqlDbType.Date) { Value = turno.Fecha.Date },
                new SqlParameter("@hora", SqlDbType.Time) { Value = turno.Hora },
                new SqlParameter("@observacion", SqlDbType.VarChar, 300) { Value = (object)turno.Observacion ?? DBNull.Value });

            return Convert.ToInt32(resultado);
        }
    }
}