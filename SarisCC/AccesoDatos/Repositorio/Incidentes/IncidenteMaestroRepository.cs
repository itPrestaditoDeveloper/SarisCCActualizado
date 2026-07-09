using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos.Incidentes.ModelosTipoTablaSQL;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Propiedades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Incidentes
{
    public class IncidenteMaestroRepository
    {
        private readonly IConfiguration _config;
        public IncidenteMaestroRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IEnumerable<IncidenteMaestroModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidenteMaestroModel>(NombreProcedimientos.sp_IncidentesMaestro_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidenteMaestroModel>> ListarCerradosAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidenteMaestroModel>(NombreProcedimientos.sp_IncidentesMaestro_Listar_Cerrados, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidenteMaestroModel> ObtenerPorIDAsync(int fiIDIncidente)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", fiIDIncidente);
            var result = await db.QueryFirstOrDefaultAsync<IncidenteMaestroModel>(NombreProcedimientos.sp_IncidentesMaestro_Obtener_ID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteMaestroModel modelo)
        {
            try
            {
                var ftIncidentes = MapeadorGlobal.Mapper.Map<IncidenteMaestroTVP>(modelo);
                var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
                var ftServiciosAfectados = MapeadorGlobal.Mapper.Map<List<IncidenteServiciosAfectadosTVP>>(modelo.flServiciosAfectados);
                var ftCIs = MapeadorGlobal.Mapper.Map<List<IncidenteCISTVP>>(modelo.flConfiguracionInfraEstructura);

                await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));

                await db.OpenAsync();
                var p = new DynamicParameters();
                var incidentes = new List<IncidenteMaestroTVP> { ftIncidentes };
                
                p.Add("@ptIncidenteMaestro", incidentes.ToDataTable().AsTableValuedParameter("tt_IncidentesMaestro"));
                p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
                p.Add("@ptServicios", ftServiciosAfectados.ToDataTable().AsTableValuedParameter("tt_IncidenteServicioAfectado"));
                p.Add("@ptCIs", ftCIs.ToDataTable().AsTableValuedParameter("tt_IncidenteCI"));


                p.Add("@piIDUsuarioAsignado", modelo.fiIDUsuarioAsignado);
                p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
                p.Add("@pcComentario", modelo.fcComentario);
                var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Insertar, p, commandType: CommandType.StoredProcedure);
                await db.CloseAsync();

                //Deserializar fjData
                //if (result.fbSucces && !string.IsNullOrEmpty(result.fjData?.ToString()))
                //{
                //    result.fjData = JsonConvert.DeserializeObject<RespuestaIncidenteModel>(result.fjData.ToString());
                //}

                return result;//new RespuestaModel { fiCodigo = 200, fcMensaje = $"Insertado Correctamente ", fbSucces = true };//result;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar el incidente: {ex.Message}",
                    fbSucces = false
                };
            }
            
        }


        public async Task<RespuestaModel> ReasignarArea(IncidenteMaestroModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piNuevaAreaAsignada", modelo.fiIDAreaAsignada);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@pcComentario", modelo.fcComentario);
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Reasignar_Area, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> AsignarUsuario(IncidenteMaestroModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piNuevoUsuarioAsignado", modelo.fiIDUsuarioAsignado);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@pcComentario", modelo.fcComentario);
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Asignar_Usuario, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
        public async Task<RespuestaModel> PonerEnProceso(IncidenteMaestroModel modelo)
        {
            var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@pcComentario", modelo.fcComentario);
            p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Poner_En_Proceso, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
        public async Task<RespuestaModel> PonerEnPausa(IncidenteMaestroModel modelo)
        {
            var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@piIDMotivoPausa", modelo.fiMotivoEstado);
            p.Add("@pcComentario", modelo.fcComentario);
            p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Poner_En_Pausa, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
        public async Task<RespuestaModel> PonerEnValidacion(IncidenteMaestroModel modelo)
        {
            var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@piCategoriaResolucion", modelo.fiCategoriaResolucion);
            p.Add("@piSubCategoriaResolucion", modelo.fiSubCategoriaResolucion);
            p.Add("@piMotivoEstado", modelo.fiMotivoEstado);
            p.Add("@pcComentario", modelo.fcComentario);
            p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Poner_Resuelto_Validacion, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> CerrarIncidente(IncidenteMaestroModel modelo)
        {
            var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", modelo.fiIDIncidente);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            p.Add("@pcComentario", modelo.fcComentario);
            p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Poner_Cerrado, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidenteBitacoraModel>> Bitacora(int fiIdIncidente)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDIncidente", fiIdIncidente);
            var result = await db.QueryAsync<IncidenteBitacoraModel>(NombreProcedimientos.sp_IncidentesMaestro_Timeline, p,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }



        public async Task<RespuestaModel> ActualizarAsync(IncidenteMaestroModel modelo)
        {
            try
            {
                var ftIncidentes = MapeadorGlobal.Mapper.Map<IncidenteMaestroTVP>(modelo);
                //var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
                //var ftServiciosAfectados = MapeadorGlobal.Mapper.Map<List<IncidenteServiciosAfectadosTVP>>(modelo.flServiciosAfectados);
                //var ftCIs = MapeadorGlobal.Mapper.Map<List<IncidenteCISTVP>>(modelo.flConfiguracionInfraEstructura);

                await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));

                await db.OpenAsync();
                var p = new DynamicParameters();
                var incidentes = new List<IncidenteMaestroTVP> { ftIncidentes };
                p.Add("@piIDIncidente", modelo.fiIDIncidente);
                p.Add("@ptIncidenteMaestro", incidentes.ToDataTable().AsTableValuedParameter("tt_IncidentesMaestro"));
                p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
                p.Add("@pcComentario", modelo.fcComentario);

                //p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
                //p.Add("@ptServicios", ftServiciosAfectados.ToDataTable().AsTableValuedParameter("tt_IncidenteServicioAfectado"));
                //p.Add("@ptCIs", ftCIs.ToDataTable().AsTableValuedParameter("tt_IncidenteCI"));


                //p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
                var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Actualizar, p, commandType: CommandType.StoredProcedure);
                await db.CloseAsync();

                //Deserializar fjData
                //if (result.fbSucces && !string.IsNullOrEmpty(result.fjData?.ToString()))
                //{
                //    result.fjData = JsonConvert.DeserializeObject<RespuestaIncidenteModel>(result.fjData.ToString());
                //}

                return result;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar el incidente: {ex.Message}",
                    fbSucces = false
                };
            }

        }

        public async Task<RespuestaModel> ActualizarServiciosAfectadosAsync(IncidenteMaestroModel modelo)
        {
            try
            {
                //var ftIncidentes = MapeadorGlobal.Mapper.Map<IncidenteMaestroTVP>(modelo);
                //var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
                var ftServiciosAfectados = MapeadorGlobal.Mapper.Map<List<IncidenteServiciosAfectadosTVP>>(modelo.flServiciosAfectados);
                //var ftCIs = MapeadorGlobal.Mapper.Map<List<IncidenteCISTVP>>(modelo.flConfiguracionInfraEstructura);

                await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));

                await db.OpenAsync();
                var p = new DynamicParameters();
                //var incidentes = new List<IncidenteMaestroTVP> { ftIncidentes };
                p.Add("@piIDIncidente", modelo.fiIDIncidente);
                p.Add("@ptServicios", ftServiciosAfectados.ToDataTable().AsTableValuedParameter("tt_IncidenteServicioAfectado"));
                p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
                p.Add("@pcComentario", modelo.fcComentario);

                //p.Add("@ptIncidenteMaestro", incidentes.ToDataTable().AsTableValuedParameter("tt_IncidentesMaestro"));
                //p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
                //p.Add("@ptCIs", ftCIs.ToDataTable().AsTableValuedParameter("tt_IncidenteCI"));


                //p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
                var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Actualizar_ServiciosAfectados, p, commandType: CommandType.StoredProcedure);
                await db.CloseAsync();

                //Deserializar fjData
                //if (result.fbSucces && !string.IsNullOrEmpty(result.fjData?.ToString()))
                //{
                //    result.fjData = JsonConvert.DeserializeObject<RespuestaIncidenteModel>(result.fjData.ToString());
                //}

                return result;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar el incidente: {ex.Message}",
                    fbSucces = false
                };
            }

        }
        public async Task<RespuestaModel> ActualizarCisAsync(IncidenteMaestroModel modelo)
        {
            try
            {
                //var ftIncidentes = MapeadorGlobal.Mapper.Map<IncidenteMaestroTVP>(modelo);
                //var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
                //var ftServiciosAfectados = MapeadorGlobal.Mapper.Map<List<IncidenteServiciosAfectadosTVP>>(modelo.flServiciosAfectados);
                var ftCIs = MapeadorGlobal.Mapper.Map<List<IncidenteCISTVP>>(modelo.flConfiguracionInfraEstructura);

                await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));

                await db.OpenAsync();
                var p = new DynamicParameters();
                //var incidentes = new List<IncidenteMaestroTVP> { ftIncidentes };
                p.Add("@piIDIncidente", modelo.fiIDIncidente);
                p.Add("@ptCIs", ftCIs.ToDataTable().AsTableValuedParameter("tt_IncidenteCI"));
                p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
                p.Add("@pcComentario", modelo.fcComentario);

                //p.Add("@ptIncidenteMaestro", incidentes.ToDataTable().AsTableValuedParameter("tt_IncidentesMaestro"));
                //p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
                //p.Add("@ptServicios", ftServiciosAfectados.ToDataTable().AsTableValuedParameter("tt_IncidenteServicioAfectado"));


                //p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
                var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Actualizar_CIs, p, commandType: CommandType.StoredProcedure);
                await db.CloseAsync();

                //Deserializar fjData
                //if (result.fbSucces && !string.IsNullOrEmpty(result.fjData?.ToString()))
                //{
                //    result.fjData = JsonConvert.DeserializeObject<RespuestaIncidenteModel>(result.fjData.ToString());
                //}

                return result;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Actualizar CIS: {ex.Message}",
                    fbSucces = false
                };
            }

        }

        public async Task<RespuestaModel> InsertarAdjuntosAsync(IncidenteMaestroModel modelo)
        {
            try
            {
                //var ftIncidentes = MapeadorGlobal.Mapper.Map<IncidenteMaestroTVP>(modelo);
                var ftAdjuntos = MapeadorGlobal.Mapper.Map<List<IncidentesAdjuntosTVP>>(modelo.flAdjuntos);
                //var ftServiciosAfectados = MapeadorGlobal.Mapper.Map<List<IncidenteServiciosAfectadosTVP>>(modelo.flServiciosAfectados);
                //var ftCIs = MapeadorGlobal.Mapper.Map<List<IncidenteCISTVP>>(modelo.flConfiguracionInfraEstructura);

                await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));

                await db.OpenAsync();
                var p = new DynamicParameters();
                //var incidentes = new List<IncidenteMaestroTVP> { ftIncidentes };
                p.Add("@piIDIncidente", modelo.fiIDIncidente);
                p.Add("@ptAdjuntos", ftAdjuntos.ToDataTable().AsTableValuedParameter("tt_IncidenteAdjunto"));
                p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
                p.Add("@pcComentario", modelo.fcComentario);

                //p.Add("@ptIncidenteMaestro", incidentes.ToDataTable().AsTableValuedParameter("tt_IncidentesMaestro"));
                //p.Add("@ptCIs", ftCIs.ToDataTable().AsTableValuedParameter("tt_IncidenteCI"));
                //p.Add("@ptServicios", ftServiciosAfectados.ToDataTable().AsTableValuedParameter("tt_IncidenteServicioAfectado"));


                //p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
                var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_IncidentesMaestro_Actualizar_Adjuntos, p, commandType: CommandType.StoredProcedure);
                await db.CloseAsync();

                //Deserializar fjData
                //if (result.fbSucces && !string.IsNullOrEmpty(result.fjData?.ToString()))
                //{
                //    result.fjData = JsonConvert.DeserializeObject<RespuestaIncidenteModel>(result.fjData.ToString());
                //}

                return result;
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al Actualizar CIS: {ex.Message}",
                    fbSucces = false
                };
            }

        }



    }
}
