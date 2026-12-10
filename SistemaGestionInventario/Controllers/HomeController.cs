using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Data;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var totalUnidades = await _context.Productos
            .AsNoTracking()
            .SumAsync(p => (int?)p.Stock) ?? 0;

        var modelo = new DashboardViewModel
        {
            TotalProductos = await _context.Productos.CountAsync(),
            TotalUnidades = totalUnidades,
            ProductosBajoInventario = await _context.Productos
                .AsNoTracking()
                .CountAsync(p => p.Stock <= p.StockMinimo),
            MovimientosRecientes = await _context.MovimientosInventario
                .AsNoTracking()
                .Include(m => m.Producto)
                .OrderByDescending(m => m.FechaMovimiento)
                .ThenByDescending(m => m.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(modelo);
    }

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
