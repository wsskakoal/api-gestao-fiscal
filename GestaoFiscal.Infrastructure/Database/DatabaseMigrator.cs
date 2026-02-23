using Dapper;
using System.Data;
using System.Data.Common;

namespace GestaoFiscal.Infrastructure.Database;

public class DatabaseMigrator
{
    private readonly IDbConnection _connection;

    public DatabaseMigrator(IDbConnection connection)
    {
        _connection = connection;
    }

    public void Migrate(string? scriptsFolder = null)
    {
        // First try disk-based scripts (convenient for development)
        var assemblyPath = System.IO.Path.GetDirectoryName(typeof(DatabaseMigrator).Assembly.Location)!;
        var projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(assemblyPath, "..", "..", "..", ".."));
        var defaultScriptsPath = System.IO.Path.Combine(projectRoot, "GestaoFiscal.Infrastructure", "Database", "Scripts");
        var scriptsPath = scriptsFolder ?? defaultScriptsPath;

        List<(string name, string sql)> scripts = new();

        if (System.IO.Directory.Exists(scriptsPath))
        {
            var files = System.IO.Directory.GetFiles(scriptsPath, "*.sql")
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToList();

            foreach (var file in files)
            {
                var sql = System.IO.File.ReadAllText(file);
                if (string.IsNullOrWhiteSpace(sql))
                    continue;
                scripts.Add((System.IO.Path.GetFileName(file), sql));
            }
        }
        else
        {
            // Fallback: read embedded resources from the infrastructure assembly
            var asm = typeof(DatabaseMigrator).Assembly;
            var resources = asm.GetManifestResourceNames()
                .Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();

            foreach (var res in resources)
            {
                using var stream = asm.GetManifestResourceStream(res);
                if (stream == null)
                    continue;
                using var reader = new System.IO.StreamReader(stream);
                var sql = reader.ReadToEnd();
                if (string.IsNullOrWhiteSpace(sql))
                    continue;
                scripts.Add((res, sql));
            }
        }

        if (scripts.Count == 0)
            return;

        var openedHere = false;
        try
        {
            if (_connection.State != ConnectionState.Open)
            {
                var originalConnStr = _connection.ConnectionString;

                try
                {
                    _connection.Open();
                    openedHere = true;
                }
                catch
                {
                    // Se falhar ao abrir, tenta criar o banco e reabrir
                    if (TryCreateDatabaseIfNotExists(originalConnStr))
                    {
                        _connection.Open();
                        openedHere = true;
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            foreach (var (name, sql) in scripts)
            {
                using (var tran = _connection.BeginTransaction())
                {
                    _connection.Execute(sql, transaction: tran);
                    tran.Commit();
                }
            }
        }
        finally
        {
            if (openedHere && _connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }

    private bool TryCreateDatabaseIfNotExists(string originalConnStr)
    {
        try
        {
            var connType = _connection.GetType();
            //var originalConnStr = _connection.ConnectionString;
            var builder = new DbConnectionStringBuilder { ConnectionString = originalConnStr };

            // tenta obter nome do banco
            string? dbName = null;
            if (builder.TryGetValue("Initial Catalog", out var v) || builder.TryGetValue("Database", out v))
                dbName = v?.ToString();

            if (string.IsNullOrEmpty(dbName))
                return false;

            var providerId = connType.FullName ?? connType.Name;
            var masterBuilder = new DbConnectionStringBuilder { ConnectionString = originalConnStr };

            if (providerId.Contains("SqlClient") || providerId.Contains("SqlConnection"))
            {
                masterBuilder["Initial Catalog"] = "master";
                using var adminConn = (DbConnection?)Activator.CreateInstance(connType, masterBuilder.ConnectionString);
                if (adminConn == null) return false;
                adminConn.Open();
                using var cmd = adminConn.CreateCommand();
                cmd.CommandText = $"IF DB_ID(N'{dbName.Replace("'", "''")}') IS NULL CREATE DATABASE [{dbName}]";
                cmd.ExecuteNonQuery();
                return true;
            }

            if (providerId.Contains("Npgsql"))
            {
                masterBuilder["Database"] = "postgres";
                using var adminConn = (DbConnection?)Activator.CreateInstance(connType, masterBuilder.ConnectionString);
                if (adminConn == null) return false;
                adminConn.Open();
                using var cmd = adminConn.CreateCommand();
                cmd.CommandText = $"SELECT 1 FROM pg_database WHERE datname = '{dbName.Replace("'", "''")}'";
                var exists = cmd.ExecuteScalar();
                if (exists == null)
                {
                    cmd.CommandText = $"CREATE DATABASE \"{dbName.Replace("\"", "\"\"")}\"";
                    cmd.ExecuteNonQuery();
                }
                return true;
            }

            if (providerId.Contains("MySql") || providerId.Contains("MySqlConnector"))
            {
                // remove Database para conectar ao servidor
                if (masterBuilder.ContainsKey("Database")) masterBuilder.Remove("Database");
                if (masterBuilder.ContainsKey("Initial Catalog")) masterBuilder.Remove("Initial Catalog");
                using var adminConn = (DbConnection?)Activator.CreateInstance(connType, masterBuilder.ConnectionString);
                if (adminConn == null) return false;
                adminConn.Open();
                using var cmd = adminConn.CreateCommand();
                cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{dbName.Replace("`", "")}`";
                cmd.ExecuteNonQuery();
                return true;
            }

            // SQLite normalmente cria arquivo automaticamente; outros provedores não suportados aqui
        }
        catch
        {
            // ignorar e retornar false para não mascarar exceções inesperadas
        }

        return false;
    }
}
