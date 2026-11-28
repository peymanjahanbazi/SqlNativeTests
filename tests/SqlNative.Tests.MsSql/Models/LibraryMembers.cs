using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models;

public partial class LibraryMembers : MsSqlTableStructure
{
    public override string TableName { get; } = "members";
    public override string QuotedTableName { get; } = "library.members";
    public override string Schema { get; } = "library";
    public TableColumn MemberId { get; private set; }
    public TableColumn FirstName { get; private set; }
    public TableColumn LastName { get; private set; }
    public TableColumn MembershipDate { get; private set; }
    public TableColumn Status { get; private set; }
    public TableColumn LoyaltyPoints { get; private set; }
    public TableColumn Preferences { get; private set; }
    public TableColumn LastLoginIp { get; private set; }
    public TableColumn HomeLocation { get; private set; }
    public LibraryMembers()
    {
        MemberId = new MsSqlColumn("member_id", false, "int", typeof(int), 10, this);
        FirstName = new MsSqlColumn("first_name", false, "varchar", typeof(string), 100, this);
        LastName = new MsSqlColumn("last_name", false, "varchar", typeof(string), 100, this);
        MembershipDate = new MsSqlColumn("membership_date", false, "date", typeof(DateTime), 0, this);
        Status = new MsSqlColumn("status", false, "varchar", typeof(string), 20, this);
        LoyaltyPoints = new MsSqlColumn("LoyaltyPoints", false, "bigint", typeof(long), 19, this);
        Preferences = new MsSqlColumn("preferences", false, "nvarchar", typeof(string), -1, this);
        LastLoginIp = new MsSqlColumn("last-login-ip", true, "nvarchar", typeof(string), 45, this);
        HomeLocation = new MsSqlColumn("Home Location", true, "nvarchar", typeof(string), -1, this);
    }
}

public partial class LibraryMembersRow : TableRow
{
    public int MemberId { get; set; }
    public string? FirstName { get; set; } = null!;
    public string? LastName { get; set; } = null!;
    public DateTime? MembershipDate { get; set; }
    public string? Status { get; set; } = null!;
    public long? LoyaltyPoints { get; set; }
    public string? Preferences { get; set; } = null!;
    public string? LastLoginIp { get; set; } = null!;
    public string? HomeLocation { get; set; } = null!;

    public override int[] GetOrders(DbDataReader reader) => new[]
    {
        SafeGetOrdinal(reader, "member_id"),
        SafeGetOrdinal(reader, "first_name"),
        SafeGetOrdinal(reader, "last_name"),
        SafeGetOrdinal(reader, "membership_date"),
        SafeGetOrdinal(reader, "status"),
        SafeGetOrdinal(reader, "LoyaltyPoints"),
        SafeGetOrdinal(reader, "preferences"),
        SafeGetOrdinal(reader, "last-login-ip"),
        SafeGetOrdinal(reader, "Home Location")
    };

    public override void SetFields(DbDataReader reader, int[] orders)
    {
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) MemberId = Convert.ToInt32(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) FirstName = reader.GetString(orders[1]);
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) LastName = reader.GetString(orders[2]);
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) MembershipDate = Convert.ToDateTime(reader.GetValue(orders[3]));
        if (orders[4] != -1 && !reader.IsDBNull(orders[4])) Status = reader.GetString(orders[4]);
        if (orders[5] != -1 && !reader.IsDBNull(orders[5])) LoyaltyPoints = Convert.ToInt64(reader.GetValue(orders[5]));
        if (orders[6] != -1 && !reader.IsDBNull(orders[6])) Preferences = reader.GetString(orders[6]);
        if (orders[7] != -1 && !reader.IsDBNull(orders[7])) LastLoginIp = reader.GetString(orders[7]);
        if (orders[8] != -1 && !reader.IsDBNull(orders[8])) HomeLocation = reader.GetString(orders[8]);
    }
}

public partial class LibraryMembersRepository : TableRepositoryMsSql<LibraryMembersRow, LibraryMembers>
{
    private readonly MsSqlContext ctx;

    public LibraryMembersRepository(MsSqlContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<LibraryMembersRow> rows, CancellationToken ct = default)
    {
        if (rows == null || rows.Count == 0)
        {
            return Task.FromResult(0);
        }

        var keys = new List<string>();
        var parameters = new Dictionary<string, object?>();
        var index = 1;
        foreach (var item in rows)
        {
            var p = "@p" + index++;
            parameters[p] = item.MemberId;
            keys.Add(p);
        }

        return Context.BuildQuery<LibraryMembers>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<LibraryMembersRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
    {
        if (rows == null || rows.Count == 0)
        {
            return 0;
        }

        var skipPrimaryKey = options == OperationOptions.SkipPrimaryKey || options == OperationOptions.LoadAndSkip;
        var loadRecord = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;

        var parameters = new Dictionary<string, object?>();
        var parameterTypes = new Dictionary<string, Type>();
        var tuples = new List<string>();
        var index = 1;

        foreach (var item in rows)
        {
            var placeholders = new List<string>();

            if (!skipPrimaryKey)
            {
                var p0 = "@p" + index++;
                parameters[p0] = item.MemberId;
                parameterTypes[p0] = typeof(int);
                placeholders.Add(p0);
            }
            var p1 = "@p" + index++;
            parameters[p1] = item.FirstName;
            parameterTypes[p1] = typeof(string);
            placeholders.Add(p1);
            var p2 = "@p" + index++;
            parameters[p2] = item.LastName;
            parameterTypes[p2] = typeof(string);
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.MembershipDate;
            parameterTypes[p3] = typeof(DateTime);
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.Status;
            parameterTypes[p4] = typeof(string);
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.LoyaltyPoints;
            parameterTypes[p5] = typeof(long);
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.Preferences;
            parameterTypes[p6] = typeof(string);
            placeholders.Add(p6);
            var p7 = "@p" + index++;
            parameters[p7] = item.LastLoginIp;
            parameterTypes[p7] = typeof(string);
            placeholders.Add(p7);
            var p8 = "@p" + index++;
            parameters[p8] = item.HomeLocation;
            parameterTypes[p8] = typeof(string);
            placeholders.Add(p8);

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        if (loadRecord)
        {
            var loaded = await Context.BuildQuery<LibraryMembers>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}" : $"{e.MemberId}, {e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}")})")
                .Append("OUTPUT INSERTED.*")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                .AddParameterTypes(parameterTypes)
                ).ExecuteAsync<LibraryMembersRow>(ct).ConfigureAwait(false);

            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source = loaded[i];
                var row = rows[i];
                row.MemberId = source.MemberId;
                row.FirstName = source.FirstName;
                row.LastName = source.LastName;
                row.MembershipDate = source.MembershipDate;
                row.Status = source.Status;
                row.LoyaltyPoints = source.LoyaltyPoints;
                row.Preferences = source.Preferences;
                row.LastLoginIp = source.LastLoginIp;
                row.HomeLocation = source.HomeLocation;
            }

            return loaded.Count;
        }

        return await Context.BuildQuery<LibraryMembers>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}" : $"{e.MemberId}, {e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}")})")
            .Append("VALUES " + string.Join(", ", tuples))
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public override async Task<int> UpdateAsync(List<LibraryMembersRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
    {
        if (rows == null || rows.Count == 0)
        {
            return 0;
        }

        var reload = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;
        var parameters = new Dictionary<string, object?>();
        var parameterTypes = new Dictionary<string, Type>();
        var selects = new List<string>();
        var index = 1;

        for (var i = 0; i < rows.Count; i++)
        {
            var item = rows[i];
            var p0 = "@p" + index++;
            var p1 = "@p" + index++;
            var p2 = "@p" + index++;
            var p3 = "@p" + index++;
            var p4 = "@p" + index++;
            var p5 = "@p" + index++;
            var p6 = "@p" + index++;
            var p7 = "@p" + index++;
            var p8 = "@p" + index++;

            parameters[p0] = item.MemberId;
            parameterTypes[p0] = typeof(int);
            parameters[p1] = item.FirstName;
            parameterTypes[p1] = typeof(string);
            parameters[p2] = item.LastName;
            parameterTypes[p2] = typeof(string);
            parameters[p3] = item.MembershipDate;
            parameterTypes[p3] = typeof(DateTime);
            parameters[p4] = item.Status;
            parameterTypes[p4] = typeof(string);
            parameters[p5] = item.LoyaltyPoints;
            parameterTypes[p5] = typeof(long);
            parameters[p6] = item.Preferences;
            parameterTypes[p6] = typeof(string);
            parameters[p7] = item.LastLoginIp;
            parameterTypes[p7] = typeof(string);
            parameters[p8] = item.HomeLocation;
            parameterTypes[p8] = typeof(string);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int) AS member_id, CAST({p1} AS varchar) AS first_name, CAST({p2} AS varchar) AS last_name, CAST({p3} AS date) AS membership_date, CAST({p4} AS varchar) AS status, CAST({p5} AS bigint) AS LoyaltyPoints, CAST({p6} AS nvarchar) AS preferences, CAST({p7} AS nvarchar) AS [last-login-ip], CAST({p8} AS nvarchar) AS [Home Location]"
                : $"SELECT CAST({p0} AS int), CAST({p1} AS varchar), CAST({p2} AS varchar), CAST({p3} AS date), CAST({p4} AS varchar), CAST({p5} AS bigint), CAST({p6} AS nvarchar), CAST({p7} AS nvarchar), CAST({p8} AS nvarchar)");
        }

        var source = string.Join(" UNION ALL ", selects);

        // SQL Server does not support UPDATE ... JOIN. The statement is written as
        // UPDATE <alias> SET ... FROM <table> AS <alias> JOIN (<source>) AS t2 ON ...,
        // and the OUTPUT clause has to sit between SET and FROM.
        var query = Context.BuildQuery<LibraryMembers>((q, e) => q
            .Append($"UPDATE {e.Alias}")
            .Append($"SET {e.FirstName} = t2.first_name, {e.LastName} = t2.last_name, {e.MembershipDate} = t2.membership_date, {e.Status} = t2.status, {e.LoyaltyPoints} = t2.LoyaltyPoints, {e.Preferences} = t2.preferences, {e.LastLoginIp} = t2.[last-login-ip], {e.HomeLocation} = t2.[Home Location]")
            .AppendIf(reload, "OUTPUT INSERTED.*")
            .Append($"FROM {e}")
            .Append($"INNER JOIN ({source}) AS t2 ON {e.MemberId} = t2.member_id")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.ExecuteAsync<LibraryMembersRow>(ct).ConfigureAwait(false);
            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source2 = loaded[i];
                var item = rows[i];
            item.MemberId = source2.MemberId;
            item.FirstName = source2.FirstName;
            item.LastName = source2.LastName;
            item.MembershipDate = source2.MembershipDate;
            item.Status = source2.Status;
            item.LoyaltyPoints = source2.LoyaltyPoints;
            item.Preferences = source2.Preferences;
            item.LastLoginIp = source2.LastLoginIp;
            item.HomeLocation = source2.HomeLocation;
            }
            return loaded.Count;
        }

        return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    protected override bool IsPrimaryKeySet(LibraryMembersRow item)
    {
        return item.MemberId != default;
    }
}
