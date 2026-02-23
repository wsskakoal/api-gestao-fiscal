namespace GestaoFiscal.Application.DTOs;

public class FiscalEntryDto
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    
    // (Nenhum, Visão, E-mail, Malote, Digisac)
    public string SendForm { get; set; } = string.Empty;
    
    // (Nenhum, Não enviou, Aguardando, Sim, e-mail, Sim, físico, Sim, digisac)
    public string ReceiptReason { get; set; } = string.Empty;
    
    // (Nenhum, Sim SSC, Sim OK, Não)
    public string OpenBank { get; set; } = string.Empty;
    
    // (Nenhum, Sem Extrato, Pendência, Lançado)
    public string Extract { get; set; } = string.Empty;
    
    // (Nenhum, Sem despesas, Pendência, Lançado)
    public string Expenses { get; set; } = string.Empty;
    
    // (Nenhum, Malote OK, Sem Malote)
    public string AccountingMovement { get; set; } = string.Empty;
    
    // (Nenhum, Lcto C/Malote, Lcto S/Malote)
    public string Status { get; set; } = string.Empty;
}

public class UpdateFiscalEntryDto
{
    // Apenas a coluna que será atualizada de forma individual via debounce.
    // Pode vir todos os campos ou criar endpoints para cada, mas enviar tudo de uma vez é mais simples pelo Frontend.
    public string SendForm { get; set; } = string.Empty;
    public string ReceiptReason { get; set; } = string.Empty;
    public string OpenBank { get; set; } = string.Empty;
    public string Extract { get; set; } = string.Empty;
    public string Expenses { get; set; } = string.Empty;
    public string AccountingMovement { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
