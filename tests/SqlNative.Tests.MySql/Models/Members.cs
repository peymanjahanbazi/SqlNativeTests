using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models;

public partial class Members : MySqlTableStructure
{
    public override string TableName { get; } = "members";
    public override string QuotedTableName { get; } = "members";
    public TableColumn MemberId { get; private set; }
    public TableColumn FirstName { get; private set; }
    public TableColumn LastName { get; private set; }
    public TableColumn MembershipDate { get; private set; }
    public TableColumn Status { get; private set; }
    public TableColumn LoyaltyPoints { get; private set; }
    public TableColumn Preferences { get; private set; }
    public TableColumn LastLoginIp { get; private set; }
    public TableColumn HomeLocation { get; private set; }
    public Members()
    {
        MemberId = new MySqlColumn("member_id", false, "int", typeof(int), 10, this);
        FirstName = new MySqlColumn("first_name", false, "varchar(100)", typeof(string), 100, this);
        LastName = new MySqlColumn("last_name", false, "varchar(100)", typeof(string), 100, this);
        MembershipDate = new MySqlColumn("membership_date", false, "date", typeof(DateTime), 0, this);
        Status = new MySqlColumn("status", false, "varchar(20)", typeof(string), 20, this);
        LoyaltyPoints = new MySqlColumn("LoyaltyPoints", false, "bigint", typeof(long), 19, this);
        Preferences = new MySqlColumn("preferences", false, "json", typeof(string), 0, this);
        LastLoginIp = new MySqlColumn("last-login-ip", true, "varchar(45)", typeof(string), 45, this);
        HomeLocation = new MySqlColumn("Home Location", true, "json", typeof(string), 0, this);
    }
}

public partial class MembersRow : TableRow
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

public partial class MembersRepository : TableRepositoryMySql<MembersRow, Members>
{
    private readonly MySqlContext ctx;

    public MembersRepository(MySqlContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<MembersRow> rows, CancellationToken ct = default)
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

        return Context.BuildQuery<Members>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<MembersRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
    {
        if (rows == null || rows.Count == 0)
        {
            return 0;
        }

        var skipPrimaryKey = options == OperationOptions.SkipPrimaryKey || options == OperationOptions.LoadAndSkip;
        var loadRecord = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;

        if (loadRecord)
        {
            foreach (var item in rows)
            {
                await Context.BuildQuery<Members>((q, e) => q
                    .Config(() => e.DisableAlias = true)
                    .Append($"INSERT INTO {e}")
                    .Append($"({(skipPrimaryKey ? $"{e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}" : $"{e.MemberId}, {e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}")})")
                    .Append($"{(skipPrimaryKey ? $"VALUES (@FirstName, @LastName, @MembershipDate, @Status, @LoyaltyPoints, @Preferences, @LastLoginIp, @HomeLocation)" : $"VALUES (@MemberId, @FirstName, @LastName, @MembershipDate, @Status, @LoyaltyPoints, @Preferences, @LastLoginIp, @HomeLocation)")}")
                    .AddParameters(new { MemberId = item.MemberId, FirstName = item.FirstName, LastName = item.LastName, MembershipDate = item.MembershipDate, Status = item.Status, LoyaltyPoints = item.LoyaltyPoints, Preferences = item.Preferences, LastLoginIp = item.LastLoginIp, HomeLocation = item.HomeLocation })
                    ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

                var loaded = await SelectAsync(t => $"{t.MemberId} = {(skipPrimaryKey ? "LAST_INSERT_ID()" : $"@MemberId")}", new { MemberId = item.MemberId }, ct).ConfigureAwait(false);
                if (loaded.Count > 0)
                {
                    var source = loaded[0];
            item.MemberId = source.MemberId;
            item.FirstName = source.FirstName;
            item.LastName = source.LastName;
            item.MembershipDate = source.MembershipDate;
            item.Status = source.Status;
            item.LoyaltyPoints = source.LoyaltyPoints;
            item.Preferences = source.Preferences;
            item.LastLoginIp = source.LastLoginIp;
            item.HomeLocation = source.HomeLocation;
                }
            }

            return rows.Count;
        }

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
                placeholders.Add(p0);
            }

            var p1 = "@p" + index++;
            parameters[p1] = item.FirstName;
            placeholders.Add(p1);
            var p2 = "@p" + index++;
            parameters[p2] = item.LastName;
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.MembershipDate;
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.Status;
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.LoyaltyPoints;
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.Preferences;
            placeholders.Add(p6);
            var p7 = "@p" + index++;
            parameters[p7] = item.LastLoginIp;
            placeholders.Add(p7);
            var p8 = "@p" + index++;
            parameters[p8] = item.HomeLocation;
            placeholders.Add(p8);

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        return await Context.BuildQuery<Members>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}" : $"{e.MemberId}, {e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}")})")
            .Append("VALUES " + string.Join(", ", tuples))
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public override async Task<int> UpdateAsync(List<MembersRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
    {
        if (rows == null || rows.Count == 0)
        {
            return 0;
        }

        var reload = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;
        var parameters = new Dictionary<string, object?>();
        var parameterTypes = new Dictionary<string, Type>();
        var tuples = new List<string>();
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

            if (i == 0)
                tuples.Add($"SELECT {p0} AS member_id, {p1} AS first_name, {p2} AS last_name, {p3} AS membership_date, {p4} AS status, {p5} AS LoyaltyPoints, {p6} AS preferences, {p7} AS `last-login-ip`, {p8} AS `Home Location`");
            else
                tuples.Add($"SELECT {p0}, {p1}, {p2}, {p3}, {p4}, {p5}, {p6}, {p7}, {p8}");
        }

        var valuesClause = string.Join(" UNION ALL ", tuples);

        var affected = await Context.BuildQuery<Members>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"UPDATE {e}")
            .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.MemberId} = t2.member_id")
            .Append($"SET {e.FirstName} = t2.first_name, {e.LastName} = t2.last_name, {e.MembershipDate} = t2.membership_date, {e.Status} = t2.status, {e.LoyaltyPoints} = t2.LoyaltyPoints, {e.Preferences} = t2.preferences, {e.LastLoginIp} = t2.`last-login-ip`, {e.HomeLocation} = t2.`Home Location`")
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

        if (reload)
        {
            var reloadParameters = new Dictionary<string, object?>();
            var reloadParts = new List<string>();
            var reloadIndex = 1;
            foreach (var item in rows)
            {
                var p = "@p" + reloadIndex++;
                reloadParameters[p] = item.MemberId;
                reloadParts.Add(p);
            }

            var loaded = await Context.BuildQuery<Members>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<MembersRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<int, MembersRow>(rows.Count);
            foreach (var src in loaded)
            {
                byKey[src.MemberId] = src;
            }

            foreach (var item in rows)
            {
                if (byKey.TryGetValue(item.MemberId, out var source))
                {
            item.MemberId = source.MemberId;
            item.FirstName = source.FirstName;
            item.LastName = source.LastName;
            item.MembershipDate = source.MembershipDate;
            item.Status = source.Status;
            item.LoyaltyPoints = source.LoyaltyPoints;
            item.Preferences = source.Preferences;
            item.LastLoginIp = source.LastLoginIp;
            item.HomeLocation = source.HomeLocation;
                }
            }
        }

        return affected;
    }

    protected override bool IsPrimaryKeySet(MembersRow item)
    {
        return item.MemberId != default;
    }
}
