using System;

namespace Entidades
{
    // la hora puntual de la agenda de un medico en un dia dado, libre u ocupada por un turno
    public class FranjaHoraria
    {
        public TimeSpan Hora { get; set; }
        public bool Disponible { get; set; }
        public string Paciente { get; set; }
        public string Estado { get; set; }
    }
}