namespace InterDataSoft.Application.Services;

using System;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Domain.Interfaces;
using BCrypt.Net;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator; // Utilisation de l'interface !

    public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    /// <summary>
    /// UC-01 : Connexion utilisateur
    /// </summary>
    public async Task<AuthResponseDto?> AuthenticateAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null || !user.IsActive)
        {
            return null;
        }

        bool isPasswordValid = BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            return null;
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        var expiration = DateTime.UtcNow.AddHours(8);

        return new AuthResponseDto(
            UserId: user.IdUser,
            FullName: $"{user.FirstName} {user.LastName}",
            Email: user.Email,
            Role: user.Role.ToString(),
            Token: token,
            Expiration: expiration
        );
    }

    /// <summary>
    /// UC-03 : Demande de réinitialisation
    /// </summary>
    public async Task<bool> RequestPasswordResetAsync(ForgotPasswordRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
        {
            return true;
        }

        user.PasswordResetToken = Guid.NewGuid().ToString("N");
        user.ResetTokenExpiresAt = DateTime.UtcNow.AddHours(1);

        await _userRepository.UpdateAsync(user);
        return true;
    }

    /// <summary>
    /// UC-03 : Confirmation de réinitialisation
    /// </summary>
    public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var user = await _userRepository.GetByResetTokenAsync(request.Token);

        if (user == null || user.ResetTokenExpiresAt < DateTime.UtcNow)
        {
            return false;
        }

        user.PasswordHash = BCrypt.HashPassword(request.NewPassword);
        user.PasswordResetToken = null;
        user.ResetTokenExpiresAt = null;

        await _userRepository.UpdateAsync(user);
        return true;
    }
}