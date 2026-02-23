using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Application.Services;

public class FiscalEntryService : IFiscalEntryService
{
    private readonly IFiscalEntryRepository _fiscalEntryRepository;
    private readonly ICompanyRepository _companyRepository;

    public FiscalEntryService(IFiscalEntryRepository fiscalEntryRepository, ICompanyRepository companyRepository)
    {
        _fiscalEntryRepository = fiscalEntryRepository;
        _companyRepository = companyRepository;
    }

    public async Task<IEnumerable<FiscalEntryDto>> GetCompanyEntriesAsync(Guid companyId, int year)
    {
        var entries = await _fiscalEntryRepository.GetEntriesByCompanyAndPeriodAsync(companyId, year);
        
        return entries.Select(e => new FiscalEntryDto
        {
            Id = e.Id,
            CompanyId = e.CompanyId,
            Month = e.Month,
            Year = e.Year,
            SendForm = e.SendForm,
            ReceiptReason = e.ReceiptReason,
            OpenBank = e.OpenBank,
            Extract = e.Extract,
            Expenses = e.Expenses,
            AccountingMovement = e.AccountingMovement,
            Status = e.Status
        });
    }

    public async Task<FiscalEntryDto> GetOrCreateEntryAsync(Guid companyId, int month, int year)
    {
        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null || !company.IsActive)
            throw new InvalidOperationException("Empresa não encontrada ou inativa.");

        var entry = await _fiscalEntryRepository.GetEntryAsync(companyId, month, year);
        
        if (entry == null)
        {
            // Cria um novo caso não exista
            entry = new FiscalEntry
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Month = month,
                Year = year,
                LastUpdated = DateTime.UtcNow
            };
            await _fiscalEntryRepository.CreateAsync(entry);
        }

        return new FiscalEntryDto
        {
            Id = entry.Id,
            CompanyId = entry.CompanyId,
            Month = entry.Month,
            Year = entry.Year,
            SendForm = entry.SendForm,
            ReceiptReason = entry.ReceiptReason,
            OpenBank = entry.OpenBank,
            Extract = entry.Extract,
            Expenses = entry.Expenses,
            AccountingMovement = entry.AccountingMovement,
            Status = entry.Status
        };
    }

    public async Task UpdateEntryAsync(Guid companyId, int month, int year, UpdateFiscalEntryDto dto)
    {
        var company = await _companyRepository.GetByIdAsync(companyId);
        if (company == null || !company.IsActive)
            throw new InvalidOperationException("Não é possível alterar lançamentos de uma empresa inativa.");

        var entry = await _fiscalEntryRepository.GetEntryAsync(companyId, month, year);
        
        if (entry == null)
            throw new KeyNotFoundException("Lançamento não encontrado para este mês. Efetue a criação primeiro.");

        entry.SendForm = string.IsNullOrWhiteSpace(dto.SendForm) ? "Nenhum" : dto.SendForm;
        entry.ReceiptReason = string.IsNullOrWhiteSpace(dto.ReceiptReason) ? "Nenhum" : dto.ReceiptReason;
        entry.OpenBank = string.IsNullOrWhiteSpace(dto.OpenBank) ? "Nenhum" : dto.OpenBank;
        entry.Extract = string.IsNullOrWhiteSpace(dto.Extract) ? "Nenhum" : dto.Extract;
        entry.Expenses = string.IsNullOrWhiteSpace(dto.Expenses) ? "Nenhum" : dto.Expenses;
        entry.AccountingMovement = string.IsNullOrWhiteSpace(dto.AccountingMovement) ? "Nenhum" : dto.AccountingMovement;
        entry.Status = string.IsNullOrWhiteSpace(dto.Status) ? "Nenhum" : dto.Status;
        entry.LastUpdated = DateTime.UtcNow;

        await _fiscalEntryRepository.UpdateAsync(entry);
    }
}
