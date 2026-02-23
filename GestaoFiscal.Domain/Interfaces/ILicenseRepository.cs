using GestaoFiscal.Domain.Entities;

namespace GestaoFiscal.Domain.Interfaces;

public interface ILicenseRepository
{
    Task<IEnumerable<License>> GetByCompanyIdAsync(Guid companyId);
    Task<License?> GetByIdAsync(Guid id);
    Task CreateAsync(License license);
    Task UpdateAsync(License license);
    Task DeleteAsync(Guid id);
}
