using AccesoDatos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace SarisCC.AccesoDatos.Tablas_Puras.SarisCC
{
    public class SarisCCAppDbContext : IdentityDbContext<
    ApplicationUser,
    IdentityRole,
    string,
    IdentityUserClaim<string>,
    IdentityUserRole<string>,
    IdentityUserLogin<string>,
    IdentityRoleClaim<string>,
    IdentityUserToken<string>>
    {
        private readonly IConfiguration _config;

        public SarisCCAppDbContext(DbContextOptions<SarisCCAppDbContext> options, IConfiguration config)
            : base(options)
        {
            _config = config;
        }

        public static string? ConnectionString { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured) // Para evitar que se configure dos veces
            {
                var connection = (_config.GetConnectionString(AccesosDatos.SarrisConeccion)); ;
                optionsBuilder.UseSqlServer(connection);
            }
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.HasDefaultSchema("dbo");

            // Tablas Identity existentes
            b.Entity<ApplicationUser>().ToTable("AspNetUsers");
            b.Entity<IdentityRole>().ToTable("AspNetRoles");
            b.Entity<IdentityUserRole<string>>().ToTable("AspNetUserRoles");
            b.Entity<IdentityUserClaim<string>>().ToTable("AspNetUserClaims");
            b.Entity<IdentityUserLogin<string>>().ToTable("AspNetUserLogins");
            b.Entity<IdentityRoleClaim<string>>().ToTable("AspNetRoleClaims");
            b.Entity<IdentityUserToken<string>>().ToTable("AspNetUserTokens");

            // Mantener longitud 128 en claves (si vienes de .NET 4.x)
            const int len = 128;
            b.Entity<ApplicationUser>(e => e.Property(x => x.Id).HasMaxLength(len));
            b.Entity<IdentityRole>(e =>
            {
                e.Property(x => x.Id).HasMaxLength(len);
                e.Property(x => x.NormalizedName).HasMaxLength(256);
                // Índice único recomendado (el nombre puede ser cualquiera)
                e.HasIndex(r => r.NormalizedName).HasDatabaseName("IX_AspNetRoles_NormalizedName").IsUnique();
            });
            b.Entity<IdentityUserLogin<string>>(e => { e.Property(x => x.LoginProvider).HasMaxLength(len); e.Property(x => x.ProviderKey).HasMaxLength(len); e.Property(x => x.UserId).HasMaxLength(len); });
            b.Entity<IdentityUserToken<string>>(e => { e.Property(x => x.LoginProvider).HasMaxLength(len); e.Property(x => x.Name).HasMaxLength(len); e.Property(x => x.UserId).HasMaxLength(len); });
            b.Entity<IdentityUserRole<string>>(e => { e.Property(x => x.UserId).HasMaxLength(len); e.Property(x => x.RoleId).HasMaxLength(len); });
            b.Entity<IdentityUserClaim<string>>(e => e.Property(x => x.UserId).HasMaxLength(len));
            b.Entity<IdentityRoleClaim<string>>(e => e.Property(x => x.RoleId).HasMaxLength(len));
        }

    }
}
