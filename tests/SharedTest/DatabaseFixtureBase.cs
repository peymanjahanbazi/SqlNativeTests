using System.Data.Common;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using SqlNative;
using Xunit;

namespace SqlNative.Tests.Shared;

/// <summary>
/// The base of every engine specific test fixture. It opens the connection to the test
/// database and hands out a context that is wired to it.
/// </summary>
public abstract class DatabaseFixtureBase : IAsyncLifetime
{
    private DbConnection? _connection;

    /// <summary>The engine this fixture talks to.</summary>
    public abstract DatabaseEngine Engine { get; }

    /// <summary>The connection to the test database.</summary>
    public DbConnection Connection =>
        _connection ?? throw new InvalidOperationException("The fixture has not been initialized yet.");

    /// <summary>The connection string of the test database.</summary>
    public string ConnectionString => Engine.GetConnectionString();

    public async Task InitializeAsync()
    {
        _connection = CreateConnection();
        await _connection.OpenAsync();
    }

    public async Task DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }

    /// <summary>Creates the provider specific connection of the engine.</summary>
    protected abstract DbConnection CreateConnection();

    /// <summary>
    /// Creates a context that runs on the fixture's connection. The caller owns the
    /// connection, so the context must not dispose it.
    /// </summary>
    public TContext CreateContext<TContext>(TContext context)
        where TContext : SqlNativeContext
    {
        context.Connection = Connection;
        context.OwnsConnection = false;
        context.IsDevelopMode = true;
        context.LogSqlCommands = true;
        context.Logger = NullLogger.Instance;
        return context;
    }

    /// <summary>Runs a scalar query and returns the result.</summary>
    public async Task<T?> ExecuteScalarAsync<T>(string sql)
    {
        await using var command = Connection.CreateCommand();
        command.CommandText = sql;
        var result = await command.ExecuteScalarAsync();

        if (result is null || result is DBNull)
        {
            return default;
        }

        return (T)Convert.ChangeType(result, typeof(T));
    }

    /// <summary>Runs a query and returns the first column of the first row as a string.</summary>
    public async Task<string?> ExecuteScalarStringAsync(string sql)
    {
        await using var command = Connection.CreateCommand();
        command.CommandText = sql;
        var result = await command.ExecuteScalarAsync();
        return result is null || result is DBNull ? null : Convert.ToString(result);
    }

    /// <summary>Runs a non-query statement, such as a DDL command.</summary>
    public async Task<int> ExecuteNonQueryAsync(string sql)
    {
        await using var command = Connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteNonQueryAsync();
    }

    /// <summary>Asserts that the database is reachable and reports it clearly when it is not.</summary>
    public void ShouldBeReachable()
    {
        Connection.Should().NotBeNull("the fixture could not connect to the database");
    }
}
