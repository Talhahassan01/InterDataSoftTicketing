namespace InterDataSoft.Application.DTOs;

using InterDataSoft.Domain.Entities;

public record CreateUserDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    UserRole Role,
    int? CompanyId
);

public record UpdateUserDto(
    string FirstName,
    string LastName,
    string Email,
    UserRole Role,
    bool IsActive,
    int? CompanyId
);

public record UserResponseDto(
    int IdUser,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsActive,
    int? CompanyId,
    string? CompanyName
);