namespace InterDataSoft.Application.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Domain.Entities;
using InterDataSoft.Domain.Interfaces;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<IEnumerable<CompanyResponseDto>> GetAllCompaniesAsync()
    {
        var companies = await _companyRepository.GetAllAsync();
        return companies.Select(MapToResponseDto);
    }

    public async Task<CompanyResponseDto?> GetCompanyByIdAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        return company == null ? null : MapToResponseDto(company);
    }

    public async Task<CompanyResponseDto> CreateCompanyAsync(CreateCompanyDto dto)
    {
        var company = new Company
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            IsActive = true
        };

        var created = await _companyRepository.AddAsync(company);
        return MapToResponseDto(created);
    }

    public async Task<bool> UpdateCompanyAsync(int id, UpdateCompanyDto dto)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null) return false;

        company.Name = dto.Name;
        company.Email = dto.Email;
        company.Phone = dto.Phone;
        company.Address = dto.Address;
        company.IsActive = dto.IsActive;

        await _companyRepository.UpdateAsync(company);
        return true;
    }

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null) return false;

        await _companyRepository.DeleteAsync(id);
        return true;
    }

    private static CompanyResponseDto MapToResponseDto(Company c) => new(
        c.IdCompany,
        c.Name,
        c.Email,
        c.Phone,
        c.Address,
        c.IsActive,
        c.CreatedAt
    );
}