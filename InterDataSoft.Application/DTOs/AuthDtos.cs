namespace InterDataSoft.Application.DTOs;

public record LoginRequestDto(string Email, string Password);

public record AuthResponseDto(
    int UserId, 
    string FullName, 
    string Email, 
    string Role, 
    string Token, 
    DateTime Expiration
);

public record ForgotPasswordRequestDto(string Email);

public record ResetPasswordRequestDto(string Token, string NewPassword);