using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models
{
    public partial class LibraryLoans : MsSqlTableStructure
    {
        public override string TableName { get; } = "loans";
        public override string QuotedTableName { get; } = "library.loans";
        public override string Schema { get; } = "library";
        public TableColumn LoanId { get; private set; }
        public TableColumn BookId { get; private set; }
        public TableColumn MemberId { get; private set; }
        public TableColumn LoanDate { get; private set; }
        public TableColumn DueDate { get; private set; }
        public TableColumn ReturnDate { get; private set; }
        public TableColumn FineAmount { get; private set; }
        public TableColumn MaxDuration { get; private set; }
        public TableColumn ReminderTime { get; private set; }
        public LibraryLoans()
        {
            LoanId = new MsSqlColumn("loan_id", false, "int", typeof(int), 10, this);
            BookId = new MsSqlColumn("book_id", false, "int", typeof(int), 10, this);
            MemberId = new MsSqlColumn("member_id", false, "int", typeof(int), 10, this);
            LoanDate = new MsSqlColumn("loan_date", false, "date", typeof(DateTime), 0, this);
            DueDate = new MsSqlColumn("due_date", false, "date", typeof(DateTime), 0, this);
            ReturnDate = new MsSqlColumn("return_date", false, "date", typeof(DateTime), 0, this);
            FineAmount = new MsSqlColumn("Fine Amount", true, "decimal", typeof(decimal), 12, this);
            MaxDuration = new MsSqlColumn("max_duration", false, "time", typeof(TimeSpan), 0, this);
            ReminderTime = new MsSqlColumn("ReminderTime", false, "time", typeof(TimeSpan), 0, this);
        }
    }

    public partial class LibraryLoansRow : TableRow
    {
        public int LoanId { get; set; }
        public int? BookId { get; set; }
        public int? MemberId { get; set; }
        public DateTime? LoanDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public TimeSpan? MaxDuration { get; set; }
        public TimeSpan? ReminderTime { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "loan_id"),
            SafeGetOrdinal(reader, "book_id"),
            SafeGetOrdinal(reader, "member_id"),
            SafeGetOrdinal(reader, "loan_date"),
            SafeGetOrdinal(reader, "due_date"),
            SafeGetOrdinal(reader, "return_date"),
            SafeGetOrdinal(reader, "Fine Amount"),
            SafeGetOrdinal(reader, "max_duration"),
            SafeGetOrdinal(reader, "ReminderTime")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) LoanId = Convert.ToInt32(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToInt32(reader.GetValue(orders[1]));
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) MemberId = Convert.ToInt32(reader.GetValue(orders[2]));
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) LoanDate = Convert.ToDateTime(reader.GetValue(orders[3]));
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) DueDate = Convert.ToDateTime(reader.GetValue(orders[4]));
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) ReturnDate = Convert.ToDateTime(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) FineAmount = Convert.ToDecimal(reader.GetValue(orders[6]));
            if (orders[7] != -1 && !reader.IsDBNull(orders[7])) MaxDuration = (TimeSpan)reader.GetValue(orders[7]);
            if (orders[8] != -1 && !reader.IsDBNull(orders[8])) ReminderTime = (TimeSpan)reader.GetValue(orders[8]);
        }
    }

    public partial class LibraryLoansRepository : TableRepositoryMsSql<LibraryLoansRow, LibraryLoans>
    {
        private readonly MsSqlLibraryContext ctx;

        public LibraryLoansRepository(MsSqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<LibraryLoansRow> rows, CancellationToken ct = default)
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

            return Context.BuildQuery<LibraryLoans>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", keys) + ")")
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<LibraryLoansRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                    placeholders.Add(ToLiteral(item.MaxDuration));
                }
                if (item.ReminderTime == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.ReminderTime));
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            if (loadRecord)
            {
                var loaded = await Context.BuildQuery<LibraryLoans>((q, e) => q
                    .Config(() => e.DisableAlias = true)
                    .Append($"INSERT INTO {e}")
                    .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}" : $"{e.LoanId}, {e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}")})")
                    .Append("OUTPUT INSERTED.*")
                    .Append("VALUES " + string.Join(", ", tuples))
                    .AddParameters(parameters)
                    ).ExecuteAsync<LibraryLoansRow>(ct).ConfigureAwait(false);

                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source = loaded[i];
                    var row = rows[i];
                    row.LoanId = source.LoanId;
                    row.BookId = source.BookId;
                    row.MemberId = source.MemberId;
                    row.LoanDate = source.LoanDate;
                    row.DueDate = source.DueDate;
                    row.ReturnDate = source.ReturnDate;
                    row.FineAmount = source.FineAmount;
                    row.MaxDuration = source.MaxDuration;
                    row.ReminderTime = source.ReminderTime;
                }

                return loaded.Count;
            }

            return await Context.BuildQuery<LibraryLoans>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}" : $"{e.LoanId}, {e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        public override async Task<int> UpdateAsync(List<LibraryLoansRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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
                    parts.Add(ToLiteral(item.MaxDuration));
                }
                if (item.ReminderTime == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.ReminderTime));
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "loan_id");
                    named.Add(parts[1] + " AS " + "book_id");
                    named.Add(parts[2] + " AS " + "member_id");
                    named.Add(parts[3] + " AS " + "loan_date");
                    named.Add(parts[4] + " AS " + "due_date");
                    named.Add(parts[5] + " AS " + "return_date");
                    named.Add(parts[6] + " AS " + "[Fine Amount]");
                    named.Add(parts[7] + " AS " + "max_duration");
                    named.Add(parts[8] + " AS " + "ReminderTime");
                    selects.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var source = string.Join(" UNION ALL ", selects);

            // SQL Server does not support UPDATE ... JOIN. The statement is written as
            // UPDATE <alias> SET ... FROM <table> AS <alias> JOIN (<source>) AS t2 ON ...,
            // and the OUTPUT clause has to sit between SET and FROM.
            var query = Context.BuildQuery<LibraryLoans>((q, e) => q
                .Append($"UPDATE {e.Alias}")
                .Append($"SET {e.BookId} = t2.book_id, {e.MemberId} = t2.member_id, {e.LoanDate} = t2.loan_date, {e.DueDate} = t2.due_date, {e.ReturnDate} = t2.return_date, {e.FineAmount} = t2.[Fine Amount], {e.MaxDuration} = t2.max_duration, {e.ReminderTime} = t2.ReminderTime")
                .AppendIf(reload, "OUTPUT INSERTED.*")
                .Append($"FROM {e}")
                .Append($"INNER JOIN ({source}) AS t2 ON {e.LoanId} = t2.loan_id")
                .AddParameters(parameters)
                );

            if (reload)
            {
                var loaded = await query.ExecuteAsync<LibraryLoansRow>(ct).ConfigureAwait(false);
                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source2 = loaded[i];
                    var item = rows[i];
                item.LoanId = source2.LoanId;
                item.BookId = source2.BookId;
                item.MemberId = source2.MemberId;
                item.LoanDate = source2.LoanDate;
                item.DueDate = source2.DueDate;
                item.ReturnDate = source2.ReturnDate;
                item.FineAmount = source2.FineAmount;
                item.MaxDuration = source2.MaxDuration;
                item.ReminderTime = source2.ReminderTime;
                }
                return loaded.Count;
            }

            return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        protected override bool IsPrimaryKeySet(LibraryLoansRow item)
        {
            return item.LoanId != default;
        }
    }
}
