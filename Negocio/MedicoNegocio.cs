using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Datos;
using Entidades;

namespace Negocio
{
    public class MedicoNegocio
    {
        private readonly MedicoDatos dao = new MedicoDatos();

        private static readonly Regex RxNombre = new Regex(@"^[\p{L}][\p{L} '.\-]*$");
        private static readonly Regex RxEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex RxTelefono = new Regex(@"^[0-9+()\- ]{6,30}$");
        private static readonly Regex RxDni = new Regex(@"^[0-9]{7,8}$");
        private static readonly Regex RxLegajo = new Regex(@"^[A-Za-z0-9\-]{3,10}$");
        private static readonly Regex RxUsuario = new Regex(@"^[A-Za-z0-9._\-]{4,50}$");

        public int ObtenerCantidadRegistros()
        {
            return dao.ObtenerCantidadRegistros();
        }

        public List<MedicoListado> Listar(string texto, int idEspecialidad, int idDia)
        {
            return dao.Listar(texto, idEspecialidad, idDia);
        }

        public void DarDeBaja(string legajo)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                throw new ArgumentException("El legajo no puede estar vacío.", nameof(legajo));
            }

            if (dao.DarDeBaja(legajo) == 0)
            {
                throw new ArgumentException("No se encontró un médico activo con ese legajo.", nameof(legajo));
            }
        }

        public MedicoEdicion ObtenerPorLegajo(string legajo)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                return null;
            }

            return dao.ObtenerPorLegajo(legajo);
        }
        public string ObtenerLegajoPorIdPersona(int idPersona)
        {
            if (idPersona <= 0)
            {
                return string.Empty;
            }

            return dao.ObtenerLegajoPorIdPersona(idPersona);
        }
        public List<MedicoHorarioItem> ObtenerHorarios(string legajo)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                return new List<MedicoHorarioItem>();
            }

            return dao.ObtenerHorariosPorLegajo(legajo);
        }

        // Devuelve true si el alta fue en realidad la reactivacion de un medico dado de baja
        // (mismo DNI), y false si fue un medico nuevo.
        public bool Alta(Persona persona, Medico medico, Usuarios usuario, string repetirClave,
            List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta,
            TimeSpan? horaDesdeTarde, TimeSpan? horaHastaTarde)
        {
            if (medico == null) throw new ArgumentNullException(nameof(medico));
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            ValidarPersona(persona);
            ValidarMedico(medico);
            ValidarUsuario(usuario, repetirClave, true);
            ValidarHorarios(dias, horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);

            // Si el DNI es de un medico dado de baja logica, el alta pasa a ser una reactivacion.
            bool reactivar = false;
            int idPersonaInactiva = 0;

            if (dao.ExisteDni(persona.DNI, 0))
            {
                string legajoInactivo;

                if (!dao.ObtenerMedicoInactivoPorDni(persona.DNI, out idPersonaInactiva, out legajoInactivo))
                {
                    throw new ArgumentException("Ya existe una persona registrada con ese DNI.");
                }

                // El legajo es la clave del medico: se reactiva con el que ya tenia.
                if (!string.Equals(legajoInactivo, medico.Legajo.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Ese DNI pertenece a un médico dado de baja con el legajo "
                        + legajoInactivo + ". Para reactivarlo use ese mismo legajo.");
                }

                medico.Legajo = legajoInactivo;
                persona.IdPersona = idPersonaInactiva;
                reactivar = true;
            }

            if (!reactivar && dao.ExisteLegajo(medico.Legajo))
            {
                throw new ArgumentException("Ya existe un médico (activo o dado de baja) con ese legajo.");
            }

            // Al reactivar se excluye a la propia persona: puede conservar su nombre de usuario anterior.
            if (dao.ExisteNombreUsuario(usuario.NombreUsuario, reactivar ? idPersonaInactiva : 0))
            {
                throw new ArgumentException("Ya existe un usuario con ese nombre. Elija otro.");
            }

            try
            {
                if (reactivar)
                {
                    dao.Reactivar(persona, medico, usuario, dias.Distinct().ToList(),
                        horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);
                }
                else
                {
                    dao.Alta(persona, medico, usuario, dias.Distinct().ToList(),
                        horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new ArgumentException("Ya existe un médico con ese DNI, legajo o usuario.");
            }

            return reactivar;
        }

        public void Modificar(Persona persona, Medico medico, Usuarios usuario, string repetirClave,
            List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta,
            TimeSpan? horaDesdeTarde, TimeSpan? horaHastaTarde)
        {
            if (medico == null) throw new ArgumentNullException(nameof(medico));
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            MedicoEdicion actual = ObtenerPorLegajo(medico.Legajo);

            if (actual == null)
            {
                throw new ArgumentException("No se encontró el médico a modificar.");
            }

            ValidarPersona(persona);

            if (medico.IdEspecialidad <= 0)
            {
                throw new ArgumentException("Seleccione la especialidad.");
            }

            if (medico.IdEspecialidad != actual.IdEspecialidad && dao.ContarTurnosPendientes(medico.Legajo) > 0)
            {
                throw new ArgumentException("No se puede cambiar la especialidad: el médico tiene turnos pendientes.");
            }

            bool actualizarClave = !string.IsNullOrWhiteSpace(usuario.Clave);

            if (!actualizarClave && !string.IsNullOrWhiteSpace(repetirClave))
            {
                throw new ArgumentException("Para cambiar la contraseña complete los dos campos.");
            }

            ValidarUsuario(usuario, repetirClave, actualizarClave);
            ValidarHorarios(dias, horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);

            persona.IdPersona = actual.IdPersona;

            if (dao.ExisteDni(persona.DNI, actual.IdPersona))
            {
                throw new ArgumentException("Ya existe otra persona registrada con ese DNI.");
            }

            if (dao.ExisteNombreUsuario(usuario.NombreUsuario, actual.IdPersona))
            {
                throw new ArgumentException("Ya existe un usuario con ese nombre. Elija otro.");
            }

            List<Turno> pendientes = dao.ObtenerTurnosPendientes(medico.Legajo);

            if (pendientes.Any(t => !EstaEnHorarioAtencion(t, dias, horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde)))
            {
                throw new ArgumentException("No se puede guardar el horario: el médico tiene turnos pendientes fuera de los nuevos días u horarios de atención.");
            }

            try
            {
                dao.Modificar(persona, medico, usuario, actualizarClave, dias.Distinct().ToList(),
                    horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new ArgumentException("Ya existe otro registro con ese DNI o usuario.");
            }
        }

        private void ValidarPersona(Persona p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));

            if (!RxDni.IsMatch((p.DNI ?? string.Empty).Trim()))
            {
                throw new ArgumentException("El DNI debe ser un número de 7 u 8 dígitos.");
            }

            if (string.IsNullOrWhiteSpace(p.Nombre) || p.Nombre.Trim().Length > 50 || !RxNombre.IsMatch(p.Nombre.Trim()))
            {
                throw new ArgumentException("Ingrese un nombre válido (solo letras).");
            }

            if (string.IsNullOrWhiteSpace(p.Apellido) || p.Apellido.Trim().Length > 50 || !RxNombre.IsMatch(p.Apellido.Trim()))
            {
                throw new ArgumentException("Ingrese un apellido válido (solo letras).");
            }

            if ("FMOX".IndexOf(p.Sexo) < 0)
            {
                throw new ArgumentException("Seleccione el sexo.");
            }

            if (string.IsNullOrWhiteSpace(p.Nacionalidad))
            {
                throw new ArgumentException("Seleccione la nacionalidad.");
            }

            if (p.FechaNacimiento == default(DateTime)
                || p.FechaNacimiento.Date > DateTime.Today
                || p.FechaNacimiento.Year < 1900)
            {
                throw new ArgumentException("La fecha de nacimiento no es válida.");
            }

            if (string.IsNullOrWhiteSpace(p.Direccion) || p.Direccion.Trim().Length > 120)
            {
                throw new ArgumentException("Ingrese la dirección.");
            }

            if (p.IdLocalidad <= 0)
            {
                throw new ArgumentException("Seleccione la provincia y la localidad.");
            }

            if (string.IsNullOrWhiteSpace(p.Telefono) || !RxTelefono.IsMatch(p.Telefono.Trim()))
            {
                throw new ArgumentException("Ingrese un teléfono válido.");
            }

            if (string.IsNullOrWhiteSpace(p.Email) || p.Email.Trim().Length > 120 || !RxEmail.IsMatch(p.Email.Trim()))
            {
                throw new ArgumentException("Ingrese un correo electrónico válido.");
            }
        }

        private void ValidarMedico(Medico m)
        {
            if (string.IsNullOrWhiteSpace(m.Legajo) || !RxLegajo.IsMatch(m.Legajo.Trim()))
            {
                throw new ArgumentException("Ingrese un legajo válido (3 a 10 letras, números o guiones).");
            }

            if (m.IdEspecialidad <= 0)
            {
                throw new ArgumentException("Seleccione la especialidad.");
            }
        }

        private void ValidarUsuario(Usuarios u, string repetirClave, bool validarClave)
        {
            if (string.IsNullOrWhiteSpace(u.NombreUsuario) || !RxUsuario.IsMatch(u.NombreUsuario.Trim()))
            {
                throw new ArgumentException("Ingrese un usuario válido (4 a 50 caracteres, sin espacios).");
            }

            if (!validarClave)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(u.Clave) || u.Clave.Length < 6 || u.Clave.Length > 30)
            {
                throw new ArgumentException("La contraseña debe tener entre 6 y 30 caracteres.");
            }

            if (u.Clave != repetirClave)
            {
                throw new ArgumentException("Las contraseñas no coinciden.");
            }
        }

        private void ValidarHorarios(List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta,
            TimeSpan? horaDesdeTarde, TimeSpan? horaHastaTarde)
        {
            if (dias == null || dias.Count == 0)
            {
                throw new ArgumentException("Seleccione al menos un día de atención.");
            }

            if (dias.Any(d => d < 1 || d > 6))
            {
                throw new ArgumentException("Hay un día de atención que no es válido.");
            }

            if (horaDesde >= horaHasta)
            {
                throw new ArgumentException("En el horario de mañana, 'Hora desde' debe ser anterior a 'Hora hasta'.");
            }

            if (horaDesdeTarde.HasValue != horaHastaTarde.HasValue)
            {
                throw new ArgumentException("Complete las dos horas del horario de tarde o deje ambas vacías.");
            }

            if (horaDesdeTarde.HasValue)
            {
                if (horaDesdeTarde.Value >= horaHastaTarde.Value)
                {
                    throw new ArgumentException("En el horario de tarde, 'Hora desde' debe ser anterior a 'Hora hasta'.");
                }

                if (horaDesdeTarde.Value < horaHasta)
                {
                    throw new ArgumentException("El horario de tarde debe empezar después de que termina el de mañana.");
                }
            }
        }

        private static bool EstaEnHorarioAtencion(Turno t, List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta,
            TimeSpan? horaDesdeTarde, TimeSpan? horaHastaTarde)
        {
            if (!dias.Contains((int)t.Fecha.DayOfWeek))
            {
                return false;
            }

            bool enManiana = t.Hora >= horaDesde && t.Hora < horaHasta;
            bool enTarde = horaDesdeTarde.HasValue && horaHastaTarde.HasValue
                && t.Hora >= horaDesdeTarde.Value && t.Hora < horaHastaTarde.Value;

            return enManiana || enTarde;
        }
    }
}