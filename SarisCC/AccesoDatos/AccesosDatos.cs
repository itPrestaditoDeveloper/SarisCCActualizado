using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AccesoDatos
{
    public class AccesosDatos
    {
        //este apartado sera para recorrer las diferentes conexciones a las diferentes base de Datos 
        public static string SarrisConeccion { get => "DBMaquinaLocal"; }
    }
}
