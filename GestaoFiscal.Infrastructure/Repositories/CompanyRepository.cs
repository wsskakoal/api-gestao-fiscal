using System.Data;
using Dapper;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Infrastructure.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly IDbConnection _dbConnection;

    public CompanyRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<Company?> GetByIdAsync(Guid id)
    {
        const string sql = "SELECT * FROM Companies WHERE Id = @Id";
        return await _dbConnection.QuerySingleOrDefaultAsync<Company>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Company>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Companies ORDER BY Name";
        return await _dbConnection.QueryAsync<Company>(sql);
    }

    public async Task CreateAsync(Company company)
    {
        const string sql = @"
            INSERT INTO Companies (Id, Name, Cnpj, IsActive, CreatedAt) 
            VALUES (@Id, @Name, @Cnpj, @IsActive, @CreatedAt)";
            
        await _dbConnection.ExecuteAsync(sql, company);
    }

    public async Task UpdateAsync(Company company)
    {
        const string sql = @"
            UPDATE Companies 
            SET Name = @Name, Cnpj = @Cnpj, IsActive = @IsActive 
            WHERE Id = @Id";
            
        await _dbConnection.ExecuteAsync(sql, company);
    }

    public async Task DeleteAsync(Guid id)
    {
        const string sql = "DELETE FROM Companies WHERE Id = @Id";
        await _dbConnection.ExecuteAsync(sql, new { Id = id });
    }
}
