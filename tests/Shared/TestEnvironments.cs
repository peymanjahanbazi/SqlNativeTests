namespace SqlNative.Tests.Shared;

/// <summary>
/// The database engines the test solution knows about. The value is what the
/// <c>sqlnative-gen</c> tool expects on its <c>--engine</c> switch.
/// </summary>
public enum DatabaseEngine
{
    MySql,
    MsSql,
    PostgreSql,
    Oracle,
}

/// <summary>
/// The four engines the test suite covers, in the order the initializer offers them.
/// </summary>
public static class DatabaseEngines
{
    public static readonly IReadOnlyList<DatabaseEngine> All =
    [
        DatabaseEngine.MySql,
        DatabaseEngine.MsSql,
        DatabaseEngine.PostgreSql,
        DatabaseEngine.Oracle,
    ];

    /// <summary>Maps an engine to the token <c>sqlnative-gen --engine</c> understands.</summary>
    public static string ToGeneratorName(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => "mysql",
        DatabaseEngine.MsSql => "mssql",
        DatabaseEngine.PostgreSql => "postgresql",
        DatabaseEngine.Oracle => "oracle",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>Maps an engine to the ADO.NET provider used to talk to it.</summary>
    public static string ToProviderName(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => "MySqlConnector",
        DatabaseEngine.MsSql => "Microsoft.Data.SqlClient",
        DatabaseEngine.PostgreSql => "Npgsql",
        DatabaseEngine.Oracle => "Oracle.ManagedDataAccess.Core",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>Maps an engine to the folder its generated models are written to.</summary>
    public static string ToModelFolderName(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => "MySql",
        DatabaseEngine.MsSql => "MsSql",
        DatabaseEngine.PostgreSql => "PostgreSql",
        DatabaseEngine.Oracle => "Oracle",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>Maps an engine to the .sql file with its DDL variant.</summary>
    public static string ToSqlFileName(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => "structure.mysql.sql",
        DatabaseEngine.MsSql => "structure.mssql.sql",
        DatabaseEngine.PostgreSql => "structure.postgresql.sql",
        DatabaseEngine.Oracle => "structure.oracle.sql",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>Parses the user facing answer of the interactive engine question.</summary>
    public static bool TryParse(string? answer, out DatabaseEngine engine)
    {
        engine = DatabaseEngine.MySql;

        if (string.IsNullOrWhiteSpace(answer))
        {
            return false;
        }

        var normalized = answer.Trim().ToLowerInvariant();

        switch (normalized)
        {
            case "1" or "mysql" or "my":
                engine = DatabaseEngine.MySql;
                return true;
            case "2" or "mssql" or "sqlserver" or "sql server":
                engine = DatabaseEngine.MsSql;
                return true;
            case "3" or "postgresql" or "postgres" or "pg":
                engine = DatabaseEngine.PostgreSql;
                return true;
            case "4" or "oracle" or "ora":
                engine = DatabaseEngine.Oracle;
                return true;
            case "0" or "all":
                engine = DatabaseEngine.MySql;
                return true;
            default:
                return false;
        }
    }
}
