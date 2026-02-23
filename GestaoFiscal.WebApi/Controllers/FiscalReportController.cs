using GestaoFiscal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFiscal.WebApi.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class FiscalReportController : ControllerBase
{
    private readonly IFiscalReportService _reportService;

    public FiscalReportController(IFiscalReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("companies/{companyId}/xray")]
    public async Task<IActionResult> GetXRay(Guid companyId, [FromQuery] int year, [FromQuery] int month)
    {
        // Se nao passar parametros, pegamos o atual
        if (year == 0) year = DateTime.UtcNow.Year;
        if (month == 0) month = DateTime.UtcNow.Month;

        try
        {
            var report = await _reportService.GenerateCompanyXRayAsync(companyId, month, year);
            return Ok(report);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
