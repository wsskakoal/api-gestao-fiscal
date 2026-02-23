using System.Data;
using Dapper;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Infrastructure.Repositories;

public class FiscalEntryRepository : IFiscalEntryRepository
{
    private readonly IDbConnection _dbConnection;

    public FiscalEntryRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<FiscalEntry>> GetEntriesByCompanyAndPeriodAsync(Guid companyId, int year)
    {
        const string sql = @"
            SELECT * FROM FiscalEntries 
            WHERE CompanyId = @CompanyId AND Year = @Year 
            ORDER BY Month";
            
        return await _dbConnection.QueryAsync<FiscalEntry>(sql, new { CompanyId = companyId, Year = year });
    }

    public async Task<FiscalEntry?> GetEntryAsync(Guid companyId, int month, int year)
    {
        const string sql = @"
            SELECT * FROM FiscalEntries 
            WHERE CompanyId = @CompanyId AND Month = @Month AND Year = @Year";
            
        return await _dbConnection.QuerySingleOrDefaultAsync<FiscalEntry>(sql, new { CompanyId = companyId, Month = month, Year = year });
    }

    public async Task CreateAsync(FiscalEntry entry)
    {
        const string sql = @"
            INSERT INTO FiscalEntries (Id, CompanyId, Month, Year, SendForm, ReceiptReason, OpenBank, Extract, Expenses, AccountingMovement, Status, LastUpdated) 
            VALUES (@Id, @CompanyId, @Month, @Year, @SendForm, @ReceiptReason, @OpenBank, @Extract, @Expenses, @AccountingMovement, @Status, @LastUpdated)";
            
        await _dbConnection.ExecuteAsync(sql, entry);
    }

    public async Task UpdateAsync(FiscalEntry entry)
    {
        const string sql = @"
            UPDATE FiscalEntries 
            SET SendForm = @SendForm, ReceiptReason = @ReceiptReason, OpenBank = @OpenBank, 
                Extract = @Extract, Expenses = @Expenses, AccountingMovement = @AccountingMovement, 
                Status = @Status, LastUpdated = @LastUpdated 
            WHERE Id = @Id";
            
        await _dbConnection.ExecuteAsync(sql, entry);
    }
}
