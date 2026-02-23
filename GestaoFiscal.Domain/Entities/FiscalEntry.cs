namespace GestaoFiscal.Domain.Entities;

public class FiscalEntry
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    
    // Mês e Ano de competência
    public int Month { get; set; }
    public int Year { get; set; }

    // Colunas de Obrigações Fiscais baseadas no requisito
    public string SendForm { get; set; } = "Nenhum"; // Forma de Envio
    public string ReceiptReason { get; set; } = "Nenhum"; // RCBTO MTVO
    public string OpenBank { get; set; } = "Nenhum";
    public string Extract { get; set; } = "Nenhum"; // Extrato
    public string Expenses { get; set; } = "Nenhum"; // Despesas
    public string AccountingMovement { get; set; } = "Nenhum"; // Mvto Contábil
    public string Status { get; set; } = "Nenhum"; // Status Final
    
    public DateTime LastUpdated { get; set; }
}
