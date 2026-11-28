using System.Data.Common;
using MySqlConnector;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.MySql;

/// <summary>
/// The fixture of the MySQL test project. It connects to the MySQL container started by
/// the initializer console application.
/// </summary>
public sealed class MySqlFixture : DatabaseFixtureBase
{
    public override DatabaseEngine Engine => DatabaseEngine.MySql;

    protected override DbConnection CreateConnection()
        => new MySqlConnection(ConnectionString);
}
