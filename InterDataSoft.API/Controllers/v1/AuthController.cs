namespace InterDataSoft.API.Controllers.v1;

using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// UC-01 : Authentification de l'utilisateur
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var response = await _authService.AuthenticateAsync(request);
        if (response == null)
            return Unauthorized(new { message = "Identifiants invalides ou compte désactivé." });

        return Ok(response);
    }

    /// <summary>
    /// UC-03 : Demander la réinitialisation de mot de passe
    /// </summary>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        await _authService.RequestPasswordResetAsync(request);
        return Ok(new { message = "Si l'adresse existe, un courriel de réinitialisation a été envoyé." });
    }

    /// <summary>
    /// UC-03 : Valider et appliquer le nouveau mot de passe
    /// </summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        var success = await _authService.ResetPasswordAsync(request);
        if (!success)
            return BadRequest(new { message = "Jeton expiré ou invalide." });

        return Ok(new { message = "Mot de passe réinitialisé avec succès." });
    }
}