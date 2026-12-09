using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Entidades;

namespace Datos
{
    public class MedicoDatos
    {
        public int ObtenerCantidadRegistros()
        {
            const string sql = "SELECT COUNT(*) FROM Medicos WHERE EstadoRegistro = 1;";
            return Convert.ToInt32(AccesoDatos.Escalar(sql));
        }

        // texto: busca por legajo, DNI, nombre o apellido.
        // idEspecialidad / idDia en 0 significa "sin filtro".
        // DiasAtencion y Horario salen de MedicosHorarios agregados con STRING_AGG
        // (un medico puede tener varios dias/turnos cargados).
        public List<MedicoListado> Listar(string texto, int idEspecialidad, int idDia)
        {
            var sql = new StringBuilder(@"
                SELECT  m.Legajo,
                        per.DNI,
                        per.Apellido + ', ' + per.Nombre AS Medico,
                        esp.Descripcion AS Especialidad,
                        loc.NombreLocalidad AS Localidad,
                        prov.NombreProvincia AS Provincia,
                        ISNULL(dias.Dias, '-') AS DiasAtencion,
                        ISNULL(horarios.Horarios, '-') AS Horario,
                        CASE per.Sexo
                            WHEN 'M' THEN 'Masculino'
                            WHEN 'F' THEN 'Femenino'
                            WHEN 'X' THEN 'No Binario'
                            ELSE 'Otro'
                        END AS Sexo 
                FROM    Medicos m
                        INNER JOIN Personas per        ON per.IdPersona = m.IdPersona
                        INNER JOIN Especialidades esp  ON esp.IdEspecialidad = m.IdEspecialidad
                        INNER JOIN Localidades loc     ON loc.IdLocalidad = per.IdLocalidad
                        INNER JOIN Provincias prov     ON prov.IdProvincia = loc.IdProvincia
                        OUTER APPLY (
                            SELECT STRING_AGG(da.NombreDia, ', ') WITHIN GROUP (ORDER BY da.IdDia) AS Dias
                            FROM (SELECT DISTINCT IdDia FROM MedicosHorarios WHERE Legajo = m.Legajo) x
                                 INNER JOIN DiasAtencion da ON da.IdDia = x.IdDia
                        ) dias
                        OUTER APPLY (
                            SELECT STRING_AGG(CONVERT(VARCHAR(5), HoraDesde, 108) + ' a ' + CONVERT(VARCHAR(5), HoraHasta, 108), ' / ')
                                   WITHIN GROUP (ORDER BY HoraDesde) AS Horarios
                            FROM (SELECT DISTINCT HoraDesde, HoraHasta FROM MedicosHorarios WHERE Legajo = m.Legajo) h
                        ) horarios
                WHERE   m.EstadoRegistro = 1
                        AND per.EstadoRegistro = 1
            ");

            var parametros = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                sql.Append(" AND (m.Legajo LIKE @texto OR per.DNI LIKE @texto OR per.Nombre LIKE @texto OR per.Apellido LIKE @texto)");
                parametros.Add(new SqlParameter("@texto", SqlDbType.VarChar, 150) { Value = "%" + texto.Trim() + "%" });
            }

            if (idEspecialidad > 0)
            {
                sql.Append(" AND esp.IdEspecialidad = @idEspecialidad");
                parametros.Add(new SqlParameter("@idEspecialidad", SqlDbType.Int) { Value = idEspecialidad });
            }

            if (idDia > 0)
            {
                sql.Append(" AND EXISTS (SELECT 1 FROM MedicosHorarios mh WHERE mh.Legajo = m.Legajo AND mh.IdDia = @idDia)");
                parametros.Add(new SqlParameter("@idDia", SqlDbType.TinyInt) { Value = idDia });
            }

            sql.Append(" ORDER BY per.Apellido, per.Nombre;");

            return AccesoDatos.Listar(sql.ToString(), dr => new MedicoListado
            {
                Legajo = dr["Legajo"].ToString(),
                DNI = dr["DNI"].ToString(),
                Medico = dr["Medico"].ToString(),
                Especialidad = dr["Especialidad"].ToString(),
                Localidad = dr["Localidad"].ToString(),
                Provincia = dr["Provincia"].ToString(),
                DiasAtencion = dr["DiasAtencion"].ToString(),
                Horario = dr["Horario"].ToString(),
                Sexo = dr["Sexo"].ToString()
            }, parametros.ToArray());
        }

        // Baja logica del medico + baja logica de su usuario, en una sola transaccion:
        // si solo se desactivara el medico, el usuario seguiria pudiendo loguearse.
        // Devuelve la cantidad de medicos dados de baja (0 si no existia o ya estaba de baja).
        public int DarDeBaja(string legajo)
        {
            const string sqlUsuario = @"
                UPDATE u
                SET    u.EstadoRegistro = 0
                FROM   Usuarios u
                       INNER JOIN Medicos m ON m.IdPersona = u.IdPersona
                WHERE  m.Legajo = @legajo
                       AND m.EstadoRegistro = 1
                       AND u.EstadoRegistro = 1;";

            const string sqlTurnos = @"
                UPDATE Turnos
                SET    EstadoRegistro = 0
                WHERE  Legajo = @legajo
                       AND IdEstadoTurno = 1
                       AND EstadoRegistro = 1;";

            const string sqlMedico = "UPDATE Medicos SET EstadoRegistro = 0 WHERE Legajo = @legajo AND EstadoRegistro = 1;";

            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // Primero el usuario: el JOIN necesita que el medico todavia este activo.
                        using (SqlCommand cmd = new SqlCommand(sqlUsuario, cn, tx))
                        {
                            cmd.Parameters.Add("@legajo", SqlDbType.VarChar, 10).Value = legajo.Trim();
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(sqlTurnos, cn, tx))
                        {
                            cmd.Parameters.Add("@legajo", SqlDbType.VarChar, 10).Value = legajo.Trim();
                            cmd.ExecuteNonQuery();
                        }

                        int medicos;
                        using (SqlCommand cmd = new SqlCommand(sqlMedico, cn, tx))
                        {
                            cmd.Parameters.Add("@legajo", SqlDbType.VarChar, 10).Value = legajo.Trim();
                            medicos = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return medicos;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        public void Alta(Persona persona, Medico medico, Usuarios usuario, List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta, TimeSpan? horaDesdeTarde = null, TimeSpan? horaHastaTarde = null)
        {
            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        const string sqlPersona = @"
                            INSERT INTO Personas (DNI, Nombre, Apellido, Sexo, Nacionalidad, FechaNacimiento, Direccion, IdLocalidad, Email, Telefono)
                            VALUES (@DNI, @Nombre, @Apellido, @Sexo, @Nacionalidad, @FechaNacimiento, @Direccion, @IdLocalidad, @Email, @Telefono);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int idPersona;
                        using (SqlCommand cmd = new SqlCommand(sqlPersona, cn, tx))
                        {
                            cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 10).Value = persona.DNI;
                            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = persona.Nombre;
                            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = persona.Apellido;
                            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = persona.Sexo;
                            cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = persona.Nacionalidad;
                            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = persona.FechaNacimiento;
                            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 120).Value = persona.Direccion;
                            cmd.Parameters.Add("@IdLocalidad", SqlDbType.Int).Value = persona.IdLocalidad;
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = persona.Email;
                            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 30).Value = persona.Telefono;

                            idPersona = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        const string sqlMedico = @"
                            INSERT INTO Medicos (Legajo, IdPersona, IdEspecialidad)
                            VALUES (@Legajo, @IdPersona, @IdEspecialidad);";

                        using (SqlCommand cmd = new SqlCommand(sqlMedico, cn, tx))
                        {
                            cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
                            cmd.Parameters.Add("@IdEspecialidad", SqlDbType.Int).Value = medico.IdEspecialidad;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlUsuario = @"
                            INSERT INTO Usuarios (NombreUsuario, Clave, IdRol, IdPersona)
                            VALUES (@NombreUsuario, CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Clave), 2), 2, @IdPersona);";

                        using (SqlCommand cmd = new SqlCommand(sqlUsuario, cn, tx))
                        {
                            cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                            cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = usuario.Clave;
                            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlHorario = @"
                            INSERT INTO MedicosHorarios (Legajo, IdDia, HoraDesde, HoraHasta)
                            VALUES (@Legajo, @IdDia, @HoraDesde, @HoraHasta);";

                        foreach (int idDia in dias)
                        {
                            using (SqlCommand cmd = new SqlCommand(sqlHorario, cn, tx))
                            {
                                cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                                cmd.Parameters.Add("@IdDia", SqlDbType.TinyInt).Value = idDia;
                                cmd.Parameters.Add("@HoraDesde", SqlDbType.Time).Value = horaDesde;
                                cmd.Parameters.Add("@HoraHasta", SqlDbType.Time).Value = horaHasta;
                                cmd.ExecuteNonQuery();
                            }
                            if (horaDesdeTarde.HasValue && horaHastaTarde.HasValue)
                            {
                                using (SqlCommand cmd = new SqlCommand(sqlHorario, cn, tx))
                                {
                                    cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                                    cmd.Parameters.Add("@IdDia", SqlDbType.TinyInt).Value = idDia;
                                    cmd.Parameters.Add("@HoraDesde", SqlDbType.Time).Value = horaDesdeTarde.Value;
                                    cmd.Parameters.Add("@HoraHasta", SqlDbType.Time).Value = horaHastaTarde.Value;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        public MedicoEdicion ObtenerPorLegajo(string legajo)
        {
            const string sql = @"
                SELECT  m.Legajo,
                        m.IdPersona,
                        m.IdEspecialidad,
                        per.DNI,
                        per.Nombre,
                        per.Apellido,
                        per.Sexo,
                        per.Nacionalidad,
                        per.FechaNacimiento,
                        per.Direccion,
                        per.IdLocalidad,
                        loc.IdProvincia,
                        per.Email,
                        per.Telefono,
                        u.IdUsuario,
                        u.NombreUsuario
                FROM    Medicos m
                        INNER JOIN Personas per    ON per.IdPersona = m.IdPersona
                        INNER JOIN Localidades loc ON loc.IdLocalidad = per.IdLocalidad
                        LEFT JOIN Usuarios u       ON u.IdPersona = per.IdPersona AND u.EstadoRegistro = 1
                WHERE   m.Legajo = @Legajo
                        AND m.EstadoRegistro = 1;";
            List<MedicoEdicion> lista = AccesoDatos.Listar(sql, dr => new MedicoEdicion
            {
                Legajo = dr["Legajo"].ToString(),
                IdPersona = Convert.ToInt32(dr["IdPersona"]),
                IdEspecialidad = Convert.ToInt32(dr["IdEspecialidad"]),
                DNI = dr["DNI"].ToString(),
                Nombre = dr["Nombre"].ToString(),
                Apellido = dr["Apellido"].ToString(),
                Sexo = Convert.ToChar(dr["Sexo"]),
                Nacionalidad = dr["Nacionalidad"].ToString(),
                FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                Direccion = dr["Direccion"].ToString(),
                IdLocalidad = Convert.ToInt32(dr["IdLocalidad"]),
                IdProvincia = Convert.ToInt32(dr["IdProvincia"]),
                Email = dr["Email"].ToString(),
                Telefono = dr["Telefono"].ToString(),
                IdUsuario = dr["IdUsuario"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IdUsuario"]),
                NombreUsuario = dr["NombreUsuario"] == DBNull.Value ? string.Empty : dr["NombreUsuario"].ToString()
            }, new SqlParameter("@Legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() });

            return lista.Count > 0 ? lista[0] : null;
        }
        public string ObtenerLegajoPorIdPersona(int idPersona)
        {
            const string sql = @"
        SELECT TOP 1 Legajo
        FROM   Medicos
        WHERE  IdPersona = @IdPersona
               AND EstadoRegistro = 1;";
            object resultado = AccesoDatos.Escalar(sql,
                new SqlParameter("@IdPersona", SqlDbType.Int) { Value = idPersona });

            return resultado == null || resultado == DBNull.Value
                ? string.Empty
                : resultado.ToString();
        }
        public List<MedicoHorarioItem> ObtenerHorariosPorLegajo(string legajo)
        {
            const string sql = @"
                SELECT  IdDia,
                        HoraDesde,
                        HoraHasta
                FROM    MedicosHorarios
                WHERE   Legajo = @Legajo
                ORDER BY IdDia, HoraDesde;";

            return AccesoDatos.Listar(sql, dr => new MedicoHorarioItem
            {
                IdDia = Convert.ToInt32(dr["IdDia"]),
                HoraDesde = (TimeSpan)dr["HoraDesde"],
                HoraHasta = (TimeSpan)dr["HoraHasta"]
            }, new SqlParameter("@Legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() });
        }
       public void Modificar(
            Persona persona,
            Medico medico,
            Usuarios usuario,
            bool actualizarClave,
            List<int> dias,
            TimeSpan horaDesde,
            TimeSpan horaHasta,
            TimeSpan? horaDesdeTarde,
            TimeSpan? horaHastaTarde)
        {
            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        const string sqlPersona = @"
                            UPDATE Personas
                            SET    DNI = @DNI,
                                   Nombre = @Nombre,
                                   Apellido = @Apellido,
                                   Sexo = @Sexo,
                                   Nacionalidad = @Nacionalidad,
                                   FechaNacimiento = @FechaNacimiento,
                                   Direccion = @Direccion,
                                   IdLocalidad = @IdLocalidad,
                                   Email = @Email,
                                   Telefono = @Telefono
                            WHERE  IdPersona = @IdPersona;";
                        using (SqlCommand cmd = new SqlCommand(sqlPersona, cn, tx))
                        {
                            cmd.Parameters.Add("@DNI", SqlDbType.VarChar, 10).Value = persona.DNI;
                            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = persona.Nombre;
                            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = persona.Apellido;
                            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = persona.Sexo;
                            cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = persona.Nacionalidad;
                            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = persona.FechaNacimiento;
                            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 120).Value = persona.Direccion;
                            cmd.Parameters.Add("@IdLocalidad", SqlDbType.Int).Value = persona.IdLocalidad;
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = persona.Email;
                            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 30).Value = persona.Telefono;
                            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                            cmd.ExecuteNonQuery();
                        }
                        const string sqlMedico = @"
                            UPDATE Medicos
                            SET    IdEspecialidad = @IdEspecialidad
                            WHERE  Legajo = @Legajo;";

                        using (SqlCommand cmd = new SqlCommand(sqlMedico, cn, tx))
                        {
                            cmd.Parameters.Add("@IdEspecialidad", SqlDbType.Int).Value = medico.IdEspecialidad;
                            cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                            cmd.ExecuteNonQuery();
                        }
                        if (!string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                        {
                            if (actualizarClave && !string.IsNullOrWhiteSpace(usuario.Clave))
                            {
                                const string sqlUsuarioClave = @"
                                    UPDATE Usuarios
                                    SET    NombreUsuario = @NombreUsuario,
                                           Clave = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Clave), 2)
                                    WHERE  IdPersona = @IdPersona AND EstadoRegistro = 1;";

                                using (SqlCommand cmd = new SqlCommand(sqlUsuarioClave, cn, tx))
                                {
                                    cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                                    cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = usuario.Clave;
                                    cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                const string sqlUsuarioSinClave = @"
                                    UPDATE Usuarios
                                    SET    NombreUsuario = @NombreUsuario
                                    WHERE  IdPersona = @IdPersona AND EstadoRegistro = 1;";
                                using (SqlCommand cmd = new SqlCommand(sqlUsuarioSinClave, cn, tx))
                                {
                                    cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                                    cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        const string sqlBorrarHorarios = "DELETE FROM MedicosHorarios WHERE Legajo = @Legajo;";
                        using (SqlCommand cmd = new SqlCommand(sqlBorrarHorarios, cn, tx))
                        {
                            cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                            cmd.ExecuteNonQuery();
                        }
                        const string sqlInsertHorario = @"
                            INSERT INTO MedicosHorarios (Legajo, IdDia, HoraDesde, HoraHasta)
                            VALUES (@Legajo, @IdDia, @HoraDesde, @HoraHasta);";

                        foreach (int idDia in dias)
                        {
                            using (SqlCommand cmd = new SqlCommand(sqlInsertHorario, cn, tx))
                            {
                                cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                                cmd.Parameters.Add("@IdDia", SqlDbType.TinyInt).Value = idDia;
                                cmd.Parameters.Add("@HoraDesde", SqlDbType.Time).Value = horaDesde;
                                cmd.Parameters.Add("@HoraHasta", SqlDbType.Time).Value = horaHasta;
                                cmd.ExecuteNonQuery();
                            }
                            if (horaDesdeTarde.HasValue && horaHastaTarde.HasValue)
                            {
                                using (SqlCommand cmd = new SqlCommand(sqlInsertHorario, cn, tx))
                                {
                                    cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                                    cmd.Parameters.Add("@IdDia", SqlDbType.TinyInt).Value = idDia;
                                    cmd.Parameters.Add("@HoraDesde", SqlDbType.Time).Value = horaDesdeTarde.Value;
                                    cmd.Parameters.Add("@HoraHasta", SqlDbType.Time).Value = horaHastaTarde.Value;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        // Busca un medico dado de baja logica con ese DNI. Devuelve el IdPersona y el legajo que
        // tenia, porque el legajo es la clave del medico y no se puede reasignar a otra persona.
        public bool ObtenerMedicoInactivoPorDni(string dni, out int idPersona, out string legajo)
        {
            const string sql = @"
                SELECT per.IdPersona, m.Legajo
                FROM   Personas per
                       INNER JOIN Medicos m ON m.IdPersona = per.IdPersona
                WHERE  per.DNI = @dni
                       AND m.EstadoRegistro = 0;";

            List<KeyValuePair<int, string>> lista = AccesoDatos.Listar(sql,
                dr => new KeyValuePair<int, string>(Convert.ToInt32(dr["IdPersona"]), dr["Legajo"].ToString()),
                new SqlParameter("@dni", SqlDbType.VarChar, 10) { Value = dni.Trim() });

            if (lista.Count == 0)
            {
                idPersona = 0;
                legajo = null;
                return false;
            }

            idPersona = lista[0].Key;
            legajo = lista[0].Value;
            return true;
        }

        // Reactivacion de un medico dado de baja, todo en una transaccion: actualiza la Persona con
        // los datos cargados, vuelve a activar Personas y Medicos, reactiva (o crea, si no tenia)
        // el usuario con la clave nueva y reemplaza los horarios por los cargados.
        // persona.IdPersona y medico.Legajo tienen que venir cargados.
        public void Reactivar(Persona persona, Medico medico, Usuarios usuario, List<int> dias,
            TimeSpan horaDesde, TimeSpan horaHasta, TimeSpan? horaDesdeTarde, TimeSpan? horaHastaTarde)
        {
            using (SqlConnection cn = new Vistas.Datos.ConexionBD().ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        const string sqlPersona = @"
                            UPDATE Personas
                            SET    Nombre = @Nombre,
                                   Apellido = @Apellido,
                                   Sexo = @Sexo,
                                   Nacionalidad = @Nacionalidad,
                                   FechaNacimiento = @FechaNacimiento,
                                   Direccion = @Direccion,
                                   IdLocalidad = @IdLocalidad,
                                   Email = @Email,
                                   Telefono = @Telefono,
                                   EstadoRegistro = 1
                            WHERE  IdPersona = @IdPersona;";

                        using (SqlCommand cmd = new SqlCommand(sqlPersona, cn, tx))
                        {
                            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = persona.Nombre;
                            cmd.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = persona.Apellido;
                            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = persona.Sexo;
                            cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = persona.Nacionalidad;
                            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = persona.FechaNacimiento;
                            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 120).Value = persona.Direccion;
                            cmd.Parameters.Add("@IdLocalidad", SqlDbType.Int).Value = persona.IdLocalidad;
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = persona.Email;
                            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 30).Value = persona.Telefono;
                            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlMedico = @"
                            UPDATE Medicos
                            SET    IdEspecialidad = @IdEspecialidad,
                                   EstadoRegistro = 1
                            WHERE  Legajo = @Legajo;";

                        using (SqlCommand cmd = new SqlCommand(sqlMedico, cn, tx))
                        {
                            cmd.Parameters.Add("@IdEspecialidad", SqlDbType.Int).Value = medico.IdEspecialidad;
                            cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                            cmd.ExecuteNonQuery();
                        }

                        // El usuario quedo con EstadoRegistro = 0 al dar de baja al medico.
                        const string sqlUsuarioUpdate = @"
                            UPDATE Usuarios
                            SET    NombreUsuario = @NombreUsuario,
                                   Clave = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Clave), 2),
                                   EstadoRegistro = 1
                            WHERE  IdPersona = @IdPersona;";

                        int usuariosActualizados;
                        using (SqlCommand cmd = new SqlCommand(sqlUsuarioUpdate, cn, tx))
                        {
                            cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                            cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = usuario.Clave;
                            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                            usuariosActualizados = cmd.ExecuteNonQuery();
                        }

                        if (usuariosActualizados == 0)
                        {
                            const string sqlUsuarioInsert = @"
                                INSERT INTO Usuarios (NombreUsuario, Clave, IdRol, IdPersona)
                                VALUES (@NombreUsuario, CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Clave), 2), 2, @IdPersona);";

                            using (SqlCommand cmd = new SqlCommand(sqlUsuarioInsert, cn, tx))
                            {
                                cmd.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 50).Value = usuario.NombreUsuario;
                                cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = usuario.Clave;
                                cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        const string sqlBorrarHorarios = "DELETE FROM MedicosHorarios WHERE Legajo = @Legajo;";
                        using (SqlCommand cmd = new SqlCommand(sqlBorrarHorarios, cn, tx))
                        {
                            cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = medico.Legajo;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlHorario = @"
                            INSERT INTO MedicosHorarios (Legajo, IdDia, HoraDesde, HoraHasta)
                            VALUES (@Legajo, @IdDia, @HoraDesde, @HoraHasta);";

                        foreach (int idDia in dias)
                        {
                            InsertarHorario(cn, tx, sqlHorario, medico.Legajo, idDia, horaDesde, horaHasta);

                            if (horaDesdeTarde.HasValue && horaHastaTarde.HasValue)
                            {
                                InsertarHorario(cn, tx, sqlHorario, medico.Legajo, idDia, horaDesdeTarde.Value, horaHastaTarde.Value);
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void InsertarHorario(SqlConnection cn, SqlTransaction tx, string sql,
            string legajo, int idDia, TimeSpan desde, TimeSpan hasta)
        {
            using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.Add("@Legajo", SqlDbType.VarChar, 10).Value = legajo;
                cmd.Parameters.Add("@IdDia", SqlDbType.TinyInt).Value = idDia;
                cmd.Parameters.Add("@HoraDesde", SqlDbType.Time).Value = desde;
                cmd.Parameters.Add("@HoraHasta", SqlDbType.Time).Value = hasta;
                cmd.ExecuteNonQuery();
            }
        }

        public bool ExisteDni(string dni, int idPersonaExcluir)
        {
            const string sql = "SELECT COUNT(*) FROM Personas WHERE DNI = @dni AND IdPersona <> @idPersona;";

            return Convert.ToInt32(AccesoDatos.Escalar(sql,
                new SqlParameter("@dni", SqlDbType.VarChar, 10) { Value = dni.Trim() },
                new SqlParameter("@idPersona", SqlDbType.Int) { Value = idPersonaExcluir })) > 0;
        }

        public bool ExisteLegajo(string legajo)
        {
            const string sql = "SELECT COUNT(*) FROM Medicos WHERE Legajo = @legajo;";

            return Convert.ToInt32(AccesoDatos.Escalar(sql,
                new SqlParameter("@legajo", SqlDbType.VarChar, 10) { Value = legajo.Trim() })) > 0;
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int idPersonaExcluir)
        {
            const string sql = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @usuario AND IdPersona <> @idPersona;";

            return Convert.ToInt32(AccesoDatos.Escalar(sql,
                new SqlParameter("@usuario", SqlDbType.VarChar, 50) { Value = nombreUsuario.Trim() },
                new SqlParameter("@idPersona", SqlDbType.Int) { Value = idPersonaExcluir })) > 0;
        }

        public int ContarTurnosPendientes(string legajo)
        {
            const string sql = @"SELECT COUNT(*)
                                 FROM   Turnos
                                 WHERE  Legajo = @legajo
                                        AND IdEstadoTurno = 1
                                        AND EstadoRegistro = 1
                                        AND Fecha >= CAST(GETDATE() AS date);";

            return Convert.ToInt32(AccesoDatos.Escalar(sql, new SqlParameter("@legajo", legajo.Trim())));
        }

        public List<Turno> ObtenerTurnosPendientes(string legajo)
        {
            const string sql = @"SELECT Fecha, Hora
                                 FROM   Turnos
                                 WHERE  Legajo = @legajo
                                        AND IdEstadoTurno = 1
                                        AND EstadoRegistro = 1
                                        AND Fecha >= CAST(GETDATE() AS date);";

            return AccesoDatos.Listar(sql,
                dr => new Turno
                {
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Hora = (TimeSpan)dr["Hora"]
                },
                new SqlParameter("@legajo", legajo.Trim()));
        }
    }
}
