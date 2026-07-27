namespace InterDataSoft.Domain.Interfaces;

using System.Collections.Generic;
using System.Threading.Tasks;
using InterDataSoft.Domain.Entities;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<IEnumerable<Ticket>> GetByCompanyIdAsync(int companyId);
    Task<IEnumerable<Ticket>> GetByUserIdAsync(int userId);
    Task<Ticket> AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(int id);
    Task AddCommentAsync(TicketComment comment);
}