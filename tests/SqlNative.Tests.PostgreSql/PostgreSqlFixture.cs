using System.Data.Common;
using Npgsql;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.PostgreSql;

/// <summary>
/// The fixture of the PostgreSQL test project. It connects to the PostgreSQL container
/// started by the initializer console application.
/// </summary>
public sealed class PostgreSqlFixture : DatabaseFixtureBase
{
    public override DatabaseEngine Engine => DatabaseEngine.PostgreSql;

    protected override DbConnection CreateConnection()
        => new NpgsqlConnection(ConnectionString);
}
