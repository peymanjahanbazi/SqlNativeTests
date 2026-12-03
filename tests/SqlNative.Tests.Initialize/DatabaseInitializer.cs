using System.Data.Common;
using MySqlConnector;
using Npgsql;
using Oracle.ManagedDataAccess.Client;
using Microsoft.Data.SqlClient;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Initialize;

/// <summary>
/// Creates (or re-creates) the test database of an engine, applies the DDL script and
/// inserts the seed data.
/// </summary>
public sealed class DatabaseInitializer
{
    private readonly Action<string> _log;

    public DatabaseInitializer(Action<string> log) => _log = log;

    /// <summary>
    /// Drops the database if it exists, creates it again, runs the structure script and
    /// then the seed script.
    /// </summary>
    public async Task InitializeAsync(DatabaseEngine engine)
    {
        _log($"  dropping and recreating the database '{TestEnvironment.DatabaseName}'...");
        await RecreateDatabaseAsync(engine);

        _log("  applying the structure script...");
        await ExecuteScriptAsync(engine, engine.ToSqlFileName());

        _log("  inserting the seed data...");
        await ExecuteScriptAsync(engine, GetSeedFileName(engine));
    }

    /// <summary>Runs a script from the shared <c>Sql</c> folder against the test database.</summary>
    public async Task ExecuteScriptAsync(DatabaseEngine engine, string fileName)
    {
        var statements = SqlScriptLoader.LoadStatements(fileName);

        await using var connection = CreateConnection(engine, TestEnvironment.GetConnectionString(engine));
        await connection.OpenAsync();

        foreach (var statement in statements)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = statement;
            command.CommandTimeout = 120;

            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (DbException ex)
            {
                throw new InvalidOperationException(
                    $"The statement failed on {engine}: {ex.Message}{Environment.NewLine}" +
                    $"--- statement ---{Environment.NewLine}{statement}",
                    ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"The statement failed on {engine}: {ex.Message}{Environment.NewLine}" +
                    $"--- statement ---{Environment.NewLine}{statement}",
                    ex);
            }
        }
    }

    /// <summary>Drops the database of an engine and creates it again.</summary>
    public async Task RecreateDatabaseAsync(DatabaseEngine engine)
    {
        await using var connection = CreateConnection(engine, TestEnvironment.GetServerConnectionString(engine));
        await connection.OpenAsync();

        switch (engine)
        {
            case DatabaseEngine.MySql:
                await ExecuteAsync(connection, $"DROP DATABASE IF EXISTS `{TestEnvironment.DatabaseName}`;");
                await ExecuteAsync(connection, $"CREATE DATABASE `{TestEnvironment.DatabaseName}` CHARACTER SET utf8mb4;");
                break;

            case DatabaseEngine.PostgreSql:
                {
                    // The database is dropped from the maintenance database, because PostgreSQL
                    // refuses to drop a database that is open in the current session.
                    await using var maintenance = CreateConnection(engine, TestEnvironment.GetPostgresMaintenanceConnectionString());
                    await maintenance.OpenAsync();

                    await ExecuteAsync(maintenance,
                        $"SELECT pg_terminate_backend(pid) FROM pg_stat_activity " +
                        $"WHERE datname = '{TestEnvironment.DatabaseName}' AND pid <> pg_backend_pid();");

                    await ExecuteAsync(maintenance, $"DROP DATABASE IF EXISTS \"{TestEnvironment.DatabaseName}\";");
                    await ExecuteAsync(maintenance, $"CREATE DATABASE \"{TestEnvironment.DatabaseName}\";");
                    break;
                }

            case DatabaseEngine.MsSql:
                await ExecuteAsync(connection,
                    $"IF DB_ID('{TestEnvironment.DatabaseName}') IS NOT NULL " +
                    $"BEGIN ALTER DATABASE [{TestEnvironment.DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                    $"DROP DATABASE [{TestEnvironment.DatabaseName}]; END");
                await ExecuteAsync(connection, $"CREATE DATABASE [{TestEnvironment.DatabaseName}];");
                break;

            case DatabaseEngine.Oracle:
                // Oracle has no "CREATE DATABASE". The schema is the user, so the tables of
                // the previous run are dropped instead.
                await DropOracleObjectsAsync(connection);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine.");
        }
    }

    /// <summary>Creates the provider specific connection for an engine.</summary>
    public static DbConnection CreateConnection(DatabaseEngine engine, string connectionString) => engine switch
    {
        DatabaseEngine.MySql => new MySqlConnection(connectionString),
        DatabaseEngine.MsSql => new SqlConnection(connectionString),
        DatabaseEngine.PostgreSql => new NpgsqlConnection(connectionString),
        DatabaseEngine.Oracle => new OracleConnection(connectionString),
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    /// <summary>Opens a connection to the test database of an engine.</summary>
    public static async Task<DbConnection> OpenAsync(DatabaseEngine engine)
    {
        var connection = CreateConnection(engine, TestEnvironment.GetConnectionString(engine));
        await connection.OpenAsync();
        return connection;
    }

    private static string GetSeedFileName(DatabaseEngine engine) => engine switch
    {
        DatabaseEngine.MySql => "seed.mysql.sql",
        DatabaseEngine.MsSql => "seed.mssql.sql",
        DatabaseEngine.PostgreSql => "seed.postgresql.sql",
        DatabaseEngine.Oracle => "seed.oracle.sql",
        _ => throw new ArgumentOutOfRangeException(nameof(engine), engine, "Unknown database engine."),
    };

    private static async Task ExecuteAsync(DbConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 120;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task DropOracleObjectsAsync(DbConnection connection)
    {
        var dropStatements = new[]
        {
            // The triggers and the sequences go first: a trigger belongs to its table,
            // and the sequence is used by the trigger.
            "DROP TRIGGER loans_loan_id_trg",
            "DROP TRIGGER members_member_id_trg",
            "DROP TRIGGER books_book_id_trg",
            "DROP SEQUENCE loans_loan_id_seq",
            "DROP SEQUENCE members_member_id_seq",
            "DROP SEQUENCE books_book_id_seq",
            "DROP VIEW vw_book_rating_summary",
            "DROP TABLE \"external reviews\" CASCADE CONSTRAINTS",
            "DROP TABLE review_ratings CASCADE CONSTRAINTS",
            "DROP TABLE reviews CASCADE CONSTRAINTS",
            "DROP TABLE loans CASCADE CONSTRAINTS",
            "DROP TABLE members CASCADE CONSTRAINTS",
            "DROP TABLE books CASCADE CONSTRAINTS",
        };

        foreach (var sql in dropStatements)
        {
            await using var command = connection.CreateCommand();

            // PL/SQL so a missing object does not abort the whole drop sequence.
            command.CommandText = $"BEGIN EXECUTE IMMEDIATE '{sql}'; EXCEPTION WHEN OTHERS THEN NULL; END;";
            await command.ExecuteNonQueryAsync();
        }
    }
}
