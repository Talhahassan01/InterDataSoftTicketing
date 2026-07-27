namespace InterDataSoft.Domain.Entities;

using System;
using System.Collections.Generic;

public class Ticket
{
    public int IdTicket { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.New;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Client créateur du ticket
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    // Agent de support assigné (optionnel)
    public int? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }

    // Entreprise concernée
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    // Liste des commentaires / suivis
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}