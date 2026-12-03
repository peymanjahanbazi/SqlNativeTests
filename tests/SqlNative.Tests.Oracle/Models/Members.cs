using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models
{
    public partial class Members : OracleTableStructure
    {
        public override string TableName { get; } = "MEMBERS";
        public override string QuotedTableName { get; } = "SQLNATIVE.\"MEMBERS\"";
        public override string Schema { get; } = "SQLNATIVE";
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
            MemberId = new OracleColumn("MEMBER_ID", false, "NUMBER", typeof(decimal), 0, this);
            FirstName = new OracleColumn("FIRST_NAME", false, "VARCHAR2", typeof(string), 100, this);
            LastName = new OracleColumn("LAST_NAME", false, "VARCHAR2", typeof(string), 100, this);
            MembershipDate = new OracleColumn("MEMBERSHIP_DATE", false, "DATE", typeof(DateTime), 0, this);
            Status = new OracleColumn("STATUS", false, "VARCHAR2", typeof(string), 20, this);
            LoyaltyPoints = new OracleColumn("LoyaltyPoints", true, "NUMBER", typeof(decimal), 0, this);
            Preferences = new OracleColumn("PREFERENCES", false, "NCLOB", typeof(string), 0, this);
            LastLoginIp = new OracleColumn("last-login-ip", true, "VARCHAR2", typeof(string), 45, this);
            HomeLocation = new OracleColumn("Home Location", true, "VARCHAR2", typeof(string), 50, this);
        }
    }

    public partial class MembersRow : TableRow
    {
        public decimal MemberId { get; set; }
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!;
        public DateTime? MembershipDate { get; set; }
        public string? Status { get; set; } = null!;
        public decimal? LoyaltyPoints { get; set; }
        public string? Preferences { get; set; } = null!;
        public string? LastLoginIp { get; set; } = null!;
        public string? HomeLocation { get; set; } = null!;

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "MEMBER_ID"),
            SafeGetOrdinal(reader, "FIRST_NAME"),
            SafeGetOrdinal(reader, "LAST_NAME"),
            SafeGetOrdinal(reader, "MEMBERSHIP_DATE"),
            SafeGetOrdinal(reader, "STATUS"),
            SafeGetOrdinal(reader, "LoyaltyPoints"),
            SafeGetOrdinal(reader, "PREFERENCES"),
            SafeGetOrdinal(reader, "last-login-ip"),
            SafeGetOrdinal(reader, "Home Location")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) MemberId = Convert.ToDecimal(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) FirstName = reader.GetString(orders[1]);
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) LastName = reader.GetString(orders[2]);
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) MembershipDate = Convert.ToDateTime(reader.GetValue(orders[3]));
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) Status = reader.GetString(orders[4]);
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) LoyaltyPoints = Convert.ToDecimal(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) Preferences = reader.GetString(orders[6]);
            if (orders[7] != -1 && !reader.IsDBNull(orders[7])) LastLoginIp = reader.GetString(orders[7]);
            if (orders[8] != -1 && !reader.IsDBNull(orders[8])) HomeLocation = reader.GetString(orders[8]);
        }
    }

    public partial class MembersRepository : TableRepositoryOracle<MembersRow, Members>
    {
        private readonly OracleLibraryContext ctx;

        public MembersRepository(OracleLibraryContext ctx)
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
            foreach (var item in rows)
            {
                keys.Add(ToLiteral(item.MemberId));
            }

            return Context.BuildQuery<Members>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", keys) + ")")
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

            var parameters = new Dictionary<string, object?>();
            var tuples = new List<string>();
            var index = 1;

            foreach (var item in rows)
            {
                var placeholders = new List<string>();

                if (!skipPrimaryKey)
                {
                    placeholders.Add(ToLiteral(item.MemberId));
                }
                if (item.FirstName == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p1 = ":p" + index++;
                    parameters[p1] = item.FirstName;
                    placeholders.Add(p1);
                }
                if (item.LastName == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p2 = ":p" + index++;
                    parameters[p2] = item.LastName;
                    placeholders.Add(p2);
                }
                if (item.MembershipDate == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.MembershipDate));
                }
                if (item.Status == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p4 = ":p" + index++;
                    parameters[p4] = item.Status;
                    placeholders.Add(p4);
                }
                if (item.LoyaltyPoints == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.LoyaltyPoints));
                }
                if (item.Preferences == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p6 = ":p" + index++;
                    parameters[p6] = item.Preferences;
                    placeholders.Add(p6);
                }
                if (item.LastLoginIp == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p7 = ":p" + index++;
                    parameters[p7] = item.LastLoginIp;
                    placeholders.Add(p7);
                }
                if (item.HomeLocation == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p8 = ":p" + index++;
                    parameters[p8] = item.HomeLocation;
                    placeholders.Add(p8);
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            var affected = await Context.BuildQuery<Members>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}" : $"{e.MemberId}, {e.FirstName}, {e.LastName}, {e.MembershipDate}, {e.Status}, {e.LoyaltyPoints}, {e.Preferences}, {e.LastLoginIp}, {e.HomeLocation}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (loadRecord)
            {
                var reloadParameters = new Dictionary<string, object?>();
                var reloadParts = new List<string>();
                var reloadIndex = 1;
                foreach (var item in rows)
                {
                    reloadParts.Add(ToLiteral(item.MemberId));
                }

                var loaded = await Context.BuildQuery<Members>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", reloadParts) + ")")
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<MembersRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<decimal, MembersRow>(rows.Count);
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

        public override async Task<int> UpdateAsync(List<MembersRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
        {
            if (rows == null || rows.Count == 0)
            {
                return 0;
            }

            var reload = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;
            var parameters = new Dictionary<string, object?>();
            var selects = new List<string>();
            var index = 1;

            for (var i = 0; i < rows.Count; i++)
            {
                var item = rows[i];
                var parts = new List<string>();

                parts.Add(ToLiteral(item.MemberId));
                if (item.FirstName == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p1 = ":p" + index++;
                    parameters[p1] = item.FirstName;
                    parts.Add(p1);
                }
                if (item.LastName == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p2 = ":p" + index++;
                    parameters[p2] = item.LastName;
                    parts.Add(p2);
                }
                if (item.MembershipDate == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.MembershipDate));
                }
                if (item.Status == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p4 = ":p" + index++;
                    parameters[p4] = item.Status;
                    parts.Add(p4);
                }
                if (item.LoyaltyPoints == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.LoyaltyPoints));
                }
                if (item.Preferences == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p6 = ":p" + index++;
                    parameters[p6] = item.Preferences;
                    parts.Add(p6);
                }
                if (item.LastLoginIp == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p7 = ":p" + index++;
                    parameters[p7] = item.LastLoginIp;
                    parts.Add(p7);
                }
                if (item.HomeLocation == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p8 = ":p" + index++;
                    parameters[p8] = item.HomeLocation;
                    parts.Add(p8);
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "MEMBER_ID");
                    named.Add(parts[1] + " AS " + "FIRST_NAME");
                    named.Add(parts[2] + " AS " + "LAST_NAME");
                    named.Add(parts[3] + " AS " + "MEMBERSHIP_DATE");
                    named.Add(parts[4] + " AS " + "STATUS");
                    named.Add(parts[5] + " AS " + "\"LoyaltyPoints\"");
                    named.Add(parts[6] + " AS " + "PREFERENCES");
                    named.Add(parts[7] + " AS " + "\"last-login-ip\"");
                    named.Add(parts[8] + " AS " + "\"Home Location\"");
                    selects.Add("SELECT " + string.Join(", ", named) + " FROM dual");
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts) + " FROM dual");
                }
            }

            var sourceRows = string.Join(" UNION ALL ", selects);

            var affected = await Context.BuildQuery<Members>((q, e) => q
                .Append($"MERGE INTO {e}")
                .Append($"USING (" + sourceRows + ") t2")
                .Append($"ON ({e.MemberId} = t2.MEMBER_ID)")
                .Append("WHEN MATCHED THEN")
                .Append($"UPDATE SET {e.FirstName} = t2.FIRST_NAME, {e.LastName} = t2.LAST_NAME, {e.MembershipDate} = t2.MEMBERSHIP_DATE, {e.Status} = t2.STATUS, {e.LoyaltyPoints} = t2.\"LoyaltyPoints\", {e.Preferences} = t2.PREFERENCES, {e.LastLoginIp} = t2.\"last-login-ip\", {e.HomeLocation} = t2.\"Home Location\"")
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (!reload)
            {
                return affected;
            }

            var reloadParameters = new Dictionary<string, object?>();
            var reloadParts = new List<string>();
            foreach (var item in rows)
            {
                    reloadParts.Add(ToLiteral(item.MemberId));
            }

            var loaded = await Context.BuildQuery<Members>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.MemberId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<MembersRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<decimal, MembersRow>(rows.Count);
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

            return affected;
        }

        protected override bool IsPrimaryKeySet(MembersRow item)
        {
            return item.MemberId != default;
        }
    }
}
