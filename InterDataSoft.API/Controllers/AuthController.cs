namespace InterDataSoft.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Application.DTOs;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // Seul IAuthService doit être injecté ici !
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.AuthenticateAsync(request);
        if (result == null)
        {
            return Unauthorized(new { message = "Identifiants invalides ou compte inactif." });
        }

        return Ok(result);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        await _authService.RequestPasswordResetAsync(request);
        return Ok(new { message = "Si l'adresse existe, un lien de réinitialisation a été envoyé." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        var success = await _authService.ResetPasswordAsync(request);
        if (!success)
        {
            return BadRequest(new { message = "Jeton invalide ou expiré." });
        }

        return Ok(new { message = "Mot de passe réinitialisé avec succès." });
    }
}