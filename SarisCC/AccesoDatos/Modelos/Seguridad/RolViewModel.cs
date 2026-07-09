using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Seguridad
{
    public class RolViewModel
    {
        public string fcIdRol { get; set; } = default!;
        public string fcNombreRol { get; set; } = default!;
        public bool fbEstado { get; set; }
        public int fiIdUsuarioCreacion { get; set; }
        public string? fcUsuarioCreacion { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificacion { get; set; }
        public string? fcUsuarioModificacion { get; set; }
        public DateTime fdFechaModificacion { get; set; }
        public string? fjPermisos { get; set; }
        public List<PermisosModel> flPermisos
        {
            get => string.IsNullOrEmpty(fjPermisos) ? [] : JsonConvert.DeserializeObject<List<PermisosModel>>(fjPermisos);
        }
        public List<int> fliIdPermisos { get; set; } = new List<int>();

    }
}
