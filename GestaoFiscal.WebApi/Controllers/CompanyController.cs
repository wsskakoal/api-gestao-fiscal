using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFiscal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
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
    public async Task<IActionResult> GetById(Guid id)
    {
        var company = await _companyService.GetCompanyByIdAsync(id);
        if (company == null) return NotFound("Empresa não encontrada.");
        return Ok(company);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CompanyDto companyDto)
    {
        var created = await _companyService.CreateCompanyAsync(companyDto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CompanyDto companyDto)
    {
        try
        {
            await _companyService.UpdateCompanyAsync(id, companyDto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _companyService.DeleteCompanyAsync(id);
        return NoContent();
    }

    // --- Endpoints de Licenças ---

    [HttpPost("{id}/licenses")]
    public async Task<IActionResult> AddLicense(Guid id, [FromBody] LicenseDto licenseDto)
    {
        try
        {
            var created = await _companyService.AddLicenseAsync(id, licenseDto);
            return Ok(created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("licenses/{licenseId}")]
    public async Task<IActionResult> UpdateLicense(Guid licenseId, [FromBody] LicenseDto licenseDto)
    {
        try
        {
            await _companyService.UpdateLicenseAsync(licenseId, licenseDto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("licenses/{licenseId}")]
    public async Task<IActionResult> DeleteLicense(Guid licenseId)
    {
        await _companyService.DeleteLicenseAsync(licenseId);
        return NoContent();
    }
}
