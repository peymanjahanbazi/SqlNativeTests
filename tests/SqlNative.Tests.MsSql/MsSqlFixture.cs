using System.Data.Common;
using Microsoft.Data.SqlClient;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.MsSql;

/// <summary>
/// The fixture of the SQL Server test project. It connects to the SQL Server container
/// started by the initializer console application.
/// </summary>
public sealed class MsSqlFixture : DatabaseFixtureBase
{
    public override DatabaseEngine Engine => DatabaseEngine.MsSql;

    protected override DbConnection CreateConnection()
        => new SqlConnection(ConnectionString);
}
