using GestaoFiscal.Application.DTOs;

namespace GestaoFiscal.Application.Interfaces;

public interface IFiscalEntryService
{
    Task<IEnumerable<FiscalEntryDto>> GetCompanyEntriesAsync(Guid companyId, int year);
    Task<FiscalEntryDto> GetOrCreateEntryAsync(Guid companyId, int month, int year);
    Task UpdateEntryAsync(Guid companyId, int month, int year, UpdateFiscalEntryDto dto);
}
