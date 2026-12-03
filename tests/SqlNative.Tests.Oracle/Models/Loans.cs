using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models
{
    public partial class Loans : OracleTableStructure
    {
        public override string TableName { get; } = "LOANS";
        public override string QuotedTableName { get; } = "SQLNATIVE.\"LOANS\"";
        public override string Schema { get; } = "SQLNATIVE";
        public TableColumn LoanId { get; private set; }
        public TableColumn BookId { get; private set; }
        public TableColumn MemberId { get; private set; }
        public TableColumn LoanDate { get; private set; }
        public TableColumn DueDate { get; private set; }
        public TableColumn ReturnDate { get; private set; }
        public TableColumn FineAmount { get; private set; }
        public TableColumn MaxDuration { get; private set; }
        public TableColumn ReminderTime { get; private set; }
        public Loans()
        {
            LoanId = new OracleColumn("LOAN_ID", false, "NUMBER", typeof(decimal), 0, this);
            BookId = new OracleColumn("BOOK_ID", false, "NUMBER", typeof(decimal), 0, this);
            MemberId = new OracleColumn("MEMBER_ID", false, "NUMBER", typeof(decimal), 0, this);
            LoanDate = new OracleColumn("LOAN_DATE", false, "DATE", typeof(DateTime), 0, this);
            DueDate = new OracleColumn("DUE_DATE", false, "DATE", typeof(DateTime), 0, this);
            ReturnDate = new OracleColumn("RETURN_DATE", false, "DATE", typeof(DateTime), 0, this);
            FineAmount = new OracleColumn("Fine Amount", true, "NUMBER", typeof(decimal), 0, this);
            MaxDuration = new OracleColumn("MAX_DURATION", false, "INTERVAL DAY(2) TO SECOND(6)", typeof(string), 0, this);
            ReminderTime = new OracleColumn("ReminderTime", true, "INTERVAL DAY(2) TO SECOND(6)", typeof(string), 0, this);
        }
    }

    public partial class LoansRow : TableRow
    {
        public decimal LoanId { get; set; }
        public decimal? BookId { get; set; }
        public decimal? MemberId { get; set; }
        public DateTime? LoanDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public string? MaxDuration { get; set; } = null!;
        public string? ReminderTime { get; set; } = null!;

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "LOAN_ID"),
            SafeGetOrdinal(reader, "BOOK_ID"),
            SafeGetOrdinal(reader, "MEMBER_ID"),
            SafeGetOrdinal(reader, "LOAN_DATE"),
            SafeGetOrdinal(reader, "DUE_DATE"),
            SafeGetOrdinal(reader, "RETURN_DATE"),
            SafeGetOrdinal(reader, "Fine Amount"),
            SafeGetOrdinal(reader, "MAX_DURATION"),
            SafeGetOrdinal(reader, "ReminderTime")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) LoanId = Convert.ToDecimal(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToDecimal(reader.GetValue(orders[1]));
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) MemberId = Convert.ToDecimal(reader.GetValue(orders[2]));
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) LoanDate = Convert.ToDateTime(reader.GetValue(orders[3]));
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) DueDate = Convert.ToDateTime(reader.GetValue(orders[4]));
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) ReturnDate = Convert.ToDateTime(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) FineAmount = Convert.ToDecimal(reader.GetValue(orders[6]));
            if (orders[7] != -1 && !reader.IsDBNull(orders[7])) MaxDuration = reader.GetString(orders[7]);
            if (orders[8] != -1 && !reader.IsDBNull(orders[8])) ReminderTime = reader.GetString(orders[8]);
        }
    }

    public partial class LoansRepository : TableRepositoryOracle<LoansRow, Loans>
    {
        private readonly OracleLibraryContext ctx;

        public LoansRepository(OracleLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<LoansRow> rows, CancellationToken ct = default)
        {
            if (rows == null || rows.Count == 0)
            {
                return Task.FromResult(0);
            }

            var keys = new List<string>();
            foreach (var item in rows)
            {
                keys.Add(ToLiteral(item.LoanId));
            }

            return Context.BuildQuery<Loans>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", keys) + ")")
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<LoansRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                    placeholders.Add(ToLiteral(item.LoanId));
                }
                if (item.BookId == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.BookId));
                }
                if (item.MemberId == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.MemberId));
                }
                if (item.LoanDate == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.LoanDate));
                }
                if (item.DueDate == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.DueDate));
                }
                if (item.ReturnDate == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.ReturnDate));
                }
                if (item.FineAmount == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.FineAmount));
                }
                if (item.MaxDuration == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p7 = ":p" + index++;
                    parameters[p7] = item.MaxDuration;
                    placeholders.Add(p7);
                }
                if (item.ReminderTime == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p8 = ":p" + index++;
                    parameters[p8] = item.ReminderTime;
                    placeholders.Add(p8);
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            var affected = await Context.BuildQuery<Loans>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}" : $"{e.LoanId}, {e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}")})")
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
                    reloadParts.Add(ToLiteral(item.LoanId));
                }

                var loaded = await Context.BuildQuery<Loans>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", reloadParts) + ")")
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<LoansRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<decimal, LoansRow>(rows.Count);
                foreach (var src in loaded)
                {
                    byKey[src.LoanId] = src;
                }

                foreach (var item in rows)
                {
                    if (byKey.TryGetValue(item.LoanId, out var source))
                    {
                item.LoanId = source.LoanId;
                item.BookId = source.BookId;
                item.MemberId = source.MemberId;
                item.LoanDate = source.LoanDate;
                item.DueDate = source.DueDate;
                item.ReturnDate = source.ReturnDate;
                item.FineAmount = source.FineAmount;
                item.MaxDuration = source.MaxDuration;
                item.ReminderTime = source.ReminderTime;
                    }
                }
            }

            return affected;
        }

        public override async Task<int> UpdateAsync(List<LoansRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

                parts.Add(ToLiteral(item.LoanId));
                if (item.BookId == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.BookId));
                }
                if (item.MemberId == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.MemberId));
                }
                if (item.LoanDate == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.LoanDate));
                }
                if (item.DueDate == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.DueDate));
                }
                if (item.ReturnDate == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.ReturnDate));
                }
                if (item.FineAmount == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.FineAmount));
                }
                if (item.MaxDuration == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p7 = ":p" + index++;
                    parameters[p7] = item.MaxDuration;
                    parts.Add(p7);
                }
                if (item.ReminderTime == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p8 = ":p" + index++;
                    parameters[p8] = item.ReminderTime;
                    parts.Add(p8);
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "LOAN_ID");
                    named.Add(parts[1] + " AS " + "BOOK_ID");
                    named.Add(parts[2] + " AS " + "MEMBER_ID");
                    named.Add(parts[3] + " AS " + "LOAN_DATE");
                    named.Add(parts[4] + " AS " + "DUE_DATE");
                    named.Add(parts[5] + " AS " + "RETURN_DATE");
                    named.Add(parts[6] + " AS " + "\"Fine Amount\"");
                    named.Add(parts[7] + " AS " + "MAX_DURATION");
                    named.Add(parts[8] + " AS " + "\"ReminderTime\"");
                    selects.Add("SELECT " + string.Join(", ", named) + " FROM dual");
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts) + " FROM dual");
                }
            }

            var sourceRows = string.Join(" UNION ALL ", selects);

            var affected = await Context.BuildQuery<Loans>((q, e) => q
                .Append($"MERGE INTO {e}")
                .Append($"USING (" + sourceRows + ") t2")
                .Append($"ON ({e.LoanId} = t2.LOAN_ID)")
                .Append("WHEN MATCHED THEN")
                .Append($"UPDATE SET {e.BookId} = t2.BOOK_ID, {e.MemberId} = t2.MEMBER_ID, {e.LoanDate} = t2.LOAN_DATE, {e.DueDate} = t2.DUE_DATE, {e.ReturnDate} = t2.RETURN_DATE, {e.FineAmount} = t2.\"Fine Amount\", {e.MaxDuration} = t2.MAX_DURATION, {e.ReminderTime} = t2.\"ReminderTime\"")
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
                    reloadParts.Add(ToLiteral(item.LoanId));
            }

            var loaded = await Context.BuildQuery<Loans>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<LoansRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<decimal, LoansRow>(rows.Count);
            foreach (var src in loaded)
            {
                byKey[src.LoanId] = src;
            }

            foreach (var item in rows)
            {
                if (byKey.TryGetValue(item.LoanId, out var source))
                {
                item.LoanId = source.LoanId;
                item.BookId = source.BookId;
                item.MemberId = source.MemberId;
                item.LoanDate = source.LoanDate;
                item.DueDate = source.DueDate;
                item.ReturnDate = source.ReturnDate;
                item.FineAmount = source.FineAmount;
                item.MaxDuration = source.MaxDuration;
                item.ReminderTime = source.ReminderTime;
                }
            }

            return affected;
        }

        protected override bool IsPrimaryKeySet(LoansRow item)
        {
            return item.LoanId != default;
        }
    }
}
