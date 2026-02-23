using System.Data;
using Dapper;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnection _dbConnection;

    public UserRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        return await _dbConnection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        return await _dbConnection.QuerySingleOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        const string sql = "SELECT * FROM Users";
        return await _dbConnection.QueryAsync<User>(sql);
    }

    public async Task CreateUserAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (Id, Name, Email, PasswordHash, RoleId, CreatedAt, IsActive) 
            VALUES (@Id, @Name, @Email, @PasswordHash, @RoleId, @CreatedAt, @IsActive)";
            
        await _dbConnection.ExecuteAsync(sql, user);
    }

    public async Task UpdateUserAsync(User user)
    {
        const string sql = @"
            UPDATE Users 
            SET Name = @Name, Email = @Email, PasswordHash = @PasswordHash, 
                RoleId = @RoleId, IsActive = @IsActive 
            WHERE Id = @Id";
            
        await _dbConnection.ExecuteAsync(sql, user);
    }

    public async Task DeleteUserAsync(Guid id)
    {
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        await _dbConnection.ExecuteAsync(sql, new { Id = id });
    }
}
