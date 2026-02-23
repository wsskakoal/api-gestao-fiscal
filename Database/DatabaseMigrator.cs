using System.Data;
using Dapper;

public class DatabaseMigrator
{
    private readonly IDbConnection _connection;

    public DatabaseMigrator(IDbConnection connection)
    {
        _connection = connection;
    }

    public void Migrate()
    {
        // Run all scripts found in Database/Scripts in alphabetical order
        var basePath = AppContext.BaseDirectory;
        var assemblyPath = System.IO.Path.GetDirectoryName(typeof(Program).Assembly.Location)!;
        var projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(assemblyPath, "..", "..", "..", ".."));
        var scriptsPath = System.IO.Path.Combine(projectRoot, "Database", "Scripts");

        if (!System.IO.Directory.Exists(scriptsPath))
            return;

        var files = System.IO.Directory.GetFiles(scriptsPath, "*.sql")
            .OrderBy(f => f, StringComparer.Ordinal)
            .ToList();

        var openedHere = false;
        try
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
                openedHere = true;
            }

            foreach (var file in files)
            {
                var sql = System.IO.File.ReadAllText(file);
                if (string.IsNullOrWhiteSpace(sql))
                    continue;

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
}
