using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFiscal.WebApi.Controllers;

[ApiController]
[Route("api/companies/{companyId}/fiscal-entries")]
[Authorize]
public class FiscalEntryController : ControllerBase
{
    private readonly IFiscalEntryService _fiscalEntryService;

    public FiscalEntryController(IFiscalEntryService fiscalEntryService)
    {
        _fiscalEntryService = fiscalEntryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetEntries(Guid companyId, [FromQuery] int year)
    {
        var entries = await _fiscalEntryService.GetCompanyEntriesAsync(companyId, year);
        return Ok(entries);
    }

    [HttpGet("{year}/{month}")]
    public async Task<IActionResult> GetOrCreateEntry(Guid companyId, int year, int month)
    {
        try
        {
            var entry = await _fiscalEntryService.GetOrCreateEntryAsync(companyId, month, year);
            return Ok(entry);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{year}/{month}")]
    public async Task<IActionResult> UpdateEntry(Guid companyId, int year, int month, [FromBody] UpdateFiscalEntryDto dto)
    {
        try
        {
            await _fiscalEntryService.UpdateEntryAsync(companyId, month, year, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
