using GestaoFiscal.Domain.Entities;

namespace GestaoFiscal.Domain.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(Guid id);
    Task<IEnumerable<Company>> GetAllAsync();
    Task CreateAsync(Company company);
    Task UpdateAsync(Company company);
    Task DeleteAsync(Guid id);
}
