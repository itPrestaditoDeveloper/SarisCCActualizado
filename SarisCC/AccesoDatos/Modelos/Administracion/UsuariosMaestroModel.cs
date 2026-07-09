using Newtonsoft.Json;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Administracion
{
    public class UsuariosMaestroModel
    {
        public int fiIDUsuario { get; set; }
        public string? fcIdAspNetUser { get; set; }
        public string? fcPrimerNombre { get; set; }
        public string? fcSegundoNombre { get; set; }
        public string? fcPrimerApellido { get; set; }
        public string? fcSegundoApellido { get; set; }
        public string? fcNombreCorto { get; set; }
        public string? fcCorreo { get; set; }
        public int fiIdAreaAsignada { get; set; }
        public string? fcNombreArea { get; set; }
        public int fiIDPuesto { get; set; }
        public string? fcNombrePuesto { get; set; }
        public int fiIDJefeInmediato { get; set; }
        public string? fcNombreJefeInmediato { get; set; }
        public string? fcDocumentoIdentificacion { get; set; }
        public string? fcTelefonoMovil { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string? fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string? fcUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }
        public int fiIdRol { get; set; }
        public int fiIncidentesActivos { get; set; }
        
        //////Apartado de Identity
        
        public string fcPassword { get; set; }
        public string fcPasswordActual { get; set; }
        public string fcPasswordNueva { get; set; }
        public bool fbLockoutEnabled { get; set; }
        public bool fbRecordarme { get; set; }
        public string? fcIdRol { get; set; }
        public string? fcRol { get; set; }

        public string? fjPermisos { get; set; }
        public List<PermisosModel> flPermisos
        {
            get => string.IsNullOrEmpty(fjPermisos) ? [] : JsonConvert.DeserializeObject<List<PermisosModel>>(fjPermisos);
        }

    }


    public class UsuariosIncidentes
    {
        public int fiIDUsuario { get; set; }
        public int fiIncidentesActivos { get; set; }
        public int fiActivosComoAsignado { get; set; }
        public int fiActivosComoSolicitante { get; set; }
        //public string? fjIncidentes { get; set; }
        public List<IncidenteItem>? fjIncidentes { get; set; }

    }
    public class IncidenteItem
    {
        public int fiIDIncidente { get; set; }
    }
}
