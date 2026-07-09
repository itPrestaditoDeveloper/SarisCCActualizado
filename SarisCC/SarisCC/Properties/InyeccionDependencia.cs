

using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos.Incidentes.ModelosTipoTablaSQL;
using SarisCC.AccesoDatos.Propiedades;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using SarisCC.AccesoDatos.Repositorio.DashBoard;
using SarisCC.AccesoDatos.Repositorio.GeoLocalizacion;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using SarisCC.AccesoDatos.Repositorio.Seguridad;
using SarisCC.AccesoDatos.Tablas_Puras;
using SarisCC.AccesoDatos.Tablas_Puras.SarisCC;
using SarisCC.Programacion;
using SarisCC.Programacion.Servicios.Administracion;
using SarisCC.Programacion.Servicios.DashBoard;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using SarisCC.Programacion.Servicios.Incidentes;
using SarisCC.Programacion.Servicios.Seguridad;
using System;

namespace SarisCC.Properties
{
    public static class InyeccionDependencia
    {
        public static void InyeccionDatos(this IServiceCollection service)
        {
            service.AddScoped<GerenciaRepository>();
            service.AddScoped<UsuariosAreasRepository>();
            service.AddScoped<UsuariosMaestroRepository>();
            service.AddScoped<UsuariosNivelSoporteRepository>();
            service.AddScoped<UsuariosPuestoRepository>();

            service.AddScoped<CiudadesRepository>();
            service.AddScoped<PaisesRepository>();
            service.AddScoped<RegionesRepository>();

            service.AddScoped<ClasificacionCIRepository>();
            service.AddScoped<IncidenteCategoriasRepository>();
            service.AddScoped<IncidenteCategoriasResolucionRepository>();
            service.AddScoped<IncidenteEstadosRepository>();
            service.AddScoped<IncidenteImpactoRepository>();
            service.AddScoped<IncidenteMotivosEstadosRepository>();
            service.AddScoped<IncidentePlataformaRepository>();
            service.AddScoped<IncidentePrioridadRepository>();
            service.AddScoped<IncidenteServiciosAfectadosRepository>();
            service.AddScoped<IncidenteTipoBitacoraRepository>();
            service.AddScoped<IncidenteTipoIncidenteRepository>();
            service.AddScoped<IncidenteTipoIncidenteSolucionRepository>();
            service.AddScoped<IncidenteUrgenciaRepository>();
            service.AddScoped<IncidenteMaestroRepository>();
            service.AddScoped<ConfiguracionInfraestructuraCIRepository>();

            service.AddScoped<AspIdentityUsuariosRepository>();
            service.AddScoped<PermisosRepository>();
            service.AddScoped<RolesRepository>();

            service.AddScoped<DashBoardPrincipalRepository>();



        }
        public static void InyeccionProgramacion(this IServiceCollection service)
        {
            //Carpeta de Administracion
            service.AddScoped<GerenciaService>();
            service.AddScoped<UsuarioAreasService>();
            service.AddScoped<UsuariosMaestroService>();
            service.AddScoped<UsuariosNivelesSoporteService>();
            service.AddScoped<UsuariosPuestoService>();

            //Carpeta de DashBoard
            service.AddScoped<DashBoardService>();


            //Carpeta de Geolocalizacion
            service.AddScoped<CiudadesService>();
            service.AddScoped<PaisesService>();
            service.AddScoped<RegionesService>();

            //Carpeta de Incidente
            service.AddScoped<ClasificacionCIService>();
            service.AddScoped<IncidenteCategoriaResolucionService>();
            service.AddScoped<IncidenteCategoriaService>();
            service.AddScoped<IncidenteEstadoService>();
            service.AddScoped<IncidenteImpactoService>();
            service.AddScoped<IncidenteMotivoEstadoService>();
            service.AddScoped<IncidentePlataformaService>();
            service.AddScoped<IncidentePrioridadService>();
            service.AddScoped<IncidenteServiciosAfectadosService>();
            service.AddScoped<IncidenteTipoBitacoraService>();
            service.AddScoped<IncidenteTipoIncidenteService>();
            service.AddScoped<IncidenteTipoIncidenteSolucionService>();
            service.AddScoped<IncidenteUrgenciaService>();
            service.AddScoped<IncidenteMaestroService>();
            service.AddScoped<ConfiguracionInfraestructuraCISService>();
            //Carpeta de Seguridad
            service.AddScoped<RolesService>();
            service.AddScoped<UsuariosService>();
            service.AddScoped<PermisosService>();
            service.AddScoped<AccountService>();
        }

        public static void Seguridad(this IServiceCollection service)
        {
            //para el Identity de los Usuario y roles y los logins
            service.AddDbContext<SarisCCAppDbContext>();
            service.AddIdentity<ApplicationUser, IdentityRole>(opt =>
            {
                opt.User.RequireUniqueEmail = true;
                opt.Password.RequiredLength = 8;
            })                           
            .AddEntityFrameworkStores<SarisCCAppDbContext>()
            .AddDefaultTokenProviders();

            //Para el Login 
            service.ConfigureApplicationCookie(opt =>
            {
                opt.LoginPath = "/Account/Login";
                opt.AccessDeniedPath = "/Account/Denegado";
                opt.SlidingExpiration = true;
                opt.ExpireTimeSpan = TimeSpan.FromHours(8);
                opt.Cookie.HttpOnly = true;
            });

            //estos 3 sirven para poder referenciar los permisos/claims y usarlo en todo el proyecto,
            //no necesariamente se tiene que llamar por que identyti ya los llama automaticamente cuando se usa el "SignInAsync"
            service.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, CustomUserClaimsPrincipalFactory>();
            service.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
            service.AddScoped<IAuthorizationHandler, PermissionHandler>();
        }

        public static void MapeodeModelos(this IServiceCollection service)
        {
            MapeadorGlobal.Inicializar();
        }
    }
}
