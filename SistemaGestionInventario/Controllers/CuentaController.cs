using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers;

public class CuentaController : Controller
{
    private readonly SignInManager<Usuario> _signInManager;
    private readonly UserManager<Usuario> _userManager;

    public CuentaController(SignInManager<Usuario> signInManager, UserManager<Usuario> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult IniciarSesion(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarSesion(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuario = await _userManager.FindByEmailAsync(modelo.Email.Trim());
        if (usuario == null)
        {
            ModelState.AddModelError(string.Empty, "Correo electrónico o contraseña incorrectos.");
            return View(modelo);
        }

        if (!usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "La cuenta se encuentra desactivada.");
            return View(modelo);
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            usuario.UserName!, modelo.Password, modelo.RememberMe, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
            {
                return Redirect(modelo.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        if (resultado.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente por intentos fallidos.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Correo electrónico o contraseña incorrectos.");
        }

        return View(modelo);
    }

    [Authorize]
    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> CerrarSesion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(IniciarSesion));
    }

    [Authorize]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> RegistroInicial()
    {
        if (await _userManager.Users.AnyAsync())
        {
            return RedirectToAction(nameof(IniciarSesion));
        }

        return View(new RegistroInicialViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistroInicial(RegistroInicialViewModel modelo)
    {
        if (await _userManager.Users.AnyAsync())
        {
            return RedirectToAction(nameof(IniciarSesion));
        }

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuario = new Usuario
        {
            NombreCompleto = modelo.NombreCompleto.Trim(),
            Email = modelo.Email.Trim(),
            UserName = modelo.Email.Trim(),
            EmailConfirmed = true,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(modelo);
        }

        await _userManager.AddToRoleAsync(usuario, "Administrador");
        await _signInManager.SignInAsync(usuario, isPersistent: false);
        TempData["Exito"] = "Administrador inicial creado correctamente.";
        return RedirectToAction("Index", "Home");
    }
}
