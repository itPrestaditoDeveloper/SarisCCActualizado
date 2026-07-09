using AccesoDatos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using SarisCC.AccesoDatos.Tablas_Puras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace SarisCC.Programacion.Servicios.Seguridad
{
    public class AccountService
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly UserManager<ApplicationUser> _users;
        private readonly IConfiguration _config;
        private readonly UsuariosMaestroRepository _usuariosMaestro;

        public AccountService(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users, IConfiguration config, UsuariosMaestroRepository usuariosMaestro)
        {
            _signIn = signIn;
            _users = users;
            _config = config;
            _usuariosMaestro = usuariosMaestro;
        }

        // ===== LOGIN =====
        public async Task<RespuestaModel> LoginAsync(UsuariosMaestroModel vm)
        {
            try
            {
                //fcNombreCorto Se usa tanto para validar el correo como el usuario 
                if (string.IsNullOrWhiteSpace(vm.fcNombreCorto) || string.IsNullOrWhiteSpace(vm.fcPassword)) return BadRequest("Usuario/correo y contraseña son obligatorios.");

                // Buscar por UserName o por Email
                var user = await _users.FindByNameAsync(vm.fcNombreCorto) ?? await _users.FindByEmailAsync(vm.fcNombreCorto);

                if (user == null) return NotFound("Usuario no encontrado.");

                // Verificar contraseña sin emitir cookie aún
                var check = await _signIn.CheckPasswordSignInAsync(user, vm.fcPassword, lockoutOnFailure: true);

                //if (check.RequiresTwoFactor)
                //    return Custom(423, "Se requiere verificación de dos factores.", false);

                if (check.IsLockedOut)
                    return Custom(403, "Cuenta bloqueada temporalmente por intentos fallidos.", false);

                if (!check.Succeeded)
                    return Custom(401, "Credenciales inválidas.", false);

                // Validar que exista y esté activo en Usuarios_Maestro
                var maestro = await _usuariosMaestro.ObtenerPorIDAspAsync(user.Id);
                if (maestro is null || maestro.fbActivo == false)
                {
                    return Custom(403, "Usuario inactivo en el maestro.", false);
                }

                //// Claims extras para el cookie (NO se guardan en DB)
                //var claims = new List<Claim>
                //{
                //    new Claim("fiIDUsuario", maestro.fiIDUsuario.ToString()),
                //    new Claim("fcNombreCorto", maestro.fcNombreCorto ?? string.Empty)
                //    // agrega más si te sirven: área, puesto, etc.
                //};


                //await _signIn.SignInWithClaimsAsync(user, vm.fbRecordarme, claims);

                var props = new AuthenticationProperties
                {
                    IsPersistent = vm.fbRecordarme,
                    AllowRefresh = true,
                    ExpiresUtc = vm.fbRecordarme ? DateTimeOffset.UtcNow.AddHours(8) : (DateTimeOffset?)null
                };

                // Crear el principal con los claims “normales”
                var principal = await _signIn.CreateUserPrincipalAsync(user);

                // Agregar tus claims extra al identity
                //((ClaimsIdentity)principal.Identity!).AddClaims(claims);

                // Firmar sobre el esquema de Identity (cookie de aplicación)
                await _signIn.Context.SignInAsync(IdentityConstants.ApplicationScheme, principal, props);


                return Ok("Inicio de sesión correcto.", new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    maestro.fiIDUsuario,
                    maestro.fcNombreCorto
                });
            }
            catch (Exception ex)
            {
                return Error(ex, "Error al iniciar sesión.");
            }
        }

        // ===== LOGOUT =====
        public async Task<RespuestaModel> LogoutAsync()
        {
            await _signIn.SignOutAsync();
            return Ok("Sesión cerrada.");
        }

        // ===== ESTADO (quién soy) =====
        public Task<RespuestaModel> EstadoAsync(ClaimsPrincipal principal)
        {
            if (principal?.Identity?.IsAuthenticated != true)
                return Task.FromResult(Custom(401, "No autenticado.", false));

            var data = new
            {
                fbAutenticado = true,
                fcUserName = principal.Identity!.Name,
                fcIdAspNetUser = principal.FindFirstValue(ClaimTypes.NameIdentifier),
                fiIDUsuario = principal.FindFirstValue("fiIDUsuario"),
                fcNombreCorto = principal.FindFirstValue("fcNombreCorto"),
                flRoles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
            };

            return Task.FromResult(Ok("Autenticado.", data));
        }

        // ====== Helper: consulta a Usuarios_Maestro por AspNetUserId ======
        //private async Task<(int fiIDUsuario, string? fcNombreCorto, bool fbActivo)?> ObtenerUsuarioMaestroAsync(string fcIdAspNetUser)
        //{
        //    var cs = _config.GetConnectionString(AccesosDatos.SarrisConeccion);
        //    await using var db = new SqlConnection(cs);
        //    await db.OpenAsync();

        //    const string sql = @"
        //    SELECT TOP 1 fiIDUsuario, fcNombreCorto, fbActivo
        //    FROM dbo.Usuarios_Maestro
        //    WHERE fcIdAspNetUser = @fcIdAspNetUser;";

        //    var row = await db.QueryFirstOrDefaultAsync<(int fiIDUsuario, string? fcNombreCorto, bool fbActivo)>(
        //        sql, new { fcIdAspNetUser });

        //    return row;
        //}

        // ===== Respuesta helpers =====
        private static RespuestaModel Ok(string msg, object? data = null) => new() { fiCodigo = 200, fcMensaje = msg, fbSucces = true};
        private static RespuestaModel BadRequest(string msg) => new() { fiCodigo = 400, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel NotFound(string msg) => new() { fiCodigo = 404, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel Error(Exception ex, string msg) => new() { fiCodigo = 500, fcMensaje = $"{msg} {ex.Message}", fbSucces = false };
        private static RespuestaModel Custom(int code, string msg, bool ok) => new() { fiCodigo = code, fcMensaje = msg, fbSucces = ok };

    }
}
