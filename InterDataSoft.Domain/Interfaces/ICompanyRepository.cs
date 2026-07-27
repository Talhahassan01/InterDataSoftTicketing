namespace InterDataSoft.Domain.Interfaces;

using System.Collections.Generic;
using System.Threading.Tasks;
using InterDataSoft.Domain.Entities;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id);
    Task<IEnumerable<Company>> GetAllAsync();
    Task<Company> AddAsync(Company company);
    Task UpdateAsync(Company company);
    Task DeleteAsync(int id);
}