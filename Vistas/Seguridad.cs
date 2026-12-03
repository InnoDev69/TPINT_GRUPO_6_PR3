using System;
using System.IO;
using System.Web;

namespace Vistas
{
    // Reglas de acceso por rol, en un solo lugar. Las usan el Master (para proteger
    // todas las paginas) y el Login (para decidir a donde mandar a cada rol).
    public static class Seguridad
    {
        public const string PaginaLogin = "~/Login.aspx";
        public const string InicioAdministrador = "~/Default.aspx";
        public const string InicioMedico = "~/MisTurnos.aspx";

        // Paginas exclusivas del medico. Cualquier otra pagina que use el Master
        // es exclusiva del administrador (se niega por defecto: una pagina nueva
        // queda protegida aunque nadie se acuerde de agregarla aca).
        private static readonly string[] PaginasMedico = { "MisTurnos.aspx", "MisPacientes.aspx" };

        public static bool EsMedico(string rol)
        {
            return !string.IsNullOrEmpty(rol)
                && (rol.StartsWith("Med", StringComparison.OrdinalIgnoreCase)
                    || rol.StartsWith("M\u00e9d", StringComparison.OrdinalIgnoreCase));
        }

        public static bool EsAdministrador(string rol)
        {
            return !string.IsNullOrEmpty(rol)
                && rol.StartsWith("Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static string PaginaInicio(string rol)
        {
            return EsMedico(rol) ? InicioMedico : InicioAdministrador;
        }

        // Devuelve null si el usuario puede ver la pagina actual, o la URL a la que
        // hay que redirigirlo si no hay sesion o la pagina no corresponde a su rol.
        public static string ObtenerRedireccion(HttpContext contexto)
        {
            if (contexto.Session == null
                || contexto.Session["Usuario"] == null
                || contexto.Session["Rol"] == null)
            {
                return PaginaLogin;
            }

            string rol = Convert.ToString(contexto.Session["Rol"]);
            bool medico = EsMedico(rol);
            bool admin = EsAdministrador(rol);

            if (!medico && !admin)
            {
                contexto.Session.Clear();
                return PaginaLogin;
            }

            string pagina = Path.GetFileName(contexto.Request.AppRelativeCurrentExecutionFilePath);
            bool paginaDeMedico = Array.Exists(PaginasMedico,
                p => string.Equals(p, pagina, StringComparison.OrdinalIgnoreCase));

            if (medico && !paginaDeMedico)
            {
                return InicioMedico;
            }

            if (admin && paginaDeMedico)
            {
                return InicioAdministrador;
            }

            return null;
        }
    }
}
