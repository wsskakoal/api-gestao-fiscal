using System.Data;
using Dapper;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IDbConnection _dbConnection;

    public RoleRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<Role?> GetRoleByIdAsync(Guid id)
    {
        const string sql = "SELECT * FROM Roles WHERE Id = @Id";
        return await _dbConnection.QuerySingleOrDefaultAsync<Role>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Role>> GetAllRolesAsync()
    {
        const string sql = "SELECT * FROM Roles";
        return await _dbConnection.QueryAsync<Role>(sql);
    }
}
