using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Datos
{
    public class PacienteDatos
    {
        public int ObtenerCantidadRegistros()
        {
            const string sql = "SELECT COUNT(*) FROM Pacientes WHERE EstadoRegistro = 1;";
            return Convert.ToInt32(AccesoDatos.Escalar(sql));
        }

        // texto: busca por DNI, nombre, apellido o correo.
        // idProvincia / idLocalidad 0 significa "sin filtro".
        // sexo: 'M', 'F', 'O' o null/"" para "Todos".
        public List<PacienteListado> Listar(string texto, int idProvincia, int idLocalidad, string sexo)
        {
            var sql = new StringBuilder(@"
                SELECT  pac.IdPaciente,
                        per.DNI,
                        per.Apellido + ', ' + per.Nombre AS Paciente,
                        CASE per.Sexo
                            WHEN 'F' THEN 'Femenino'
                            WHEN 'M' THEN 'Masculino'
                            WHEN 'X' THEN 'No Binario'
                            ELSE 'Otro'
                        END AS Sexo,
                        loc.NombreLocalidad AS Localidad,
                        prov.NombreProvincia AS Provincia,
                        per.Telefono,
                        per.Email AS Correo
                FROM    Pacientes pac
                        INNER JOIN Personas per    ON per.IdPersona = pac.IdPersona
                        INNER JOIN Localidades loc ON loc.IdLocalidad = per.IdLocalidad
                        INNER JOIN Provincias prov ON prov.IdProvincia = loc.IdProvincia
                WHERE   pac.EstadoRegistro = 1
                        AND per.EstadoRegistro = 1
            ");

            var parametros = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                sql.Append(" AND (per.DNI LIKE @texto OR per.Nombre LIKE @texto OR per.Apellido LIKE @texto OR per.Email LIKE @texto)");
                parametros.Add(new SqlParameter("@texto", "%" + texto.Trim() + "%"));
            }

            if (idProvincia > 0)
            {
                sql.Append(" AND prov.IdProvincia = @idProvincia");
                parametros.Add(new SqlParameter("@idProvincia", idProvincia));
            }

            if (idLocalidad > 0)
            {
                sql.Append(" AND loc.IdLocalidad = @idLocalidad");
                parametros.Add(new SqlParameter("@idLocalidad", idLocalidad));
            }

            if (!string.IsNullOrWhiteSpace(sexo))
            {
                sql.Append(" AND per.Sexo = @sexo");
                parametros.Add(new SqlParameter("@sexo", sexo));
            }

            sql.Append(" ORDER BY per.Apellido, per.Nombre;");

            return AccesoDatos.Listar(sql.ToString(), dr => new PacienteListado
            {
                IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                DNI = dr["DNI"].ToString(),
                Paciente = dr["Paciente"].ToString(),
                Sexo = dr["Sexo"].ToString(),
                Localidad = dr["Localidad"].ToString(),
                Provincia = dr["Provincia"].ToString(),
                Telefono = dr["Telefono"].ToString(),
                Correo = dr["Correo"].ToString()
            }, parametros.ToArray());
        }
        public bool ExistePacienteActivo(int idPaciente)
        {
            const string sql = "SELECT COUNT(*) FROM Pacientes WHERE IdPaciente = @idPaciente AND EstadoRegistro = 1;";
            int cantidad = Convert.ToInt32(AccesoDatos.Escalar(sql, new SqlParameter("@idPaciente", idPaciente)));
            return cantidad > 0;
        }

        public int DarDeBaja(string dni)
        {
            const string sqlTurnos = @"
                UPDATE t
                SET    t.EstadoRegistro = 0
                FROM   Turnos t
                       INNER JOIN Pacientes pac ON pac.IdPaciente = t.IdPaciente
                       INNER JOIN Personas per ON per.IdPersona = pac.IdPersona
                WHERE  per.DNI = @dni
                       AND pac.EstadoRegistro = 1
                       AND t.IdEstadoTurno = 1
                       AND t.EstadoRegistro = 1;";

            const string sqlPaciente = @"
                UPDATE pac
                SET    pac.EstadoRegistro = 0
                FROM   Pacientes pac
                       INNER JOIN Personas per ON per.IdPersona = pac.IdPersona
                WHERE  per.DNI = @dni
                       AND pac.EstadoRegistro = 1;";

            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(sqlTurnos, cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@dni", dni.Trim()));
                            cmd.ExecuteNonQuery();
                        }

                        int pacientes;
                        using (SqlCommand cmd = new SqlCommand(sqlPaciente, cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@dni", dni.Trim()));
                            pacientes = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return pacientes;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public Persona ObtenerPorDni(string dni)
        {
            const string sql = @"SELECT per.IdPersona,
                                        per.DNI,
                                        per.Nombre,
                                        per.Apellido,
                                        per.Sexo,
                                        per.Nacionalidad,
                                        per.FechaNacimiento,
                                        per.Direccion,
                                        per.IdLocalidad,
                                        per.Email,
                                        per.Telefono
                                FROM    Pacientes pac INNER JOIN Personas per ON per.IdPersona = pac.IdPersona
                                WHERE   per.DNI = @dni
                                        AND pac.EstadoRegistro = 1
                                        AND per.EstadoRegistro = 1;";

            List<Persona> lista = AccesoDatos.Listar(sql, dr => new Persona
            {
                IdPersona = Convert.ToInt32(dr["IdPersona"]),
                DNI = dr["DNI"].ToString(),
                Nombre = dr["Nombre"].ToString(),
                Apellido = dr["Apellido"].ToString(),
                Sexo = Convert.ToChar(dr["Sexo"]),
                Nacionalidad = dr["Nacionalidad"].ToString(),
                FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                Direccion = dr["Direccion"].ToString(),
                IdLocalidad = Convert.ToInt32(dr["IdLocalidad"]),
                Email = dr["Email"].ToString(),
                Telefono = dr["Telefono"].ToString()
            }, new SqlParameter("@dni", dni.Trim()));

            return lista.FirstOrDefault();
        }

        // true si ya existe una Persona (activa o no) con ese DNI. Lo usamos antes del alta
        // porque la tabla Personas tiene UQ_Personas_DNI: sin este chequeo previo, un DNI
        // repetido tira una SqlException de constraint en vez de un mensaje claro para el usuario.
        public bool ExisteDni(string dni)
        {
            const string sql = "SELECT COUNT(*) FROM Personas WHERE DNI = @dni;";
            int cantidad = Convert.ToInt32(AccesoDatos.Escalar(sql, new SqlParameter("@dni", dni.Trim())));
            return cantidad > 0;
        }

        // Busca un paciente dado de baja logica con ese DNI (para poder reactivarlo en vez de
        // rechazar el alta por "DNI repetido"). Si la persona es o fue medico no cuenta: ese DNI
        // sigue bloqueado. Devuelve el IdPersona del paciente dado de baja.
        public bool ObtenerPacienteInactivoPorDni(string dni, out int idPersona)
        {
            const string sql = @"SELECT per.IdPersona
                                 FROM   Personas per
                                        INNER JOIN Pacientes pac ON pac.IdPersona = per.IdPersona
                                 WHERE  per.DNI = @dni
                                        AND pac.EstadoRegistro = 0
                                        AND NOT EXISTS (SELECT 1 FROM Medicos m WHERE m.IdPersona = per.IdPersona);";

            List<int> lista = AccesoDatos.Listar(sql,
                dr => Convert.ToInt32(dr["IdPersona"]),
                new SqlParameter("@dni", dni.Trim()));

            if (lista.Count == 0)
            {
                idPersona = 0;
                return false;
            }

            idPersona = lista[0];
            return true;
        }

        // Reactivacion de un paciente dado de baja: actualiza los datos de la Persona con lo que
        // se cargo en el alta y vuelve a poner activos Personas y Pacientes, en una transaccion.
        // persona.IdPersona tiene que venir cargado. Devuelve el IdPaciente.
        public int Reactivar(Persona persona)
        {
            const string sqlPersona = @"
                UPDATE Personas
                SET    Nombre          = @nombre,
                       Apellido        = @apellido,
                       Sexo            = @sexo,
                       Nacionalidad    = @nacionalidad,
                       FechaNacimiento = @fechaNacimiento,
                       Direccion       = @direccion,
                       IdLocalidad     = @idLocalidad,
                       Email           = @email,
                       Telefono        = @telefono,
                       EstadoRegistro  = 1
                WHERE  IdPersona = @idPersona;";

            const string sqlPaciente = @"
                UPDATE Pacientes SET EstadoRegistro = 1 WHERE IdPersona = @idPersona;
                SELECT IdPaciente FROM Pacientes WHERE IdPersona = @idPersona;";

            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(sqlPersona, cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@nombre", persona.Nombre.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@apellido", persona.Apellido.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@sexo", persona.Sexo.ToString()));
                            cmd.Parameters.Add(new SqlParameter("@nacionalidad", persona.Nacionalidad.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@fechaNacimiento", persona.FechaNacimiento));
                            cmd.Parameters.Add(new SqlParameter("@direccion", persona.Direccion.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@idLocalidad", persona.IdLocalidad));
                            cmd.Parameters.Add(new SqlParameter("@email", persona.Email.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@telefono", persona.Telefono.Trim()));
                            cmd.Parameters.Add(new SqlParameter("@idPersona", persona.IdPersona));
                            cmd.ExecuteNonQuery();
                        }

                        int idPaciente;
                        using (SqlCommand cmd = new SqlCommand(sqlPaciente, cn, tx))
                        {
                            cmd.Parameters.Add(new SqlParameter("@idPersona", persona.IdPersona));
                            idPaciente = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        tx.Commit();
                        return idPaciente;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Alta de paciente = alta de Persona + alta de Pacientes (IdPersona), en una sola
        // transaccion. Devuelve el IdPaciente generado.
        public int Alta(Persona persona)
        {
            const string sqlPersona = @"
                INSERT INTO Personas (DNI, Nombre, Apellido, Sexo, Nacionalidad, FechaNacimiento, Direccion, IdLocalidad, Email, Telefono)
                VALUES (@dni, @nombre, @apellido, @sexo, @nacionalidad, @fechaNacimiento, @direccion, @idLocalidad, @email, @telefono);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parametrosPersona =
            {
                new SqlParameter("@dni", persona.DNI.Trim()),
                new SqlParameter("@nombre", persona.Nombre.Trim()),
                new SqlParameter("@apellido", persona.Apellido.Trim()),
                new SqlParameter("@sexo", persona.Sexo.ToString()),
                new SqlParameter("@nacionalidad", persona.Nacionalidad.Trim()),
                new SqlParameter("@fechaNacimiento", persona.FechaNacimiento),
                new SqlParameter("@direccion", persona.Direccion.Trim()),
                new SqlParameter("@idLocalidad", persona.IdLocalidad),
                new SqlParameter("@email", persona.Email.Trim()),
                new SqlParameter("@telefono", persona.Telefono.Trim())
            };

            const string sqlPaciente = @"
                INSERT INTO Pacientes (IdPersona)
                VALUES (@idPersona);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return AccesoDatos.InsertarConDependencia(
                sqlPersona,
                parametrosPersona,
                sqlPaciente,
                idPersona => new[] { new SqlParameter("@idPersona", idPersona) });
        }
                
        public int Modificar(Persona persona)
        {
            const string sql = @"UPDATE per
                                SET per.Nombre          = @nombre,
                                    per.Apellido        = @apellido,
                                    per.Sexo            = @sexo,
                                    per.Nacionalidad    = @nacionalidad,
                                    per.FechaNacimiento = @fechaNacimiento,
                                    per.Direccion       = @direccion,
                                    per.IdLocalidad     = @idLocalidad,
                                    per.Email           = @email,
                                    per.Telefono        = @telefono
                                FROM Personas per
                                     INNER JOIN Pacientes pac ON pac.IdPersona = per.IdPersona
                                WHERE per.DNI = @dni AND pac.EstadoRegistro = 1;";

            SqlParameter[] parametrosPersona =
            {
                new SqlParameter("@dni", persona.DNI.Trim()),
                new SqlParameter("@nombre", persona.Nombre.Trim()),
                new SqlParameter("@apellido", persona.Apellido.Trim()),
                new SqlParameter("@sexo", persona.Sexo.ToString()),
                new SqlParameter("@nacionalidad", persona.Nacionalidad.Trim()),
                new SqlParameter("@fechaNacimiento", persona.FechaNacimiento),
                new SqlParameter("@direccion", persona.Direccion.Trim()),
                new SqlParameter("@idLocalidad", persona.IdLocalidad),
                new SqlParameter("@email", persona.Email.Trim()),
                new SqlParameter("@telefono", persona.Telefono.Trim())
            };
            
            return AccesoDatos.Ejecutar(sql, parametrosPersona);
        }

        public int ObtenerCantidadPorMedico(string legajo)
        {
            const string sql = @"SELECT COUNT(DISTINCT t.IdPaciente)
                                FROM   Turnos t
                                       INNER JOIN Medicos m ON m.Legajo = t.Legajo
                                       INNER JOIN Pacientes pac ON pac.IdPaciente = t.IdPaciente
                                       INNER JOIN Personas per ON per.IdPersona = pac.IdPersona
                                WHERE  m.Legajo = @legajo
                                       AND t.EstadoRegistro = 1
                                       AND pac.EstadoRegistro = 1
                                       AND per.EstadoRegistro = 1;";
            return Convert.ToInt32(AccesoDatos.Escalar(sql, new SqlParameter("@legajo", legajo.Trim())));
        }
        public List<MisPacienteListado> ListarPorMedico(string legajo, string texto, DateTime? desde, DateTime? hasta)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                return new List<MisPacienteListado>();
            }

            const string sql = @"
                                SELECT  per.DNI,
                                        per.Apellido + ', ' + per.Nombre AS Paciente,
                                        CASE per.Sexo
                                            WHEN 'F' THEN 'Femenino'
                                            WHEN 'M' THEN 'Masculino'
                                            WHEN 'X' THEN 'No Binario'
                                            ELSE 'Otro'
                                        END AS Sexo,
                                        loc.NombreLocalidad AS Localidad,
                                        per.Telefono,
                                        MAX(CAST(t.Fecha AS DATETIME) + CAST(t.Hora AS DATETIME)) AS UltimoTurno
                                FROM    Turnos t
                                        INNER JOIN Pacientes pac   ON pac.IdPaciente = t.IdPaciente
                                        INNER JOIN Personas per    ON per.IdPersona = pac.IdPersona
                                        INNER JOIN Localidades loc ON loc.IdLocalidad = per.IdLocalidad
                                WHERE   t.Legajo = @legajo
                                        AND t.EstadoRegistro = 1
                                        AND pac.EstadoRegistro = 1
                                        AND per.EstadoRegistro = 1
                                        AND (@texto IS NULL
                                             OR per.DNI LIKE @texto
                                             OR per.Nombre LIKE @texto
                                             OR per.Apellido LIKE @texto)
                                GROUP BY per.DNI, per.Apellido, per.Nombre, per.Sexo, loc.NombreLocalidad, per.Telefono
                                HAVING (@desde IS NULL OR MAX(CAST(t.Fecha AS DATETIME) + CAST(t.Hora AS DATETIME)) >= @desde)
                                   AND (@hasta IS NULL OR MAX(CAST(t.Fecha AS DATETIME) + CAST(t.Hora AS DATETIME)) <  @hasta)
                                ORDER BY UltimoTurno DESC;";

            string filtroTexto = string.IsNullOrWhiteSpace(texto) ? null : "%" + texto.Trim() + "%";

            return AccesoDatos.Listar(sql, dr => new MisPacienteListado
            {
                DNI = dr["DNI"].ToString(),
                Paciente = dr["Paciente"].ToString(),
                Sexo = dr["Sexo"].ToString(),
                Localidad = dr["Localidad"].ToString(),
                Telefono = dr["Telefono"].ToString(),
                UltimoTurno = Convert.ToDateTime(dr["UltimoTurno"])
            },
            new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() },
            new SqlParameter("@texto", SqlDbType.VarChar, 150) { Value = (object)filtroTexto ?? DBNull.Value },
            new SqlParameter("@desde", SqlDbType.DateTime) { Value = (object)desde?.Date ?? DBNull.Value },
            new SqlParameter("@hasta", SqlDbType.DateTime) { Value = (object)hasta?.Date ?? DBNull.Value });
        }
    }
}
