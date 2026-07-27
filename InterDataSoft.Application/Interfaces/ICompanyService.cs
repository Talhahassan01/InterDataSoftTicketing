namespace InterDataSoft.Application.Interfaces;

using System.Collections.Generic;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;

public interface ICompanyService
{
    Task<IEnumerable<CompanyResponseDto>> GetAllCompaniesAsync();
    Task<CompanyResponseDto?> GetCompanyByIdAsync(int id);
    Task<CompanyResponseDto> CreateCompanyAsync(CreateCompanyDto dto);
    Task<bool> UpdateCompanyAsync(int id, UpdateCompanyDto dto);
    Task<bool> DeleteCompanyAsync(int id);
}