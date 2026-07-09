using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SarisCC.Models;
using SarisCC.Programacion.Servicios.DashBoard;

namespace SarisCC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly DashBoardService _reporteria;

    public HomeController(ILogger<HomeController> logger, DashBoardService reporteria)
    {
        _logger = logger;
        _reporteria = reporteria;
    }

    // Vista inicial. idPais opcional para que la primera carga del SSR
    // tambien respete un filtro (ej: si se navega /Home?idPais=1).
    public async Task<IActionResult> Index(int? idPais = null)
    {
        var fmReporteria = await _reporteria.DashBoardPrincipal(idPais);
        return View(fmReporteria);
    }

    // Endpoint para llenar el <select> del filtro de paises
    [HttpGet]
    public async Task<JsonResult> GetPaises()
    {
        var data = await _reporteria.PaisesActivos();
        return Json(data);
    }

    // KPIs principales (las 4 cards). Permite refrescar al cambiar de pais.
    [HttpGet]
    public async Task<JsonResult> GetCardsPrincipal(int? idPais = null)
    {
        var data = await _reporteria.DashBoardPrincipal(idPais);
        return Json(data);
    }

    [HttpGet]
    public async Task<JsonResult> GraficaPorEstado(int? idPais = null)
        => Json(await _reporteria.PorEstado(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorPrioridad(int? idPais = null)
        => Json(await _reporteria.PorPrioridad(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorArea(int? idPais = null)
        => Json(await _reporteria.PorArea(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaTendencia30d(int? idPais = null)
        => Json(await _reporteria.Tendencia30d(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorFechaEstado(int? idPais = null)
        => Json(await _reporteria.PorFechaEstado(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorFechaPrioridad(int? idPais = null)
        => Json(await _reporteria.PorFechaPrioridad(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorRegion(int? idPais = null)
        => Json(await _reporteria.PorRegion(idPais));

    [HttpGet]
    public async Task<JsonResult> GraficaPorAreaEstado(int? idPais = null)
        => Json(await _reporteria.PorAreaEstado(idPais));

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
