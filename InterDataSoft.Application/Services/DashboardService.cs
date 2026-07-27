namespace InterDataSoft.Application.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Domain.Entities;
using InterDataSoft.Domain.Interfaces;

public class DashboardService : IDashboardService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IUserRepository _userRepository;

    public DashboardService(
        ITicketRepository ticketRepository,
        ICompanyRepository companyRepository,
        IUserRepository userRepository)
    {
        _ticketRepository = ticketRepository;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
    }

    public async Task<DashboardStatsDto> GetGlobalStatsAsync()
    {
        var tickets = (await _ticketRepository.GetAllAsync()).ToList();
        var companies = await _companyRepository.GetAllAsync();
        var users = await _userRepository.GetAllAsync();

        var ticketsByStatus = Enum.GetValues<TicketStatus>()
            .Select(status => new StatusCountDto(
                status.ToString(),
                tickets.Count(t => t.Status == status)
            )).ToList();

        var ticketsByPriority = Enum.GetValues<TicketPriority>()
            .Select(priority => new PriorityCountDto(
                priority.ToString(),
                tickets.Count(t => t.Priority == priority)
            )).ToList();

        return new DashboardStatsDto(
            tickets.Count,
            companies.Count(),
            users.Count(),
            ticketsByStatus,
            ticketsByPriority
        );
    }

    public async Task<CompanyDashboardDto?> GetCompanyStatsAsync(int companyId)
    {
        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null) return null;

        var tickets = (await _ticketRepository.GetByCompanyIdAsync(companyId)).ToList();

        var ticketsByStatus = Enum.GetValues<TicketStatus>()
            .Select(status => new StatusCountDto(
                status.ToString(),
                tickets.Count(t => t.Status == status)
            )).ToList();

        return new CompanyDashboardDto(
            company.IdCompany,
            company.Name,
            tickets.Count,
            ticketsByStatus
        );
    }
}