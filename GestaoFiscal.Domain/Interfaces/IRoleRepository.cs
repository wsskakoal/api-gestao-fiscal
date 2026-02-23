using GestaoFiscal.Domain.Entities;

namespace GestaoFiscal.Domain.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetRoleByIdAsync(Guid id);
    Task<IEnumerable<Role>> GetAllRolesAsync();
}
