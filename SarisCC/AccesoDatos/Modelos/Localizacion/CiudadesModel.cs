using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Localizacion
{
    public class CiudadesModel
    {
        public int fiIDCiudad { get; set; }
        public string fcNombreCiudad { get; set; }
        public int fiIDRegion { get; set; }
        public string fcNombreRegion { get; set; }
        public int fiIDPais { get; set; }
        public string fcNombrePais { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string fcUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }
    }
}
