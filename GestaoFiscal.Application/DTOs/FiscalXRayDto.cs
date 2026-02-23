using GestaoFiscal.Application.DTOs;

namespace GestaoFiscal.Application.DTOs;

public class FiscalXRayDto
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    
    public bool HasPendingFiscalEntries { get; set; }
    public List<string> FiscalAlerts { get; set; } = new();
    
    public bool HasExpiringOrExpiredLicenses { get; set; }
    public List<LicenseDto> LicensesAlerts { get; set; } = new();
    
    public FiscalEntryDto? CurrentFiscalEntry { get; set; }
}
