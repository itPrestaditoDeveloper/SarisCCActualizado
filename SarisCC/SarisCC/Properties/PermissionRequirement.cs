using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SarisCC.Properties
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string ClaimType { get; }
        public string ClaimValue { get; }
        public PermissionRequirement(string type, string value)
            => (ClaimType, ClaimValue) = (type, value);
    }

    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User.HasClaim(requirement.ClaimType, requirement.ClaimValue))
                context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }

    public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            // Formato: "Permiso:Tipo.Valor"  (p.ej., "Permiso:Usuarios.Crear")
            if (policyName.StartsWith("Permiso:", StringComparison.OrdinalIgnoreCase))
            {
                var raw = policyName.Substring("Permiso:".Length);
                var parts = raw.Split('.', 2, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    var policy = new AuthorizationPolicyBuilder()
                        .AddRequirements(new PermissionRequirement(parts[0], parts[1]))
                        .Build();
                    return Task.FromResult<AuthorizationPolicy?>(policy);
                }
            }
            return base.GetPolicyAsync(policyName);
        }
    }
}
