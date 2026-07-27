namespace InterDataSoft.Application.DTOs;

using System;
using System.Collections.Generic;
using InterDataSoft.Domain.Entities;

public record CreateTicketDto(
    string Title,
    string Description,
    TicketPriority Priority,
    int CreatedById,
    int CompanyId
);

public record UpdateTicketDto(
    string Title,
    string Description,
    TicketPriority Priority
);

public record UpdateTicketStatusDto(
    TicketStatus Status
);

public record AssignTicketDto(
    int AssignedToId
);

public record AddCommentDto(
    int UserId,
    string Message
);

public record TicketCommentResponseDto(
    int IdComment,
    string Message,
    DateTime CreatedAt,
    int UserId,
    string UserName
);

public record TicketResponseDto(
    int IdTicket,
    string Title,
    string Description,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int CreatedById,
    string CreatedByName,
    int? AssignedToId,
    string? AssignedToName,
    int CompanyId,
    string CompanyName,
    List<TicketCommentResponseDto> Comments
);