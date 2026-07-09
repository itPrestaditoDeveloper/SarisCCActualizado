using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SarisCC.AccesoDatos.Modelos.Incidentes
{
    public class IncidenteBitacoraModel
    {

        public int fiIDBitacora { get; set; }
        public int fiIDIncidente { get; set; }
        public DateTime fdFechaEvento { get; set; }
        public int fiIDUsuarioAccion { get; set; }
        public string? fcUsuarioAccion { get; set; }
        public int fiIDTipoBitacora { get; set; }
        public string? fcTipoBitacora { get; set; }
        public string? fcDescripcion { get; set; }
        public int fiEstadoAnterior { get; set; }
        public string? fcEstadoAnterior { get; set; }
        public int fiEstadoNuevo { get; set; }
        public string? fcEstadoNuevo { get; set; }
        public int fiUsuarioAsignadoAnterior { get; set; }
        public string? fcUsuarioAsignadoAnterior { get; set; }
        public int fiUsuarioAsignadoNuevo { get; set; }
        public string? fcUsuarioAsignadoNuevo { get; set; }
        public string? fcComentario { get; set; }
        public string? fjAdjuntos { get; set; }

        public string? fnSegundosTransicion { get; set; }
        public string? fcDuracionTransicion { get; set; }

    }
}
