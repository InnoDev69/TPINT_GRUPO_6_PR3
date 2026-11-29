using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class InformeEspecialidad
    {
        public int IdEspecialidad { get; set; }
        public string Especialidad { get; set; }
        public int CantidadTurnos { get; set; }
        public int CantidadPresentes { get; set; }
        public int CantidadAusentes { get; set; }
        public decimal PorcentajeTurnos { get; set; }
    }
}