using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Medico
    {
        public string Legajo { get; set; }
        public int IdPersona {  get; set; }
        public int IdEspecialidad {  get; set; }
        public bool EstadoRegistro {  get; set; }

    }
    public class MedicoEdicion
    {
        public string Legajo { get; set; }
        public int IdPersona { get; set; }
        public int IdEspecialidad { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public char Sexo { get; set; }
        public string Nacionalidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }
        public int IdLocalidad { get; set; }
        public int IdProvincia { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
    }
    public class MedicoHorarioItem
    {
        public int IdDia { get; set; }
        public TimeSpan HoraDesde { get; set; }
        public TimeSpan HoraHasta { get; set; }
    }
}
