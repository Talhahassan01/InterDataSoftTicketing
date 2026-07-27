namespace InterDataSoft.API.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var companies = await _companyService.GetAllCompaniesAsync();
        return Ok(companies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var company = await _companyService.GetCompanyByIdAsync(id);
        if (company == null) return NotFound(new { message = "Entreprise non trouvée." });
        return Ok(company);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto)
    {
        var created = await _companyService.CreateCompanyAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.IdCompany }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCompanyDto dto)
    {
        var success = await _companyService.UpdateCompanyAsync(id, dto);
        if (!success) return NotFound(new { message = "Entreprise non trouvée." });
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _companyService.DeleteCompanyAsync(id);
        if (!success) return NotFound(new { message = "Entreprise non trouvée." });
        return NoContent();
    }
}