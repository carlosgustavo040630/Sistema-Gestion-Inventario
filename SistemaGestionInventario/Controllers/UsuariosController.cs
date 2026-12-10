using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly UserManager<Usuario> _userManager;

    public UsuariosController(UserManager<Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? busqueda)
    {
        var usuarios = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim();
            usuarios = usuarios.Where(u =>
                u.NombreCompleto.Contains(termino) ||
                (u.Email != null && u.Email.Contains(termino)));
        }

        var lista = new List<UsuarioListaViewModel>();
        foreach (var usuario in await usuarios.OrderBy(u => u.NombreCompleto).AsNoTracking().ToListAsync())
        {
            var roles = await _userManager.GetRolesAsync(usuario);
            lista.Add(new UsuarioListaViewModel
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? "Sin rol",
                Activo = usuario.Activo,
                FechaRegistro = usuario.FechaRegistro
            });
        }

        ViewData["Busqueda"] = busqueda;
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        CargarRoles();
        return View(new UsuarioCrearViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioCrearViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            CargarRoles();
            return View(modelo);
        }

        var usuario = new Usuario
        {
            NombreCompleto = modelo.NombreCompleto.Trim(),
            Email = modelo.Email.Trim(),
            UserName = modelo.Email.Trim(),
            EmailConfirmed = true,
            Activo = modelo.Activo,
            FechaRegistro = DateTime.Now,
            LockoutEnabled = true
        };

        var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            CargarRoles();
            return View(modelo);
        }

        var resultadoRol = await _userManager.AddToRoleAsync(usuario, modelo.Rol);
        if (!resultadoRol.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);
            foreach (var error in resultadoRol.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            CargarRoles();
            return View(modelo);
        }

        TempData["Exito"] = "Usuario registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(usuario);
        CargarRoles();

        return View(new UsuarioEditarViewModel
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email ?? string.Empty,
            Activo = usuario.Activo,
            Rol = roles.FirstOrDefault() ?? "Empleado"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(UsuarioEditarViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            CargarRoles();
            return View(modelo);
        }

        var usuario = await _userManager.FindByIdAsync(modelo.Id);
        if (usuario == null)
        {
            return NotFound();
        }

        usuario.NombreCompleto = modelo.NombreCompleto.Trim();
        usuario.Email = modelo.Email.Trim();
        usuario.UserName = modelo.Email.Trim();
        usuario.Activo = modelo.Activo;

        if (!modelo.Activo)
        {
            await _userManager.SetLockoutEndDateAsync(usuario, DateTimeOffset.UtcNow.AddYears(100));
        }
        else
        {
            await _userManager.SetLockoutEndDateAsync(usuario, null);
        }

        var resultado = await _userManager.UpdateAsync(usuario);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            CargarRoles();
            return View(modelo);
        }

        var rolesActuales = await _userManager.GetRolesAsync(usuario);
        if (!rolesActuales.Contains(modelo.Rol))
        {
            await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            var resultadoRol = await _userManager.AddToRoleAsync(usuario, modelo.Rol);
            if (!resultadoRol.Succeeded)
            {
                foreach (var error in resultadoRol.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                CargarRoles();
                return View(modelo);
            }
        }

        if (!string.IsNullOrWhiteSpace(modelo.NuevaPassword))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var resultadoPassword = await _userManager.ResetPasswordAsync(usuario, token, modelo.NuevaPassword);
            if (!resultadoPassword.Succeeded)
            {
                foreach (var error in resultadoPassword.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                CargarRoles();
                return View(modelo);
            }
        }

        TempData["Exito"] = "Usuario actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
        {
            return NotFound();
        }

        usuario.Activo = !usuario.Activo;

        if (usuario.Activo)
        {
            await _userManager.SetLockoutEndDateAsync(usuario, null);
        }
        else
        {
            await _userManager.SetLockoutEndDateAsync(usuario, DateTimeOffset.UtcNow.AddYears(100));
        }

        await _userManager.UpdateAsync(usuario);
        TempData["Exito"] = usuario.Activo
            ? "El usuario fue activado."
            : "El usuario fue desactivado.";

        return RedirectToAction(nameof(Index));
    }

    private void CargarRoles()
    {
        ViewBag.Roles = new SelectList(new[] { "Administrador", "Empleado" });
    }
}
