using System.Data.Common;
using Oracle.ManagedDataAccess.Client;
using SqlNative.Tests.Shared;

namespace SqlNative.Tests.Oracle;

/// <summary>
/// The fixture of the Oracle test project. It connects to the Oracle container started by
/// the initializer console application.
/// </summary>
public sealed class OracleFixture : DatabaseFixtureBase
{
    public override DatabaseEngine Engine => DatabaseEngine.Oracle;

    protected override DbConnection CreateConnection()
        => new OracleConnection(ConnectionString);
}
