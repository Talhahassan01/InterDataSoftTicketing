namespace InterDataSoft.Application.DTOs;

using System.Collections.Generic;

public record StatusCountDto(
    string Status,
    int Count
);

public record PriorityCountDto(
    string Priority,
    int Count
);

public record DashboardStatsDto(
    int TotalTickets,
    int TotalCompanies,
    int TotalUsers,
    List<StatusCountDto> TicketsByStatus,
    List<PriorityCountDto> TicketsByPriority
);

public record CompanyDashboardDto(
    int CompanyId,
    string CompanyName,
    int TotalTickets,
    List<StatusCountDto> TicketsByStatus
);