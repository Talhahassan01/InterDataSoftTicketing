namespace InterDataSoft.Application.Interfaces;

using System.Collections.Generic;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;

public interface ITicketService
{
    Task<IEnumerable<TicketResponseDto>> GetAllTicketsAsync();
    Task<TicketResponseDto?> GetTicketByIdAsync(int id);
    Task<IEnumerable<TicketResponseDto>> GetTicketsByCompanyAsync(int companyId);
    Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto dto);
    Task<bool> UpdateTicketAsync(int id, UpdateTicketDto dto);
    Task<bool> UpdateStatusAsync(int id, UpdateTicketStatusDto dto);
    Task<bool> AssignTicketAsync(int id, AssignTicketDto dto);
    Task<bool> AddCommentAsync(int ticketId, AddCommentDto dto);
}