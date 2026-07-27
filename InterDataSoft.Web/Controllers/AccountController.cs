namespace InterDataSoft.Web.Controllers;

using System.Security.Claims;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var authResult = await _authService.AuthenticateAsync(model);
        if (authResult == null)
        {
            ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            return View(model);
        }

        // Création de la session par Cookie
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, authResult.UserId.ToString()),
            new(ClaimTypes.Name, authResult.FullName),
            new(ClaimTypes.Email, authResult.Email),
            new(ClaimTypes.Role, authResult.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Dashboard");
    }

    /// <summary>
    /// UC-02 : Déconnexion de l'utilisateur
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}