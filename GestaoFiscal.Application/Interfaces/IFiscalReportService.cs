using GestaoFiscal.Application.DTOs;

namespace GestaoFiscal.Application.Interfaces;

public interface IFiscalReportService
{
    Task<FiscalXRayDto> GenerateCompanyXRayAsync(Guid companyId, int month, int year);
}
