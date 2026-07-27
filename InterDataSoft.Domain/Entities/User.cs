namespace InterDataSoft.Domain.Entities;

using System;

public class User
{
    public int IdUser { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    public string? PasswordResetToken { get; set; }
    public DateTime? ResetTokenExpiresAt { get; set; }

    // Clé étrangère et propriété de navigation vers Company
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }
}