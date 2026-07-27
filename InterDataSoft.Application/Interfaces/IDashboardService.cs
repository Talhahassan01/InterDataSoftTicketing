namespace InterDataSoft.Application.Interfaces;

using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetGlobalStatsAsync();
    Task<CompanyDashboardDto?> GetCompanyStatsAsync(int companyId);
}