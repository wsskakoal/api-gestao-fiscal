using System.Data;
using Dapper;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Infrastructure.Repositories;

public class LicenseRepository : ILicenseRepository
{
    private readonly IDbConnection _dbConnection;

    public LicenseRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<License>> GetByCompanyIdAsync(Guid companyId)
    {
        const string sql = "SELECT * FROM Licenses WHERE CompanyId = @CompanyId ORDER BY ExpiryDate";
        return await _dbConnection.QueryAsync<License>(sql, new { CompanyId = companyId });
    }

    public async Task<License?> GetByIdAsync(Guid id)
    {
        const string sql = "SELECT * FROM Licenses WHERE Id = @Id";
        return await _dbConnection.QuerySingleOrDefaultAsync<License>(sql, new { Id = id });
    }

    public async Task CreateAsync(License license)
    {
        const string sql = @"
            INSERT INTO Licenses (Id, CompanyId, Name, IssueDate, ExpiryDate) 
            VALUES (@Id, @CompanyId, @Name, @IssueDate, @ExpiryDate)";
            
        await _dbConnection.ExecuteAsync(sql, license);
    }

    public async Task UpdateAsync(License license)
    {
        const string sql = @"
            UPDATE Licenses 
            SET Name = @Name, IssueDate = @IssueDate, ExpiryDate = @ExpiryDate 
            WHERE Id = @Id";
            
        await _dbConnection.ExecuteAsync(sql, license);
    }

    public async Task DeleteAsync(Guid id)
    {
        const string sql = "DELETE FROM Licenses WHERE Id = @Id";
        await _dbConnection.ExecuteAsync(sql, new { Id = id });
    }
}
