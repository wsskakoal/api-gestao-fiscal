using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Domain.Entities;

namespace GestaoFiscal.Application.Interfaces;

public interface ICompanyService
{
    Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
    Task<CompanyDto?> GetCompanyByIdAsync(Guid id);
    Task<CompanyDto> CreateCompanyAsync(CompanyDto companyDto);
    Task UpdateCompanyAsync(Guid id, CompanyDto companyDto);
    Task DeleteCompanyAsync(Guid id);
    
    // Licenças
    Task<LicenseDto> AddLicenseAsync(Guid companyId, LicenseDto licenseDto);
    Task UpdateLicenseAsync(Guid licenseId, LicenseDto licenseDto);
    Task DeleteLicenseAsync(Guid licenseId);
}
