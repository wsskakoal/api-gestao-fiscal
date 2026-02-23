namespace GestaoFiscal.Domain.Entities;

public class License
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty; // Ex: Certificado Digital, Certificado Bombeiro
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    
    // Pode ser Válido, Vencendo (<= 30 dias), Vencido
    public string Status 
    {
        get 
        {
            if (DateTime.UtcNow.Date > ExpiryDate.Date) return "Vencido";
            if (DateTime.UtcNow.Date >= ExpiryDate.AddDays(-30).Date) return "Vencendo";
            return "Válido";
        }
    }
}
