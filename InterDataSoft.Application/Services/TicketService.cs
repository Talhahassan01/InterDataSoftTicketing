namespace InterDataSoft.Application.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Domain.Entities;
using InterDataSoft.Domain.Interfaces;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IEnumerable<TicketResponseDto>> GetAllTicketsAsync()
    {
        var tickets = await _ticketRepository.GetAllAsync();
        return tickets.Select(MapToResponseDto);
    }

    public async Task<TicketResponseDto?> GetTicketByIdAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        return ticket == null ? null : MapToResponseDto(ticket);
    }

    public async Task<IEnumerable<TicketResponseDto>> GetTicketsByCompanyAsync(int companyId)
    {
        var tickets = await _ticketRepository.GetByCompanyIdAsync(companyId);
        return tickets.Select(MapToResponseDto);
    }

    public async Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto dto)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = TicketStatus.New,
            CreatedById = dto.CreatedById,
            CompanyId = dto.CompanyId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _ticketRepository.AddAsync(ticket);
        
        // Rechargement explicite pour inclure les relations (CreatedBy, Company, etc.)
        var fullTicket = await _ticketRepository.GetByIdAsync(created.IdTicket);
        return MapToResponseDto(fullTicket ?? created);
    }

    public async Task<bool> UpdateTicketAsync(int id, UpdateTicketDto dto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null) return false;

        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.Priority = dto.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket);
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, UpdateTicketStatusDto dto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null) return false;

        ticket.Status = dto.Status;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket);
        return true;
    }

    public async Task<bool> AssignTicketAsync(int id, AssignTicketDto dto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null) return false;

        ticket.AssignedToId = dto.AssignedToId;
        ticket.Status = TicketStatus.InProgress;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket);
        return true;
    }

    public async Task<bool> AddCommentAsync(int ticketId, AddCommentDto dto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        var comment = new TicketComment
        {
            TicketId = ticketId,
            UserId = dto.UserId,
            Message = dto.Message,
            CreatedAt = DateTime.UtcNow
        };

        await _ticketRepository.AddCommentAsync(comment);

        ticket.UpdatedAt = DateTime.UtcNow;
        await _ticketRepository.UpdateAsync(ticket);

        return true;
    }

    private static TicketResponseDto MapToResponseDto(Ticket t) => new(
        t.IdTicket,
        t.Title,
        t.Description,
        t.Status.ToString(),
        t.Priority.ToString(),
        t.CreatedAt,
        t.UpdatedAt,
        t.CreatedById,
        t.CreatedBy != null ? $"{t.CreatedBy.FirstName} {t.CreatedBy.LastName}".Trim() : string.Empty,
        t.AssignedToId,
        t.AssignedTo != null ? $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}".Trim() : null,
        t.CompanyId,
        t.Company?.Name ?? string.Empty,
        t.Comments?.Select(c => new TicketCommentResponseDto(
            c.IdComment,
            c.Message,
            c.CreatedAt,
            c.UserId,
            c.User != null ? $"{c.User.FirstName} {c.User.LastName}".Trim() : string.Empty
        )).ToList() ?? new List<TicketCommentResponseDto>()
    );
}