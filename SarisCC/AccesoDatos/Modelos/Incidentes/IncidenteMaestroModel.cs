using Microsoft.AspNetCore.Http;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using SarisCC.AccesoDatos.Propiedades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes
{
    public class IncidenteMaestroModel
    {
        public int fiIDIncidente { get; set; }
        public string? fcCodigoIncidente { get; set; }
        public string? fcTituloIncidente { get; set; }
		public string? fcDescripcionIncidente { get; set; }
        public int fiIDIncidentePadre { get; set; }
        public int fiIDEstado { get; set; }
        public string? fcNombreEstado { get; set; }
        public string? fcClasseColor { get; set; }
        public int fiMotivoEstado { get; set; }
        public string? fcNombreMotivo { get; set; }
        public int fiIDCategoria { get; set; }
        public string? fcNombreCategoria { get; set; }
        public int fiIDTipoIncidente { get; set; }
        public string? fcNombreTipo { get; set; }
        public int fiIDImpacto { get; set; }
        public string? fcNombreImpacto { get; set; }
        public int fiIDUrgencia { get; set; }
        public string? fcNombreUrgencia { get; set; }
        public int fiIDPrioridad { get; set; }
        public string? fcNombrePrioridad { get; set; }
        public int fiIDPlataforma { get; set; }
        public string? fcNombrePlataforma { get; set; }
        public int fiIDAreaAsignada { get; set; }
        public string? fcAreaAsignada { get; set; }
        public int fiIDAreaSolicitante { get; set; }
        public string? fcAreaSolicitante { get; set; }
        public int fiIDUsuarioSolicitante { get; set; }
        public string? fcUsuarioSolicitante { get; set; }
        public int fiIDUsuarioAsignado { get; set; }
        public string? fcUsuarioAsignado { get; set; }
        public DateTime fdFechaIncidente { get; set; }
        public DateTime fdFechaSolucion { get; set; }
        public int fiCategoriaResolucion { get; set; }
        public string? fcCategoriaResolucion { get; set; }
        public int fiSubCategoriaResolucion { get; set; }
        public string? fcSubCategoriaSolucion { get; set; }
        public DateTime fdFechadeCierre { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string? fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string? fcUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }
        public DateTime fdFechaAlarmaDeteccion { get; set; }

        public string? fcServiciosAfectados { get; set; }
        public string? fcCIs { get; set; }
        public string? fcClasificacionCI { get; set; }
        public string? fcPais { get; set; }
        public string? fcRegion { get; set; }
        public string? fcCiudad { get; set; }
        public string? fcLongitud { get; set; }
        public DateTime? fdFechaLimiteSLA { get; set; }
        public string? fcSLACumplido { get; set; }


        //
        public string? fcComentario { get; set; }

        

        
        public string? fjServiciosAfectados { get; set; }
        public string? fjConfiguracionInfr { get; set; }
        public string? fjArchivosAdjuntos { get; set; }

        public List<IncidenteAdjunto> flAdjuntos { get; set; } = new List<IncidenteAdjunto>();
        public List<ServiciosAfectadosModel> flServiciosAfectados
        {
            get => string.IsNullOrEmpty(fjServiciosAfectados) ? [] : JsonConvert.DeserializeObject<List<ServiciosAfectadosModel>>(fjServiciosAfectados);
        }
        public List<CIConfiguracionInfraestructuraModel> flConfiguracionInfraEstructura
        {
            get => string.IsNullOrEmpty(fjConfiguracionInfr) ? [] : JsonConvert.DeserializeObject<List<CIConfiguracionInfraestructuraModel>>(fjConfiguracionInfr);
        }
        public List<IncidenteAdjunto> flArchivosAdjuntos
        {
            get => string.IsNullOrEmpty(fjArchivosAdjuntos) ? [] : JsonConvert.DeserializeObject<List<IncidenteAdjunto>>(fjArchivosAdjuntos);
        }


        public List<IFormFile> Archivos { get; set; } = new(); //para los archivos guardados 


        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////////
        /// </summary>

        // DataTable para el modelo
        //public DataTable ftIncidenteMaestro
        //{
        //    get => DataTableConverter.ToDataTable(this,
        //        nameof(fcTituloIncidente), nameof(fcDescripcionIncidente), nameof(fiIDIncidentePadre),
        //        nameof(fiIDEstado), nameof(fiMotivoEstado), nameof(fiIDCategoria), nameof(fiIDTipoIncidente),
        //        nameof(fiIDImpacto), nameof(fiIDUrgencia), nameof(fiIDPrioridad), nameof(fiIDPlataforma),
        //        nameof(fiIDAreaAsignada), nameof(fiIDAreaSolicitante), nameof(fiIDUsuarioSolicitante),
        //        nameof(fiIDUsuarioAsignado), nameof(fdFechaIncidente), nameof(fdFechaSolucion),
        //        nameof(fdFechadeCierre), nameof(fiCategoriaResolucion), nameof(fiSubCategoriaResolucion),
        //        nameof(fiIdUsuarioCreador), nameof(fiIdUsuarioModificador), nameof(fdFechaAlarmaDeteccion));
        //}
        //public DataTable ftAdjuntos
        //{
        //    get => DataTableConverter.ToDataTable(flAdjuntos,
        //        nameof(IncidenteAdjunto.fiIDIncidente), nameof(IncidenteAdjunto.fcNombreArchivo),
        //        nameof(IncidenteAdjunto.fcTipoArchivo), nameof(IncidenteAdjunto.fcDescripcion));
        //}
        //public DataTable ftServiciosAfectados
        //{
        //    get => DataTableConverter.ToDataTable(flServiciosAfectados,
        //        nameof(ServiciosAfectadosModel.fiIDServicioAfectado), nameof(ServiciosAfectadosModel.fcNombreServicio),
        //        nameof(ServiciosAfectadosModel.fcDescripcion));
        //}

        //// DataTable para CIs
        //public DataTable ftCIs
        //{
        //    get => DataTableConverter.ToDataTable(flConfiguracionInfraEstructura,
        //        nameof(CIConfiguracionInfraestructuraModel.fiIDCIConfiguracion),
        //        nameof(CIConfiguracionInfraestructuraModel.fcConfiguracion));
        //}


        //-----------------------------------------------------------------
        // Procesar archivos
        //public async Task ProcesarArchivosAsync()
        //{
        //    flAdjuntos.Clear();
        //    if (Archivos != null && Archivos.Any())
        //    {
        //        foreach (var archivo in Archivos)
        //        {
        //            if (archivo != null && archivo.Length > 0)
        //            {
        //                var nombreArchivo = Path.GetFileNameWithoutExtension(archivo.FileName);
        //                var extension = Path.GetExtension(archivo.FileName).TrimStart('.');
        //                var rutaDestino = Path.Combine("Documentos", "Ticket", $"Ticket_{fiIDIncidente}", $"{nombreArchivo}.{extension}");
        //                //Directory.CreateDirectory(Path.GetDirectoryName(rutaDestino));
        //                //using (var stream = new FileStream(rutaDestino, FileMode.Create))
        //                //{
        //                //    await archivo.CopyToAsync(stream);
        //                //}
        //                flAdjuntos.Add(new IncidenteAdjunto
        //                {
        //                    fiIDIncidente = fiIDIncidente,
        //                    fcNombreArchivo = nombreArchivo,
        //                    fcTipoArchivo = extension,
        //                    fcDescripcion = "Documento al crear el incidente"
        //                });
        //            }
        //        }
        //    }
        //}


    }

    public class RespuestaIncidenteGuardadoModel
    {
        public int fiIDIncidente { get; set; }
        public int fiIDBitacora { get; set; }
        public int fiIDComentario { get; set; }
    }
    public class IncidenteAdjunto
    {
        public int fiIDAdjunto { get; set; }
        public int fiIDIncidente { get; set; }
        public int fiIDComentario { get; set; }
        public int fiIDBitacora { get; set; }
        public int fiIDUsuario { get; set; }
        public DateTime fdFechaRegistro { get; set; }
        public string? fcNombreArchivo { get; set; }
        public string? fcTipoArchivo { get; set; }
        public string? fcRutaArchivo { get; set; }
        public string? fcDescripcion { get; set; }
        

    }
}
