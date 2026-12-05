using System;
using Datos;
using System.Collections.Generic;
using Entidades;
using System.Text.RegularExpressions;

namespace Negocio
{
    public class PacienteNegocio
    {
        private PacienteDatos dao = new PacienteDatos();

        // Mismas reglas que MedicoNegocio, para que paciente y medico validen igual.
        private static readonly Regex RxTelefono = new Regex(@"^[0-9+()\-\s]{6,30}$");
        private static readonly Regex RxEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex RxNombre = new Regex(@"^[\p{L}][\p{L} '.\-]*$");

        public int getCantidadRegistros()
        {
            return dao.ObtenerCantidadRegistros();
        }

        public List<PacienteListado> Listar(string texto, int idProvincia, int idLocalidad, string sexoTexto)
        {
            string sexo = ConvertirSexo(sexoTexto);
            return dao.Listar(texto, idProvincia, idLocalidad, sexo);
        }

        // La vista maneja "Femenino"/"Masculino"/"Otro", la base guarda 'F'/'M'/'O'.
        // Es como una traduccion que la
        // capa Datos no tenga que saber nada de como se ve la pantalla.
        private string ConvertirSexo(string sexoTexto)
        {
            if (string.IsNullOrWhiteSpace(sexoTexto))
            {
                return null;
            }

            switch (sexoTexto)
            {
                case "Femenino": return "F";
                case "Masculino": return "M";
                case "No Binario": return "X";
                case "Otro": return "O";
                default: return null;
            }
        }

        public void DarDeBaja(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
            {
                throw new System.ArgumentException(
                    "El DNI no puede estar vacío.",
                    nameof(dni));
            }
            if (!long.TryParse(dni, out long dniNum) || dniNum <= 0)
            {
                throw new System.ArgumentException(
                    "El DNI debe ser un número positivo.",
                    nameof(dni));
            }
            if (dni.Length < 7 || dni.Length > 8)
            {
                throw new System.ArgumentException(
                    "El DNI debe tener entre 7 y 8 dígitos.",
                    nameof(dni));
            }
            dao.DarDeBaja(dni);
        }

        public Persona ObtenerPorDni(string dni)
        {
            return dao.ObtenerPorDni(dni);
        }

        // Alta de paciente. Valida los datos de la Persona y que el DNI no este repetido
        // antes de ir a la base (UQ_Personas_DNI tira una excepcion de SQL menos clara).
        // Devuelve el IdPaciente generado.
        public int Alta(Persona persona)
        {
            bool reactivado;
            return Alta(persona, out reactivado);
        }

        // Igual que Alta, pero si el DNI pertenece a un paciente dado de baja logica lo reactiva
        // (con los datos nuevos) en vez de rechazarlo. "reactivado" avisa a la pantalla cual de
        // los dos casos fue, para mostrar el mensaje correcto.
        public int Alta(Persona persona, out bool reactivado)
        {
            reactivado = false;
            ValidarPersona(persona);

            if (dao.ExisteDni(persona.DNI))
            {
                int idPersonaInactiva;

                if (!dao.ObtenerPacienteInactivoPorDni(persona.DNI, out idPersonaInactiva))
                {
                    throw new ArgumentException("Ya existe una persona registrada con ese DNI.", nameof(persona));
                }

                persona.IdPersona = idPersonaInactiva;
                int idPaciente = dao.Reactivar(persona);
                reactivado = true;
                return idPaciente;
            }

            return dao.Alta(persona);
        }

        public void Modificar(Persona persona)
        {
            ValidarPersona(persona);

            if (dao.Modificar(persona) == 0)
            {
                throw new ArgumentException("No se encontró el paciente a modificar.", nameof(persona));
            }
        }

        private void ValidarPersona(Persona persona)
        {
            if (persona == null)
            {
                throw new ArgumentNullException(nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.DNI)
                || !long.TryParse(persona.DNI, out long dniNum)
                || dniNum <= 0
                || persona.DNI.Length < 7
                || persona.DNI.Length > 8)
            {
                throw new ArgumentException("El DNI debe ser un número de 7 u 8 dígitos.", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Nombre) || persona.Nombre.Trim().Length > 50 || !RxNombre.IsMatch(persona.Nombre.Trim()))
            {
                throw new ArgumentException("Ingrese un nombre válido (solo letras).", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Apellido) || persona.Apellido.Trim().Length > 50 || !RxNombre.IsMatch(persona.Apellido.Trim()))
            {
                throw new ArgumentException("Ingrese un apellido válido (solo letras).", nameof(persona));
            }

            if (persona.Sexo != 'F' && persona.Sexo != 'M' && persona.Sexo != 'O' && persona.Sexo != 'X')
            {
                throw new ArgumentException("Seleccione el sexo.", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Nacionalidad))
            {
                throw new ArgumentException("Seleccione la nacionalidad.", nameof(persona));
            }

            if (persona.FechaNacimiento == default(DateTime) || persona.FechaNacimiento.Date > DateTime.Today)
            {
                throw new ArgumentException("La fecha de nacimiento no es válida.", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Direccion))
            {
                throw new ArgumentException("Ingrese la dirección.", nameof(persona));
            }

            if (persona.IdLocalidad <= 0)
            {
                throw new ArgumentException("Seleccione la localidad.", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Telefono) || !RxTelefono.IsMatch(persona.Telefono.Trim()))
            {
                throw new ArgumentException("Ingrese un teléfono válido.", nameof(persona));
            }

            if (string.IsNullOrWhiteSpace(persona.Email) || persona.Email.Trim().Length > 120 || !RxEmail.IsMatch(persona.Email.Trim()))
            {
                throw new ArgumentException("Ingrese un correo electrónico válido.", nameof(persona));
            }
        }

        public int ObtenerCantidadPorMedico(string legajo)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                return 0;
            }

            return dao.ObtenerCantidadPorMedico(legajo);
        }

        public List<MisPacienteListado> ListarPorMedico(string legajo, string texto, string ultimoTurno)
        {
            if (string.IsNullOrWhiteSpace(legajo))
            {
                return new List<MisPacienteListado>();
            }

            DateTime? desde = null;
            DateTime? hasta = null;
            DateTime primeroDelMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            switch (ultimoTurno)
            {
                case "ESTE":
                    desde = primeroDelMes;
                    hasta = primeroDelMes.AddMonths(1);
                    break;
                case "ANTERIOR":
                    desde = primeroDelMes.AddMonths(-1);
                    hasta = primeroDelMes;
                    break;
            }

            return dao.ListarPorMedico(legajo, texto, desde, hasta);
        }

    }
}
