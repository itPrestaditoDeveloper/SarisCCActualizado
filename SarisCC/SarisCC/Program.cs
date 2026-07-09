//using Microsoft.EntityFrameworkCore;
//using SarisCC.InfraEstructura.Repositories;

using SarisCC.Properties;

var builder = WebApplication.CreateBuilder(args);

builder.Services.InyeccionDatos();
builder.Services.InyeccionProgramacion();
builder.Services.Seguridad();
builder.Services.MapeodeModelos();

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddDbContext<SarisCCDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DBMaquinaLocal")));
var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3) Middleware de auth (orden importa)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    ).RequireAuthorization();   // <- para que se requiera el logueo en toda la aplicacion;

app.Run();
