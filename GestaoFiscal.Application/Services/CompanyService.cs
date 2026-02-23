using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ILicenseRepository _licenseRepository;

    public CompanyService(ICompanyRepository companyRepository, ILicenseRepository licenseRepository)
    {
        _companyRepository = companyRepository;
        _licenseRepository = licenseRepository;
    }

    public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
    {
        var companies = await _companyRepository.GetAllAsync();
        var dtos = new List<CompanyDto>();

        foreach (var c in companies)
        {
            var licenses = await _licenseRepository.GetByCompanyIdAsync(c.Id);
            
            dtos.Add(new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Cnpj = c.Cnpj,
                IsActive = c.IsActive,
                Licenses = licenses.Select(l => new LicenseDto
                {
                    Id = l.Id,
                    CompanyId = l.CompanyId,
                    Name = l.Name,
                    IssueDate = l.IssueDate,
                    ExpiryDate = l.ExpiryDate,
                    Status = l.Status
                }).ToList()
            });
        }
        return dtos;
    }

    public async Task<CompanyDto?> GetCompanyByIdAsync(Guid id)
    {
        var c = await _companyRepository.GetByIdAsync(id);
        if (c == null) return null;

        var licenses = await _licenseRepository.GetByCompanyIdAsync(c.Id);
        
        return new CompanyDto
        {
            Id = c.Id,
            Name = c.Name,
            Cnpj = c.Cnpj,
            IsActive = c.IsActive,
            Licenses = licenses.Select(l => new LicenseDto
            {
                Id = l.Id,
                CompanyId = l.CompanyId,
                Name = l.Name,
                IssueDate = l.IssueDate,
                ExpiryDate = l.ExpiryDate,
                Status = l.Status
            }).ToList()
        };
    }

    public async Task<CompanyDto> CreateCompanyAsync(CompanyDto companyDto)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = companyDto.Name,
            Cnpj = companyDto.Cnpj,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _companyRepository.CreateAsync(company);
        
        companyDto.Id = company.Id;
        companyDto.IsActive = company.IsActive;
        return companyDto;
    }

    public async Task UpdateCompanyAsync(Guid id, CompanyDto companyDto)
    {
        var company = await _companyRepository.GetByIdAsync(id);
        if (company == null) throw new KeyNotFoundException("Empresa não encontrada");

        company.Name = companyDto.Name;
        company.Cnpj = companyDto.Cnpj;
        company.IsActive = companyDto.IsActive;

        await _companyRepository.UpdateAsync(company);
    }

    public async Task DeleteCompanyAsync(Guid id)
    {
        await _companyRepository.DeleteAsync(id);
    }

    public async Task<LicenseDto> AddLicenseAsync(Guid companyId, LicenseDto licenseDto)
    {
        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null) throw new KeyNotFoundException("Empresa não encontrada");

        var license = new License
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            Name = licenseDto.Name,
            IssueDate = licenseDto.IssueDate,
            ExpiryDate = licenseDto.ExpiryDate
        };

        await _licenseRepository.CreateAsync(license);

        licenseDto.Id = license.Id;
        licenseDto.CompanyId = license.CompanyId;
        licenseDto.Status = license.Status;

        return licenseDto;
    }

    public async Task UpdateLicenseAsync(Guid licenseId, LicenseDto licenseDto)
    {
        var license = await _licenseRepository.GetByIdAsync(licenseId);
        if (license == null) throw new KeyNotFoundException("Licença não encontrada");

        license.Name = licenseDto.Name;
        license.IssueDate = licenseDto.IssueDate;
        license.ExpiryDate = licenseDto.ExpiryDate;

        await _licenseRepository.UpdateAsync(license);
    }

    public async Task DeleteLicenseAsync(Guid licenseId)
    {
        await _licenseRepository.DeleteAsync(licenseId);
    }
}
