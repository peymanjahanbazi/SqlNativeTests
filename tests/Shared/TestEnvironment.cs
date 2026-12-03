namespace SqlNative.Tests.Shared;

/// <summary>
/// Every fixed name the test solution uses: docker container names, host ports, database
/// names, schema names and passwords. Both the initializer console app and the four test
/// projects read them from here, so nothing is duplicated and nothing drifts.
/// </summary>
public static class TestEnvironment
{
    // ---------------------------------------------------------------- shared

    /// <summary>The database every engine is seeded into.</summary>
    public const string DatabaseName = "sqlnative_test";

    /// <summary>The password used for every user on every engine.</summary>
    public const string Password = "SqlNative#2024";

    /// <summary>The MySQL user.</summary>
    public const string MySqlUser = "root";

    /// <summary>The PostgreSQL user.</summary>
    public const string PostgreSqlUser = "postgres";

    /// <summary>The SQL Server user.</summary>
    public const string MsSqlUser = "sa";

    /// <summary>The Oracle user.</summary>
    public const string OracleUser = "sqlnative";

    /// <summary>The Oracle PDB the tables live in.</summary>
    public const string OracleService = "FREEPDB1";

    /// <summary>
    /// The second schema, used by the engines that support schemas (PostgreSQL and SQL Server).
    /// The same table structure is created in it as in the default schema.
    /// </summary>
    public const string LibrarySchema = "library";

    // ---------------------------------------------------------------- docker

    /// <summary>Name of the MySQL container.</summary>
    public const string MySqlContainer = "sqlnative-mysql";

    /// <summary>Host port the MySQL container publishes.</summary>
    public const int MySqlPort = 3307;

    /// <summary>MySQL image used by the initializer.</summary>
    public const string MySqlImage = "mysql:8.4";

    /// <summary>Name of the SQL Server container.</summary>
    public const string MsSqlContainer = "sqlnative-mssql";

    /// <summary>Host port the SQL Server container publishes.</summary>
    public const int MsSqlPort = 1434;

    /// <summary>SQL Server image used by the initializer.</summary>
    public const string MsSqlImage = "mcr.microsoft.com/mssql/server:2025-latest";

    /// <summary>Name of the PostgreSQL container.</summary>
    public const string PostgreSqlContainer = "sqlnative-postgres";

    /// <summary>Host port the PostgreSQL container publishes.</summary>
    public const int PostgreSqlPort = 5433;

    /// <summary>PostgreSQL image used by the initializer.</summary>
    public const string PostgreSqlImage = "postgres:16-alpine";

    /// <summary>Name of the Oracle container.</summary>
    public const string OracleContainer = "sqlnative-oracle";

    /// <summary>Host port the Oracle container publishes.</summary>
    public const int OraclePort = 1522;

    /// <summary>Oracle image used by the initializer.</summary>
    public const string OracleImage = "gvenzl/oracle-free:23";

    // ---------------------------------------------------------------- helpers

    /// <summary>The docker container name for an engine.</summary>
    public static string GetContainerName(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => MySqlContainer,
        DatabaseEngine.MsSql => MsSqlContainer,
        DatabaseEngine.PostgreSql => PostgreSqlContainer,
        DatabaseEngine.Oracle => OracleContainer,
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>The published host port for an engine.</summary>
    public static int GetPort(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => MySqlPort,
        DatabaseEngine.MsSql => MsSqlPort,
        DatabaseEngine.PostgreSql => PostgreSqlPort,
        DatabaseEngine.Oracle => OraclePort,
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>The docker image for an engine.</summary>
    public static string GetImage(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => MySqlImage,
        DatabaseEngine.MsSql => MsSqlImage,
        DatabaseEngine.PostgreSql => PostgreSqlImage,
        DatabaseEngine.Oracle => OracleImage,
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>The docker environment variables needed to start the container of an engine.</summary>
    public static IReadOnlyDictionary<string, string> GetDockerEnvironment(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => new Dictionary<string, string>
        {
            ["MYSQL_ROOT_PASSWORD"] = Password,
            // The test database is created by the initializer, not by the container.
        },
        DatabaseEngine.MsSql => new Dictionary<string, string>
        {
            ["ACCEPT_EULA"] = "Y",
            ["MSSQL_SA_PASSWORD"] = Password,
            ["MSSQL_PID"] = "Developer",
        },
        DatabaseEngine.PostgreSql => new Dictionary<string, string>
        {
            ["POSTGRES_PASSWORD"] = Password,
            // The test database is created by the initializer, not by the container, so
            // the container starts with only the default "postgres" database.
        },
        DatabaseEngine.Oracle => new Dictionary<string, string>
        {
            ["ORACLE_PASSWORD"] = Password,
            // The image creates an application user when both variables are given.
            ["APP_USER"] = "sqlnative",
            ["APP_USER_PASSWORD"] = Password,
        },
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>
    /// The connection string for an engine. This is the single place the connection string is
    /// built, so the initializer and the test projects always agree on it.
    /// </summary>
    public static string GetConnectionString(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql =>
            $"Server=localhost;Port={MySqlPort};Database={DatabaseName};User ID={MySqlUser};Password={Password};Allow User Variables=True;",

        DatabaseEngine.MsSql =>
            $"Server=localhost,{MsSqlPort};Database={DatabaseName};User ID={MsSqlUser};Password={Password};" +
            "TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;",

        DatabaseEngine.PostgreSql =>
            $"Host=localhost;Port={PostgreSqlPort};Database={DatabaseName};Username={PostgreSqlUser};Password={Password};Timeout=30;",

        DatabaseEngine.Oracle =>
            $"User Id={OracleUser};Password={Password};Data Source=localhost:{OraclePort}/{OracleService};",

        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>
    /// The connection string used to reach the server <em>without</em> selecting a database,
    /// which is what the initializer needs to (re-)create the database itself.
    /// </summary>
    public static string GetServerConnectionString(this DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql =>
            $"Server=localhost;Port={MySqlPort};User ID={MySqlUser};Password={Password};Allow User Variables=True;",

        DatabaseEngine.MsSql =>
            $"Server=localhost,{MsSqlPort};User ID={MsSqlUser};Password={Password};" +
            "TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;",

        DatabaseEngine.PostgreSql =>
            $"Host=localhost;Port={PostgreSqlPort};Database=postgres;Username={PostgreSqlUser};Password={Password};Timeout=30;",

        DatabaseEngine.Oracle =>
            $"User Id={OracleUser};Password={Password};Data Source=localhost:{OraclePort}/{OracleService};",

        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>
    /// The connection string to the PostgreSQL maintenance database. PostgreSQL refuses to
    /// drop a database from a session that has it open, so the drop runs from here.
    /// </summary>
    public static string GetPostgresMaintenanceConnectionString()
        => $"Host=localhost;Port={PostgreSqlPort};Database=postgres;Username={PostgreSqlUser};Password={Password};Timeout=30;";

    /// <summary>
    /// The name of the generated model namespace for an engine. The initializer writes the
    /// generated code into this namespace, and the test projects import it.
    /// </summary>
    public static string GetModelNamespace(this DatabaseEngine engine)
        => $"SqlNative.Tests.{engine.ToModelFolderName()}.Models";

    /// <summary>The name of the generated context class for an engine.</summary>
    public static string GetContextName(this DatabaseEngine engine)
        => $"{engine.ToModelFolderName()}LibraryContext";

    /// <summary>The folder the generated models of an engine are written to, relative to the repository root.</summary>
    public static string GetModelOutputFolder(this DatabaseEngine engine)
        => $"tests/SqlNative.Tests.{engine.ToModelFolderName()}/Models";
}