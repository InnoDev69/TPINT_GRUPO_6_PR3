using System.Configuration;
using System.Data.SqlClient;

namespace Vistas.Datos
{
    public class ConexionBD
    {
        private const string NombreCadena = "ClinicaDB";

        // Solo se usa si el Web.config no trae la cadena "ClinicaDB" (por ejemplo, si alguien
        // pisa el archivo). Lo normal es que la cadena venga del Web.config.
        private const string CadenaPorDefecto = "Data Source=localhost\\sqlexpress; Initial Catalog=ClinicaDB; Integrated Security=True";

        private readonly string cadenaConexion = LeerCadena();

        private static string LeerCadena()
        {
            ConnectionStringSettings config = ConfigurationManager.ConnectionStrings[NombreCadena];

            if (config != null && !string.IsNullOrWhiteSpace(config.ConnectionString))
            {
                return config.ConnectionString;
            }

            return CadenaPorDefecto;
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
