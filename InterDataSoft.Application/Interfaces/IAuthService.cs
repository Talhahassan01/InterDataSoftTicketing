namespace InterDataSoft.Application.Interfaces;

using InterDataSoft.Application.DTOs;

public interface IAuthService
{
    Task<AuthResponseDto?> AuthenticateAsync(LoginRequestDto request);
    Task<bool> RequestPasswordResetAsync(ForgotPasswordRequestDto request);
    Task<bool> ResetPasswordAsync(ResetPasswordRequestDto request);
}