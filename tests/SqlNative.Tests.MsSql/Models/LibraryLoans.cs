using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models;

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
    private readonly MsSqlContext ctx;

    public LibraryLoansRepository(MsSqlContext ctx)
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
        var parameters = new Dictionary<string, object?>();
        var index = 1;
        foreach (var item in rows)
        {
            var p = "@p" + index++;
            parameters[p] = item.LoanId;
            keys.Add(p);
        }

        return Context.BuildQuery<LibraryLoans>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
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
        var parameterTypes = new Dictionary<string, Type>();
        var tuples = new List<string>();
        var index = 1;

        foreach (var item in rows)
        {
            var placeholders = new List<string>();

            if (!skipPrimaryKey)
            {
                var p0 = "@p" + index++;
                parameters[p0] = item.LoanId;
                parameterTypes[p0] = typeof(int);
                placeholders.Add(p0);
            }
            var p1 = "@p" + index++;
            parameters[p1] = item.BookId;
            parameterTypes[p1] = typeof(int);
            placeholders.Add(p1);
            var p2 = "@p" + index++;
            parameters[p2] = item.MemberId;
            parameterTypes[p2] = typeof(int);
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.LoanDate;
            parameterTypes[p3] = typeof(DateTime);
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.DueDate;
            parameterTypes[p4] = typeof(DateTime);
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.ReturnDate;
            parameterTypes[p5] = typeof(DateTime);
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.FineAmount;
            parameterTypes[p6] = typeof(decimal);
            placeholders.Add(p6);
            var p7 = "@p" + index++;
            parameters[p7] = item.MaxDuration;
            parameterTypes[p7] = typeof(TimeSpan);
            placeholders.Add(p7);
            var p8 = "@p" + index++;
            parameters[p8] = item.ReminderTime;
            parameterTypes[p8] = typeof(TimeSpan);
            placeholders.Add(p8);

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
                .AddParameterTypes(parameterTypes)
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
            .AddParameterTypes(parameterTypes)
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

            parameters[p0] = item.LoanId;
            parameterTypes[p0] = typeof(int);
            parameters[p1] = item.BookId;
            parameterTypes[p1] = typeof(int);
            parameters[p2] = item.MemberId;
            parameterTypes[p2] = typeof(int);
            parameters[p3] = item.LoanDate;
            parameterTypes[p3] = typeof(DateTime);
            parameters[p4] = item.DueDate;
            parameterTypes[p4] = typeof(DateTime);
            parameters[p5] = item.ReturnDate;
            parameterTypes[p5] = typeof(DateTime);
            parameters[p6] = item.FineAmount;
            parameterTypes[p6] = typeof(decimal);
            parameters[p7] = item.MaxDuration;
            parameterTypes[p7] = typeof(TimeSpan);
            parameters[p8] = item.ReminderTime;
            parameterTypes[p8] = typeof(TimeSpan);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int) AS loan_id, CAST({p1} AS int) AS book_id, CAST({p2} AS int) AS member_id, CAST({p3} AS date) AS loan_date, CAST({p4} AS date) AS due_date, CAST({p5} AS date) AS return_date, CAST({p6} AS decimal) AS [Fine Amount], CAST({p7} AS time) AS max_duration, CAST({p8} AS time) AS ReminderTime"
                : $"SELECT CAST({p0} AS int), CAST({p1} AS int), CAST({p2} AS int), CAST({p3} AS date), CAST({p4} AS date), CAST({p5} AS date), CAST({p6} AS decimal), CAST({p7} AS time), CAST({p8} AS time)");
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
            .AddParameterTypes(parameterTypes)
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
