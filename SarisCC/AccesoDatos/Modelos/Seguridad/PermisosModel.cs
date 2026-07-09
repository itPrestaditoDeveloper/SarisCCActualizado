using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Seguridad
{
    public class PermisosModel
    {
        public int fiIDPermiso { get; set; }
        public string? fcTipo { get; set; }
        public string? fcValor { get; set; }
        public string? fcDescripcion { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }
        public string? fcRoleId { get; set; }

        public bool fbChequeado { get; set; }

    }

    public class PermisosTVP
    {
        public int fiIDPermiso { get; set; }
        public string? fcTipo { get; set; }
        public string? fcValor { get; set; }
        public string? fcDescripcion { get; set; }
    }
}
