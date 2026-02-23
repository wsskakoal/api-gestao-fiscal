using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;

namespace GestaoFiscal.Application.Services;

public class FiscalReportService : IFiscalReportService
{
    private readonly ICompanyService _companyService;
    private readonly IFiscalEntryService _fiscalEntryService;

    public FiscalReportService(ICompanyService companyService, IFiscalEntryService fiscalEntryService)
    {
        _companyService = companyService;
        _fiscalEntryService = fiscalEntryService;
    }

    public async Task<FiscalXRayDto> GenerateCompanyXRayAsync(Guid companyId, int month, int year)
    {
        var company = await _companyService.GetCompanyByIdAsync(companyId);
        if (company == null) throw new KeyNotFoundException("Empresa não encontrada.");

        var entry = await _fiscalEntryService.GetOrCreateEntryAsync(companyId, month, year);

        var report = new FiscalXRayDto
        {
            CompanyId = company.Id,
            CompanyName = company.Name,
            Cnpj = company.Cnpj,
            Month = month,
            Year = year,
            CurrentFiscalEntry = entry
        };

        // Verificando pendências financeiras / obrigações
        // Pendente se for "Aguardando", "Pendência", "Não enviou" ou "Sem Extrato", etc.
        // O cliente informou as opções, então vamos assumir que as opções problemáticas indicam pendência
        var alerts = new List<string>();

        if (entry.ReceiptReason.Contains("Não enviou") || entry.ReceiptReason.Contains("Aguardando") || entry.ReceiptReason == "Nenhum")
            alerts.Add("Motivo de Recebimento Pendente ou Não Enviado.");

        if (entry.Extract.Contains("Sem") || entry.Extract.Contains("Pendência") || entry.Extract == "Nenhum")
            alerts.Add("Problema com o Extrato.");

        if (entry.Expenses.Contains("Sem") || entry.Expenses.Contains("Pendência") || entry.Expenses == "Nenhum")
            alerts.Add("Problema com as Despesas.");
        
        if (entry.AccountingMovement.Contains("Sem") || entry.AccountingMovement == "Nenhum")
            alerts.Add("Problemas no Movimento Contábil.");

        report.FiscalAlerts = alerts;
        report.HasPendingFiscalEntries = alerts.Any();

        // Verificando Licenças
        var licenseAlerts = new List<LicenseDto>();
        foreach (var license in company.Licenses)
        {
            if (license.Status == "Vencido" || license.Status == "Vencendo")
            {
                licenseAlerts.Add(license);
            }
        }
        
        report.LicensesAlerts = licenseAlerts;
        report.HasExpiringOrExpiredLicenses = licenseAlerts.Any();

        return report;
    }
}
