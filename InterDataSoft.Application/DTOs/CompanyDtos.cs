namespace InterDataSoft.Application.DTOs;

public record CreateCompanyDto(
    string Name,
    string Email,
    string? Phone,
    string? Address
);

public record UpdateCompanyDto(
    string Name,
    string Email,
    string? Phone,
    string? Address,
    bool IsActive
);

public record CompanyResponseDto(
    int IdCompany,
    string Name,
    string Email,
    string? Phone,
    string? Address,
    bool IsActive,
    DateTime CreatedAt
);