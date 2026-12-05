using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class MisPacienteListado
    {
        public string DNI { get; set; }
        public string Paciente { get; set; }
        public string Sexo { get; set; }
        public string Localidad { get; set; }
        public string Telefono { get; set; }
        public DateTime UltimoTurno { get; set; }

    }
}
