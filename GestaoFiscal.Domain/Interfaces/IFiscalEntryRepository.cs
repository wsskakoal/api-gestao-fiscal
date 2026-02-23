using GestaoFiscal.Domain.Entities;

namespace GestaoFiscal.Domain.Interfaces;

public interface IFiscalEntryRepository
{
    Task<IEnumerable<FiscalEntry>> GetEntriesByCompanyAndPeriodAsync(Guid companyId, int year);
    Task<FiscalEntry?> GetEntryAsync(Guid companyId, int month, int year);
    Task CreateAsync(FiscalEntry entry);
    Task UpdateAsync(FiscalEntry entry);
}
