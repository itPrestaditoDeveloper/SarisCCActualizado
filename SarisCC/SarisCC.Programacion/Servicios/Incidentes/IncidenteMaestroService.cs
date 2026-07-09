using System;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Incidentes
{
    public class IncidenteMaestroService
    {
        private readonly IncidenteMaestroRepository _incidenteMaestroRepository;
        private readonly IWebHostEnvironment _env;
        public IncidenteMaestroService(IncidenteMaestroRepository incidenteMaestroRepository, IWebHostEnvironment env)
        {
            _incidenteMaestroRepository = incidenteMaestroRepository;
            _env = env;
        }

        public async Task<IEnumerable<IncidenteMaestroModel>> ListadoAsync(CancellationToken ct = default)
        {
            try
            {
                return await _incidenteMaestroRepository.ListarAsync();
            }
            catch (Exception ex)
            {
                return Array.Empty<IncidenteMaestroModel>();
            }
        }

        public async Task<IEnumerable<IncidenteMaestroModel>> ListadoCerradosAsync(CancellationToken ct = default)
        {
            try
            {
                return await _incidenteMaestroRepository.ListarCerradosAsync();
            }
            catch (Exception ex)
            {
                return Array.Empty<IncidenteMaestroModel>();
            }
        }

        public async Task<IEnumerable<IncidenteBitacoraModel>> Bitacora(int fiIdIncidente)
        {
            try
            {
                return await _incidenteMaestroRepository.Bitacora(fiIdIncidente);
            }
            catch (Exception ex)
            {
                return Array.Empty<IncidenteBitacoraModel>();
            }
        }


        public async Task<IncidenteMaestroModel?> ObtenerPorIDAsync(int fiIDIncidencia)
        {
            try
            {
                return await _incidenteMaestroRepository.ObtenerPorIDAsync(fiIDIncidencia);
            }
            catch
            {
                return new IncidenteMaestroModel();
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteMaestroModel model)
        {
            try
            {
                var archivosPendientes = PrepararAdjuntos(model,"Documento al crear el incidente");

                model.fdFechaIncidente = DateTime.Now;
                model.fdFechaSolucion = DateTime.Now;
                model.fdFechadeCierre = DateTime.Now;

                var respuesta = await _incidenteMaestroRepository.InsertarAsync(model);

                if (respuesta.fbSucces)
                {
                    var data = respuesta.Modelo<RespuestaIncidenteGuardadoModel>();

                    if (data != null && data.fiIDIncidente > 0)
                    {
                        await GuardarArchivosFisicosAsync(
                            archivosPendientes,
                            data.fiIDIncidente);
                    }
                }

                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Insertar Insidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EditarAsync(IncidenteMaestroModel model)
        {
            try
            {
                //no se puede editar de momento por que no se a creado tal procedimiento XD 
                model.fdFechaIncidente = DateTime.Now;
                model.fdFechaSolucion = DateTime.Now;
                model.fdFechadeCierre = DateTime.Now;
                var Enviardatos = await _incidenteMaestroRepository.ActualizarAsync(model);
                return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Insertar Insidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> ReasignarArea(IncidenteMaestroModel model)
        {
            try
            {
                var Enviardatos = await _incidenteMaestroRepository.ReasignarArea(model);
                return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Reasignar Area: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> AsignarUsuario(IncidenteMaestroModel model)
        {
            try
            {
                var Enviardatos = await _incidenteMaestroRepository.AsignarUsuario(model);
                return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Asignar Usuario: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }
        public async Task<RespuestaModel> PonerEnAtencion(IncidenteMaestroModel model)
        {
            try
            {

                var archivosPendientes = PrepararAdjuntos(model, "Documento puesto en Atencion el incidente");

                var respuesta = await _incidenteMaestroRepository.PonerEnProceso(model);

                if (respuesta.fbSucces && model.fiIDIncidente > 0)
                {
                    await GuardarArchivosFisicosAsync(archivosPendientes, model.fiIDIncidente);
                }

                return respuesta;
                //model.flAdjuntos = model.Archivos.Select(a => new IncidenteAdjunto
                //{
                //    fiIDIncidente = 0,
                //    fcNombreArchivo = a.FileName,
                //    fcTipoArchivo = Path.GetExtension(a.FileName).TrimStart('.'),
                //    fcDescripcion = "Documento al crear el incidente"
                //}).ToList();
                //model.flAdjuntos = await GuardarArchivosAsync(model, "Documento puesto en Atencion el incidente");
                //var Enviardatos = await _incidenteMaestroRepository.PonerEnProceso(model);
                //return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Poner en Proceso: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }
        public async Task<RespuestaModel> PonerEnPausa(IncidenteMaestroModel model)
        {
            try
            {
                var archivosPendientes = PrepararAdjuntos(model, "Documento al Pausar el incidente");

                var respuesta = await _incidenteMaestroRepository.PonerEnPausa(model);

                if (respuesta.fbSucces && model.fiIDIncidente > 0)
                {
                    await GuardarArchivosFisicosAsync(archivosPendientes, model.fiIDIncidente);
                }

                return respuesta;
                //model.flAdjuntos = model.Archivos.Select(a => new IncidenteAdjunto
                //{
                //    fiIDIncidente = 0,
                //    fcNombreArchivo = a.FileName,
                //    fcTipoArchivo = Path.GetExtension(a.FileName).TrimStart('.'),
                //    fcDescripcion = "Documento al crear el incidente"
                //}).ToList();
                //model.flAdjuntos = await GuardarArchivosAsync(model, "Documento al Pausar el incidente");
                //var Enviardatos = await _incidenteMaestroRepository.PonerEnPausa(model);
                //return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Poner en Pausa: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }
        public async Task<RespuestaModel> PonerEnResolver(IncidenteMaestroModel model)
        {
            try
            {
                var archivosPendientes = PrepararAdjuntos(model, "Documento en Resolver el incidente");

                var respuesta = await _incidenteMaestroRepository.PonerEnValidacion(model);

                if (respuesta.fbSucces && model.fiIDIncidente > 0)
                {
                    await GuardarArchivosFisicosAsync(archivosPendientes, model.fiIDIncidente);
                }

                return respuesta;
                //model.flAdjuntos = model.Archivos.Select(a => new IncidenteAdjunto
                //{
                //    fiIDIncidente = 0,
                //    fcNombreArchivo = a.FileName,
                //    fcTipoArchivo = Path.GetExtension(a.FileName).TrimStart('.'),
                //    fcDescripcion = "Documento al crear el incidente"
                //}).ToList();
                //model.flAdjuntos = await GuardarArchivosAsync(model, "Documento en Resolver el incidente");
                //var Enviardatos = await _incidenteMaestroRepository.PonerEnValidacion(model);
                //return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Validar Incidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> CerrarIncidente(IncidenteMaestroModel model)
        {
            try
            {
                var archivosPendientes = PrepararAdjuntos(model, "Documento al Cerrar el incidente");

                var respuesta = await _incidenteMaestroRepository.CerrarIncidente(model);

                if (respuesta.fbSucces && model.fiIDIncidente > 0)
                {
                    await GuardarArchivosFisicosAsync(archivosPendientes, model.fiIDIncidente);
                }

                return respuesta;
                //model.flAdjuntos = model.Archivos.Select(a => new IncidenteAdjunto
                //{
                //    fiIDIncidente = 0,
                //    fcNombreArchivo = a.FileName,
                //    fcTipoArchivo = Path.GetExtension(a.FileName).TrimStart('.'),
                //    fcDescripcion = "Documento al crear el incidente"
                //}).ToList();
                //model.flAdjuntos = await GuardarArchivosAsync(model, "Documento al Cerrar el incidente");
                //var Enviardatos = await _incidenteMaestroRepository.CerrarIncidente(model);
                //return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Cerrar Incidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        //Ediciones Especificas en el Incidente 
        public async Task<RespuestaModel> EditarServiciosAfectados(IncidenteMaestroModel model)
        {
            try
            {
                var Enviardatos = await _incidenteMaestroRepository.ActualizarServiciosAfectadosAsync(model);
                return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Editar Servicios Afectados Incidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EditarCIS(IncidenteMaestroModel model)
        {
            try
            {
                var Enviardatos = await _incidenteMaestroRepository.ActualizarCisAsync(model);
                return Enviardatos;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Editar CIS Incidente: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EditarDocumentos(IncidenteMaestroModel model)
        {
            try
            {
                var archivosPendientes = PrepararAdjuntos(model,"Documento al editar el incidente");

                var respuesta = await _incidenteMaestroRepository.InsertarAdjuntosAsync(model);

                if (respuesta.fbSucces && model.fiIDIncidente > 0)
                {
                    await GuardarArchivosFisicosAsync(archivosPendientes,model.fiIDIncidente);
                }

                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Actualizar Documentos: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }



        //Buscar en que otro sitio puedo poner este metodo para que cualquier servicio pueda usarlo 
        private sealed class ArchivoPendiente
        {
            public IFormFile Archivo { get; set; } = default!;
            public string NombreSinExtension { get; set; } = string.Empty;
            public string ExtensionSinPunto { get; set; } = string.Empty;
        }

        private static readonly HashSet<string> ExtensionesPermitidas = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp",
            ".pdf", ".doc", ".docx",
            ".xls", ".xlsx",
            ".zip", ".rar", ".7z"
        };

        private static string LimpiarNombreArchivo(string nombreArchivo)
        {
            var nombre = Path.GetFileNameWithoutExtension(nombreArchivo);

            if (string.IsNullOrWhiteSpace(nombre))
                nombre = "archivo";

            foreach (var caracter in Path.GetInvalidFileNameChars())
            {
                nombre = nombre.Replace(caracter, '_');
            }

            if (nombre.Length > 140)
                nombre = nombre.Substring(0, 140);

            return nombre.Trim();
        }

        private List<ArchivoPendiente> PrepararAdjuntos(
            IncidenteMaestroModel model,
            string descripcion)
        {
            var pendientes = new List<ArchivoPendiente>();
            model.flAdjuntos = new List<IncidenteAdjunto>();

            if (model.Archivos == null || !model.Archivos.Any())
                return pendientes;

            foreach (var archivo in model.Archivos.Where(a => a != null && a.Length > 0))
            {
                var nombreOriginal = Path.GetFileName(archivo.FileName);
                var extensionConPunto = Path.GetExtension(nombreOriginal);

                if (string.IsNullOrWhiteSpace(extensionConPunto))
                    throw new InvalidOperationException("El archivo no tiene extensión.");

                if (!ExtensionesPermitidas.Contains(extensionConPunto))
                    throw new InvalidOperationException($"Extensión no permitida: {extensionConPunto}");

                var extensionSinPunto = extensionConPunto.TrimStart('.').ToLowerInvariant();

                // IMPORTANTE:
                // fcNombreArchivo debe ir SIN extensión porque el SP agrega .fcTipoArchivo
                var nombreSinExtension = LimpiarNombreArchivo(nombreOriginal);

                // Para evitar sobreescribir archivos con el mismo nombre.
                nombreSinExtension = $"{nombreSinExtension}_{Guid.NewGuid().ToString("N")[..8]}";

                model.flAdjuntos.Add(new IncidenteAdjunto
                {
                    fiIDIncidente = model.fiIDIncidente,
                    fcNombreArchivo = nombreSinExtension,
                    fcTipoArchivo = extensionSinPunto,
                    fcDescripcion = descripcion
                });

                pendientes.Add(new ArchivoPendiente
                {
                    Archivo = archivo,
                    NombreSinExtension = nombreSinExtension,
                    ExtensionSinPunto = extensionSinPunto
                });
            }

            return pendientes;
        }

        private async Task GuardarArchivosFisicosAsync(
            List<ArchivoPendiente> archivos,
            int fiIDIncidente)
        {
            if (archivos == null || archivos.Count == 0)
                return;

            var carpetaFisica = Path.Combine(
                _env.WebRootPath,
                "Documentos",
                "Ticket",
                $"Ticket_{fiIDIncidente}");

            Directory.CreateDirectory(carpetaFisica);

            foreach (var item in archivos)
            {
                var nombreFinal = $"{item.NombreSinExtension}.{item.ExtensionSinPunto}";
                var rutaFisica = Path.Combine(carpetaFisica, nombreFinal);

                await using var stream = new FileStream(rutaFisica, FileMode.CreateNew);
                await item.Archivo.CopyToAsync(stream);
            }
        }

    }
}
