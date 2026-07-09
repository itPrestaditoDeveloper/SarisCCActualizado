using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos
{
    public class NombreProcedimientos
    {
        #region Gerencia
        public static string sp_Gerencias_Insertar = "sp_Gerencias_Insertar";
        public static string sp_Gerencias_Actualizar = "sp_Gerencias_Actualizar";
        public static string sp_Gerencias_Eliminar = "sp_Gerencias_Eliminar";
        public static string sp_Gerencias_ObtenerPorID = "sp_Gerencias_ObtenerPorID";
        public static string sp_Gerencias_Listar = "sp_Gerencias_Listar";
        #endregion

        #region Areas
        public static string sp_UsuariosAreas_Insertar = "sp_UsuariosAreas_Insertar";
        public static string sp_UsuariosAreas_Actualizar = "sp_UsuariosAreas_Actualizar";
        public static string sp_UsuariosAreas_Eliminar = "sp_UsuariosAreas_Eliminar";
        public static string sp_UsuariosAreas_ObtenerPorID = "sp_UsuariosAreas_ObtenerPorID";
        public static string sp_UsuariosAreas_Listar = "sp_UsuariosAreas_Listar";
        public static string sp_UsuariosAreas_Obtener_Usuarios_Por_Area = "sp_UsuariosAreas_Obtener_Usuarios_Por_Area";
        #endregion

        #region Nivel Soporte
        public static string sp_UsuariosNivelesSoporte_Insertar = "sp_UsuariosNivelesSoporte_Insertar";
        public static string sp_UsuariosNivelesSoporte_Actualizar = "sp_UsuariosNivelesSoporte_Actualizar";
        public static string sp_UsuariosNivelesSoporte_Eliminar = "sp_UsuariosNivelesSoporte_Eliminar";
        public static string sp_UsuariosNivelesSoporte_ObtenerPorID = "sp_UsuariosNivelesSoporte_ObtenerPorID";
        public static string sp_UsuariosNivelesSoporte_Listar = "sp_UsuariosNivelesSoporte_Listar";
        #endregion

        #region Nivel Soporte 
        public static string sp_UsuariosPuestos_Insertar = "sp_UsuariosPuestos_Insertar";
        public static string sp_UsuariosPuestos_Actualizar = "sp_UsuariosPuestos_Actualizar";
        public static string sp_UsuariosPuestos_Eliminar = "sp_UsuariosPuestos_Eliminar";
        public static string sp_UsuariosPuestos_ObtenerPorID = "sp_UsuariosPuestos_ObtenerPorID";
        public static string sp_UsuariosPuestos_Listar = "sp_UsuariosPuestos_Listar";
        #endregion

        #region Usuarios 
        public static string sp_UsuariosMaestro_Insertar = "sp_UsuariosMaestro_Insertar";
        public static string sp_UsuariosMaestro_Actualizar = "sp_UsuariosMaestro_Actualizar";
        public static string sp_UsuariosMaestro_Eliminar = "sp_UsuariosMaestro_Eliminar";
        public static string sp_UsuariosMaestro_ObtenerPorID = "sp_UsuariosMaestro_ObtenerPorID";
        public static string sp_UsuariosMaestro_ObtenerPorID_ASP = "sp_UsuariosMaestro_ObtenerPorID_ASP";
        public static string sp_UsuariosMaestro_Listar = "sp_UsuariosMaestro_Listar";
        #endregion

        #region Paises
        public static string sp_Paises_Insertar = "sp_Paises_Insertar";
        public static string sp_Paises_Actualizar = "sp_Paises_Actualizar";
        public static string sp_Paises_Eliminar = "sp_Paises_Eliminar";
        public static string sp_Paises_ObtenerPorID = "sp_Paises_ObtenerPorID";
        public static string sp_Paises_Listar = "sp_Paises_Listar";
        #endregion

        #region Regiones
        public static string sp_Regiones_Insertar = "sp_Regiones_Insertar";
        public static string sp_Regiones_Actualizar = "sp_Regiones_Actualizar";
        public static string sp_Regiones_Eliminar = "sp_Regiones_Eliminar";
        public static string sp_Regiones_ObtenerPorID = "sp_Regiones_ObtenerPorID";
        public static string sp_Regiones_Listar = "sp_Regiones_Listar";
        public static string sp_Regiones_Listar_Por_Paises = "sp_Regiones_Listar_Por_Paises";
        #endregion

        #region Ciudades 
        public static string sp_Ciudades_Insertar = "sp_Ciudades_Insertar";
        public static string sp_Ciudades_Actualizar = "sp_Ciudades_Actualizar";
        public static string sp_Ciudades_Eliminar = "sp_Ciudades_Eliminar";
        public static string sp_Ciudades_ObtenerPorID = "sp_Ciudades_ObtenerPorID";
        public static string sp_Ciudades_Listar = "sp_Ciudades_Listar";
        #endregion

        #region Incidente Maestro
        public static string sp_IncidentesMaestro_Listar = "sp_IncidentesMaestro_Listar";
        public static string sp_IncidentesMaestro_Listar_Cerrados = "sp_IncidentesMaestro_Listar_Cerrados";
        public static string sp_IncidentesMaestro_Obtener_ID = "sp_IncidentesMaestro_Obtener_ID";
        public static string sp_IncidentesMaestro_Insertar = "sp_IncidentesMaestro_Insertar";
        public static string sp_IncidentesMaestro_Reasignar_Area = "sp_IncidentesMaestro_Reasignar_Area";
        public static string sp_IncidentesMaestro_Asignar_Usuario = "sp_IncidentesMaestro_Asignar_Usuario";

        public static string sp_IncidentesMaestro_Poner_En_Proceso = "sp_IncidentesMaestro_Poner_En_Proceso";
        public static string sp_IncidentesMaestro_Poner_En_Pausa = "sp_IncidentesMaestro_Poner_En_Pausa";
        public static string sp_IncidentesMaestro_Poner_Resuelto_Validacion = "sp_IncidentesMaestro_Poner_Resuelto_Validacion";
        public static string sp_IncidentesMaestro_Poner_Cerrado = "sp_IncidentesMaestro_Poner_Cerrado";
        public static string sp_IncidentesMaestro_Timeline = "sp_IncidentesMaestro_Timeline";


        public static string sp_IncidentesMaestro_Actualizar = "sp_IncidentesMaestro_Actualizar";
        public static string sp_IncidentesMaestro_Actualizar_ServiciosAfectados = "sp_IncidentesMaestro_Actualizar_ServiciosAfectados";
        public static string sp_IncidentesMaestro_Actualizar_CIs = "sp_IncidentesMaestro_Actualizar_CIs";
        public static string sp_IncidentesMaestro_Actualizar_Adjuntos = "sp_IncidentesMaestro_Actualizar_Adjuntos";

        public static string sp_Dashboard_Principal = "sp_Dashboard_Principal";
        public static string sp_Dashboard_PorEstado = "sp_Dashboard_PorEstado";
        public static string sp_Dashboard_PorPrioridad = "sp_Dashboard_PorPrioridad";
        public static string sp_Dashboard_PorArea = "sp_Dashboard_PorArea";
        public static string sp_Dashboard_Tendencia30d = "sp_Dashboard_Tendencia30d";
        public static string sp_Dashboard_PorFechaEstado = "sp_Dashboard_PorFechaEstado";
        public static string sp_Dashboard_PorFechaPrioridad = "sp_Dashboard_PorFechaPrioridad";
        public static string sp_Dashboard_PorRegion = "sp_Dashboard_PorRegion";
        public static string sp_Dashboard_PorAreaEstado = "sp_Dashboard_PorAreaEstado";
        public static string sp_Dashboard_Paises_Activos = "sp_Dashboard_Paises_Activos";


        #endregion

        #region Incidente Estados
        public static string sp_Incidente_Estados_Insertar = "sp_Incidente_Estados_Insertar";
        public static string sp_Incidente_Estados_Actualizar = "sp_Incidente_Estados_Actualizar";
        public static string sp_Incidente_Estados_Eliminar = "sp_Incidente_Estados_Eliminar";
        public static string sp_Incidente_Estados_ObtenerPorID = "sp_Incidente_Estados_ObtenerPorID";
        public static string sp_Incidente_Estados_Listar = "sp_Incidente_Estados_Listar";
        #endregion

        #region Incidente Impacto
        public static string sp_Incidente_Impacto_Insertar = "sp_Incidente_Impacto_Insertar";
        public static string sp_Incidente_Impacto_Actualizar = "sp_Incidente_Impacto_Actualizar";
        public static string sp_Incidente_Impacto_Eliminar = "sp_Incidente_Impacto_Eliminar";
        public static string sp_Incidente_Impacto_ObtenerPorID = "sp_Incidente_Impacto_ObtenerPorID";
        public static string sp_Incidente_Impacto_Listar = "sp_Incidente_Impacto_Listar";
        #endregion

        #region Incidente Motivo estado
        public static string sp_Incidente_Motivos_Estados_Insertar = "sp_Incidente_Motivos_Estados_Insertar";
        public static string sp_Incidente_Motivos_Estados_Actualizar = "sp_Incidente_Motivos_Estados_Actualizar";
        public static string sp_Incidente_Motivos_Estados_Eliminar = "sp_Incidente_Motivos_Estados_Eliminar";
        public static string sp_Incidente_Motivos_Estados_ObtenerPorID = "sp_Incidente_Motivos_Estados_ObtenerPorID";
        public static string sp_Incidente_Motivos_Estados_Listar = "sp_Incidente_Motivos_Estados_Listar";
        #endregion

        #region Prioridad
        public static string sp_Incidente_Prioridad_Insertar = "sp_Incidente_Prioridad_Insertar";
        public static string sp_Incidente_Prioridad_Actualizar = "sp_Incidente_Prioridad_Actualizar";
        public static string sp_Incidente_Prioridad_Eliminar = "sp_Incidente_Prioridad_Eliminar";
        public static string sp_Incidente_Prioridad_ObtenerPorID = "sp_Incidente_Prioridad_ObtenerPorID";
        public static string sp_Incidente_Prioridad_Listar = "sp_Incidente_Prioridad_Listar";
        #endregion

        #region Urgencia
        public static string sp_Incidente_Urgencia_Insertar = "sp_Incidente_Urgencia_Insertar";
        public static string sp_Incidente_Urgencia_Actualizar = "sp_Incidente_Urgencia_Actualizar";
        public static string sp_Incidente_Urgencia_Eliminar = "sp_Incidente_Urgencia_Eliminar";
        public static string sp_Incidente_Urgencia_ObtenerPorID = "sp_Incidente_Urgencia_ObtenerPorID";
        public static string sp_Incidente_Urgencia_Listar = "sp_Incidente_Urgencia_Listar";
        #endregion

        #region Incidente Plataformas 
        public static string sp_Incidente_Plataformas_Insertar = "sp_Incidente_Plataformas_Insertar";
        public static string sp_Incidente_Plataformas_Actualizar = "sp_Incidente_Plataformas_Actualizar";
        public static string sp_Incidente_Plataformas_Eliminar = "sp_Incidente_Plataformas_Eliminar";
        public static string sp_Incidente_Plataformas_ObtenerPorID = "sp_Incidente_Plataformas_ObtenerPorID";
        public static string sp_Incidente_Plataformas_Listar = "sp_Incidente_Plataformas_Listar";
        #endregion

        #region Tipo Bitacora
        public static string sp_Tipo_Bitacora_Insertar = "sp_Tipo_Bitacora_Insertar";
        public static string sp_Tipo_Bitacora_Actualizar = "sp_Tipo_Bitacora_Actualizar";
        public static string sp_Tipo_Bitacora_Eliminar = "sp_Tipo_Bitacora_Eliminar";
        public static string sp_Tipo_Bitacora_ObtenerPorID = "sp_Tipo_Bitacora_ObtenerPorID";
        public static string sp_Tipo_Bitacora_Listar = "sp_Tipo_Bitacora_Listar";
        #endregion
        
        #region Incidente Categorias
        public static string sp_Incidente_Categorias_Insertar = "sp_Incidente_Categorias_Insertar";
        public static string sp_Incidente_Categorias_Actualizar = "sp_Incidente_Categorias_Actualizar";
        public static string sp_Incidente_Categorias_Eliminar = "sp_Incidente_Categorias_Eliminar";
        public static string sp_Incidente_Categorias_ObtenerPorID = "sp_Incidente_Categorias_ObtenerPorID";
        public static string sp_Incidente_Categorias_Listar = "sp_Incidente_Categorias_Listar";
        #endregion

        #region Incidente Categorias Resolucion
        public static string sp_Incidente_Categorias_Resolucion_Insertar = "sp_Incidente_Categorias_Resolucion_Insertar";
        public static string sp_Incidente_Categorias_Resolucion_Actualizar = "sp_Incidente_Categorias_Resolucion_Actualizar";
        public static string sp_Incidente_Categorias_Resolucion_Eliminar = "sp_Incidente_Categorias_Resolucion_Eliminar";
        public static string sp_Incidente_Categorias_Resolucion_ObtenerPorID = "sp_Incidente_Categorias_Resolucion_ObtenerPorID";
        public static string sp_Incidente_Categorias_Resolucion_Listar = "sp_Incidente_Categorias_Resolucion_Listar";
        #endregion

        #region tipo incidente
        public static string sp_Tipo_Incidente_Insertar = "sp_Tipo_Incidente_Insertar";
        public static string sp_Tipo_Incidente_Actualizar = "sp_Tipo_Incidente_Actualizar";
        public static string sp_Tipo_Incidente_Eliminar = "sp_Tipo_Incidente_Eliminar";
        public static string sp_Tipo_Incidente_ObtenerPorID = "sp_Tipo_Incidente_ObtenerPorID";
        public static string sp_Tipo_Incidente_Listar = "sp_Tipo_Incidente_Listar";
        #endregion

        #region Tipo Incidente Solucion
        public static string sp_Tipo_Incidente_Solucion_Insertar = "sp_Tipo_Incidente_Solucion_Insertar";
        public static string sp_Tipo_Incidente_Solucion_Actualizar = "sp_Tipo_Incidente_Solucion_Actualizar";
        public static string sp_Tipo_Incidente_Solucion_Eliminar = "sp_Tipo_Incidente_Solucion_Eliminar";
        public static string sp_Tipo_Incidente_Solucion_ObtenerPorID = "sp_Tipo_Incidente_Solucion_ObtenerPorID";
        public static string sp_Tipo_Incidente_Solucion_Listar = "sp_Tipo_Incidente_Solucion_Listar";
        #endregion

        #region Servicio Afectado
        public static string sp_Servicios_Afectados_Insertar = "sp_Servicios_Afectados_Insertar";
        public static string sp_Servicios_Afectados_Actualizar = "sp_Servicios_Afectados_Actualizar";
        public static string sp_Servicios_Afectados_Eliminar = "sp_Servicios_Afectados_Eliminar";
        public static string sp_Servicios_Afectados_ObtenerPorID = "sp_Servicios_Afectados_ObtenerPorID";
        public static string sp_Servicios_Afectados_Listar = "sp_Servicios_Afectados_Listar";
        #endregion

        #region Clacificacion CI
        public static string sp_ClasificacionCI_Insertar = "sp_ClasificacionCI_Insertar";
        public static string sp_ClasificacionCI_Actualizar = "sp_ClasificacionCI_Actualizar";
        public static string sp_ClasificacionCI_Eliminar = "sp_ClasificacionCI_Eliminar";
        public static string sp_ClasificacionCI_ObtenerPorID = "sp_ClasificacionCI_ObtenerPorID";
        public static string sp_ClasificacionCI_Listar = "sp_ClasificacionCI_Listar";
        #endregion

        #region CI Configuracion Infraestructura
        public static string sp_ConfiguracionesDeInfraestructuraCi_Filtro = "sp_ConfiguracionesDeInfraestructuraCi_Filtro";
        #endregion

        #region Permisos
        public static string sp_PermisosCatalogo_Insertar = "sp_PermisosCatalogo_Insertar";
        public static string sp_PermisosCatalogo_Actualizar = "sp_PermisosCatalogo_Actualizar";
        public static string sp_PermisosCatalogo_Eliminar = "sp_PermisosCatalogo_Eliminar";
        public static string sp_PermisosCatalogo_ObtenerPorID = "sp_PermisosCatalogo_ObtenerPorID";
        public static string sp_PermisosCatalogo_Listar = "sp_PermisosCatalogo_Listar";
        #endregion

        #region Permisos Rol y Usuarios
        public static string sp_PermisosRol_Asignar = "sp_PermisosRol_Asignar";
        public static string sp_PermisosRol_Quitar = "sp_PermisosRol_Quitar";
        public static string sp_PermisosRol_Listar = "sp_PermisosRol_Listar";
        //public static string sp_AspNetRoleClaims_InsertarDesdePermisosJson = "sp_AspNetRoleClaims_InsertarDesdePermisosJson";
        public static string sp_AspNetRoleClaims_InsertarDesdePermisosTVP = "sp_AspNetRoleClaims_InsertarDesdePermisosTVP";


        public static string sp_PermisosUsuario_Asignar = "sp_PermisosUsuario_Asignar";
        public static string sp_PermisosUsuario_Quitar = "sp_PermisosUsuario_Quitar";
        public static string sp_PermisosUsuario_Listar = "sp_PermisosUsuario_Listar";
        public static string sp_UsuariosMaestro_Cambiar_Rol = "sp_UsuariosMaestro_Cambiar_Rol";
        
        #endregion

    }
}
