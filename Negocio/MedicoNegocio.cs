using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class MedicoNegocio
    {
        private readonly MedicoDatos dao = new MedicoDatos();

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

            dao.DarDeBaja(legajo);
        }
        public void Alta(Persona persona, Medico medico, Usuarios usuario, List<int> dias, TimeSpan horaDesde, TimeSpan horaHasta)
        {
            if (persona == null) throw new ArgumentNullException(nameof(persona));
            if (medico == null) throw new ArgumentNullException(nameof(medico));
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            dao.Alta(persona, medico, usuario, dias, horaDesde, horaHasta);
        }
    }
}
