using AccesoDatos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using SarisCC.AccesoDatos.Tablas_Puras;
using System.Security.Claims;

namespace SarisCC.Programacion
{
    
    public class Programacion
    {

    }

    //este apartado no se llama como tal, si no que cuando se inicia secion usando el "SignInManager" Identity lo llama automaticamente,
    //y esto sirve para agregar directamente los claims/ permisos que tenemos asignados tanto en rolesClaims como en UsuariosClaims  --Edgardito 09/09/2025
    public class CustomUserClaimsPrincipalFactory: UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        private readonly UsuariosMaestroRepository _usuariosMaestro;
        private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;

        public CustomUserClaimsPrincipalFactory(
            UsuariosMaestroRepository usuariosMaestro,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor,
            IConfiguration config)
            : base(userManager, roleManager, optionsAccessor)
        {
            _usuariosMaestro = usuariosMaestro;
            _config = config;
            _roleManager = roleManager;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            // base: agrega Name, NameId, roles y (si RoleManager soporta) claims de rol + claims de usuario
            var identity = await base.GenerateClaimsAsync(user);

            // ——— extras de Usuarios_Maestro
            var maestro = await _usuariosMaestro.ObtenerPorIDAspAsync(user.Id);

            if (maestro != default && maestro.fbActivo)
            {
                identity.AddClaim(new Claim("fiIDUsuario", maestro.fiIDUsuario.ToString()));
                identity.AddClaim(new Claim("fcNombreCorto", maestro.fcNombreCorto));
            }

            // (Opcional) Si tu versión de Identity NO incluye claims de rol automáticamente,
            // añade manualmente:
            // var roles = await UserManager.GetRolesAsync(user);
            // foreach (var roleName in roles)
            // {
            //     var role = await _roleManager.FindByNameAsync(roleName);
            //     foreach (var rc in await _roleManager.GetClaimsAsync(role))
            //         identity.AddClaim(rc); // claimType=fcTipo, claimValue=fcValor
            // }

            return identity;
        }
    }
}
