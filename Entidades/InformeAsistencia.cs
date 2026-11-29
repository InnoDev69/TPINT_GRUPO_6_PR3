using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class InformeAsistencia
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int TotalTurnos { get; set; }
        public int CantidadPresentes { get; set; }
        public int CantidadAusentes { get; set; }
        public int CantidadPendientes { get; set; }
        public decimal PorcentajePresentes { get; set; }
        public decimal PorcentajeAusentes { get; set; }
    }
}