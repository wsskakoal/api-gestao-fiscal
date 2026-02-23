namespace GestaoFiscal.Domain.Entities;

public class Role
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Permissions { get; set; } = string.Empty; // Permissões armazenadas em JSON ou vírgula
}
