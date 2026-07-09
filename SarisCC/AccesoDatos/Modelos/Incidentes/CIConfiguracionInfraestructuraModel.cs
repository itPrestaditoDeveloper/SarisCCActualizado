using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes
{
    public class CIConfiguracionInfraestructuraModel
    {

        public int fiIDCIConfiguracion { get; set; }
        public string? fcConfiguracion { get; set; }
        public int fiIDCI { get; set; }
        public string? fcNombreCI { get; set; }
        public int fiIDPais { get; set; }
        public string? fcNombrePais { get; set; }
        public int fiIDRegion { get; set; }
        public string? fcNombreRegion { get; set; }
        public int fiIDCiudad { get; set; }
        public string? fcNombreCiudad { get; set; }
        public string? fcLatitud { get; set; }
        public string? fcLongitud { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string? fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string? fcUsuarioModificador { get; set; }
        public string? fdFechaModificacion { get; set; }
        
        
    }
}
