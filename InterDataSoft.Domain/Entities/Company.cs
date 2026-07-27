namespace InterDataSoft.Domain.Entities;

using System;
using System.Collections.Generic;

public class Company
{
    public int IdCompany { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relation : Une entreprise a plusieurs utilisateurs / tickets
    public ICollection<User> Users { get; set; } = new List<User>();
}