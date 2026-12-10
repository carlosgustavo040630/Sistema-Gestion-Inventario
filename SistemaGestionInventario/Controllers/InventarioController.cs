using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Data;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers;

[Authorize]
public class InventarioController : Controller
{
    private readonly ApplicationDbContext _context;

    public InventarioController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Entrada(int? productoId)
    {
        await CargarProductosAsync();
        var modelo = new MovimientoInventarioViewModel
        {
            ProductoId = productoId ?? 0
        };
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrada(MovimientoInventarioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductosAsync();
            return View(modelo);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == modelo.ProductoId);
            if (producto == null)
            {
                ModelState.AddModelError("ProductoId", "El producto seleccionado no existe.");
                await CargarProductosAsync();
                await transaction.RollbackAsync();
                return View(modelo);
            }

            producto.Stock += modelo.Cantidad;
            _context.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = producto.Id,
                Tipo = TipoMovimiento.Entrada,
                Cantidad = modelo.Cantidad,
                FechaMovimiento = modelo.FechaMovimiento,
                Observacion = modelo.Observacion?.Trim()
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Exito"] = $"Entrada registrada. Existencias actuales de {producto.Nombre}: {producto.Stock}.";
            return RedirectToAction(nameof(Historial));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(string.Empty, "No se pudo registrar la entrada. Intente nuevamente.");
            await CargarProductosAsync();
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Salida(int? productoId)
    {
        await CargarProductosAsync();
        var modelo = new MovimientoInventarioViewModel
        {
            ProductoId = productoId ?? 0
        };
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salida(MovimientoInventarioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductosAsync();
            return View(modelo);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == modelo.ProductoId);
            if (producto == null)
            {
                ModelState.AddModelError("ProductoId", "El producto seleccionado no existe.");
                await CargarProductosAsync();
                await transaction.RollbackAsync();
                return View(modelo);
            }

            if (modelo.Cantidad > producto.Stock)
            {
                ModelState.AddModelError("Cantidad", $"La salida no puede superar las {producto.Stock} existencias disponibles.");
                await CargarProductosAsync();
                await transaction.RollbackAsync();
                return View(modelo);
            }

            producto.Stock -= modelo.Cantidad;
            _context.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = producto.Id,
                Tipo = TipoMovimiento.Salida,
                Cantidad = modelo.Cantidad,
                FechaMovimiento = modelo.FechaMovimiento,
                Observacion = modelo.Observacion?.Trim()
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Exito"] = $"Salida registrada. Existencias actuales de {producto.Nombre}: {producto.Stock}.";
            return RedirectToAction(nameof(Historial));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(string.Empty, "No se pudo registrar la salida. Intente nuevamente.");
            await CargarProductosAsync();
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Historial(string? busqueda, TipoMovimiento? tipo, DateTime? desde, DateTime? hasta)
    {
        var movimientos = _context.MovimientosInventario
            .Include(m => m.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim();
            movimientos = movimientos.Where(m => m.Producto != null && m.Producto.Nombre.Contains(termino));
        }

        if (tipo.HasValue)
        {
            movimientos = movimientos.Where(m => m.Tipo == tipo.Value);
        }

        if (desde.HasValue)
        {
            var inicio = desde.Value.Date;
            movimientos = movimientos.Where(m => m.FechaMovimiento >= inicio);
        }

        if (hasta.HasValue)
        {
            var fin = hasta.Value.Date.AddDays(1).AddTicks(-1);
            movimientos = movimientos.Where(m => m.FechaMovimiento <= fin);
        }

        ViewData["Busqueda"] = busqueda;
        ViewData["Tipo"] = tipo;
        ViewData["Desde"] = desde?.ToString("yyyy-MM-dd");
        ViewData["Hasta"] = hasta?.ToString("yyyy-MM-dd");

        var resultado = await movimientos
            .AsNoTracking()
            .OrderByDescending(m => m.FechaMovimiento)
            .ThenByDescending(m => m.Id)
            .ToListAsync();

        return View(resultado);
    }

    [HttpGet]
    public async Task<IActionResult> BajoInventario()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Stock <= p.StockMinimo)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

        return View(productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ConfigurarStockMinimo(int id, int stockMinimo)
    {
        if (stockMinimo < 0)
        {
            TempData["Error"] = "El stock mínimo no puede ser negativo.";
            return RedirectToAction(nameof(BajoInventario));
        }

        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound();
        }

        producto.StockMinimo = stockMinimo;
        await _context.SaveChangesAsync();
        TempData["Exito"] = $"Stock mínimo actualizado para {producto.Nombre}.";
        return RedirectToAction(nameof(BajoInventario));
    }

    private async Task CargarProductosAsync()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        ViewBag.Productos = new SelectList(productos, nameof(Producto.Id), nameof(Producto.Nombre));
    }
}
