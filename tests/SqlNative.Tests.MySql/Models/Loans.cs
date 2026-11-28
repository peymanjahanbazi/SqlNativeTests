using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models;

public partial class Loans : MySqlTableStructure
{
    public override string TableName { get; } = "loans";
    public override string QuotedTableName { get; } = "loans";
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
        LoanId = new MySqlColumn("loan_id", false, "int", typeof(int), 10, this);
        BookId = new MySqlColumn("book_id", false, "int", typeof(int), 10, this);
        MemberId = new MySqlColumn("member_id", false, "int", typeof(int), 10, this);
        LoanDate = new MySqlColumn("loan_date", false, "date", typeof(DateTime), 0, this);
        DueDate = new MySqlColumn("due_date", false, "date", typeof(DateTime), 0, this);
        ReturnDate = new MySqlColumn("return_date", false, "date", typeof(DateTime), 0, this);
        FineAmount = new MySqlColumn("Fine Amount", true, "decimal(12,2)", typeof(decimal), 12, this);
        MaxDuration = new MySqlColumn("max_duration", false, "time", typeof(TimeSpan), 0, this);
        ReminderTime = new MySqlColumn("ReminderTime", false, "time", typeof(TimeSpan), 0, this);
    }
}

public partial class LoansRow : TableRow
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

public partial class LoansRepository : TableRepositoryMySql<LoansRow, Loans>
{
    private readonly MySqlContext ctx;

    public LoansRepository(MySqlContext ctx)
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
        var parameters = new Dictionary<string, object?>();
        var index = 1;
        foreach (var item in rows)
        {
            var p = "@p" + index++;
            parameters[p] = item.LoanId;
            keys.Add(p);
        }

        return Context.BuildQuery<Loans>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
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

        if (loadRecord)
        {
            foreach (var item in rows)
            {
                await Context.BuildQuery<Loans>((q, e) => q
                    .Config(() => e.DisableAlias = true)
                    .Append($"INSERT INTO {e}")
                    .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}" : $"{e.LoanId}, {e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}")})")
                    .Append($"{(skipPrimaryKey ? $"VALUES (@BookId, @MemberId, @LoanDate, @DueDate, @ReturnDate, @FineAmount, @MaxDuration, @ReminderTime)" : $"VALUES (@LoanId, @BookId, @MemberId, @LoanDate, @DueDate, @ReturnDate, @FineAmount, @MaxDuration, @ReminderTime)")}")
                    .AddParameters(new { LoanId = item.LoanId, BookId = item.BookId, MemberId = item.MemberId, LoanDate = item.LoanDate, DueDate = item.DueDate, ReturnDate = item.ReturnDate, FineAmount = item.FineAmount, MaxDuration = item.MaxDuration, ReminderTime = item.ReminderTime })
                    ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

                var loaded = await SelectAsync(t => $"{t.LoanId} = {(skipPrimaryKey ? "LAST_INSERT_ID()" : $"@LoanId")}", new { LoanId = item.LoanId }, ct).ConfigureAwait(false);
                if (loaded.Count > 0)
                {
                    var source = loaded[0];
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
                parameters[p0] = item.LoanId;
                placeholders.Add(p0);
            }

            var p1 = "@p" + index++;
            parameters[p1] = item.BookId;
            placeholders.Add(p1);
            var p2 = "@p" + index++;
            parameters[p2] = item.MemberId;
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.LoanDate;
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.DueDate;
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.ReturnDate;
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.FineAmount;
            placeholders.Add(p6);
            var p7 = "@p" + index++;
            parameters[p7] = item.MaxDuration;
            placeholders.Add(p7);
            var p8 = "@p" + index++;
            parameters[p8] = item.ReminderTime;
            placeholders.Add(p8);

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        return await Context.BuildQuery<Loans>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}" : $"{e.LoanId}, {e.BookId}, {e.MemberId}, {e.LoanDate}, {e.DueDate}, {e.ReturnDate}, {e.FineAmount}, {e.MaxDuration}, {e.ReminderTime}")})")
            .Append("VALUES " + string.Join(", ", tuples))
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public override async Task<int> UpdateAsync(List<LoansRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

            if (i == 0)
                tuples.Add($"SELECT {p0} AS loan_id, {p1} AS book_id, {p2} AS member_id, {p3} AS loan_date, {p4} AS due_date, {p5} AS return_date, {p6} AS `Fine Amount`, {p7} AS max_duration, {p8} AS ReminderTime");
            else
                tuples.Add($"SELECT {p0}, {p1}, {p2}, {p3}, {p4}, {p5}, {p6}, {p7}, {p8}");
        }

        var valuesClause = string.Join(" UNION ALL ", tuples);

        var affected = await Context.BuildQuery<Loans>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"UPDATE {e}")
            .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.LoanId} = t2.loan_id")
            .Append($"SET {e.BookId} = t2.book_id, {e.MemberId} = t2.member_id, {e.LoanDate} = t2.loan_date, {e.DueDate} = t2.due_date, {e.ReturnDate} = t2.return_date, {e.FineAmount} = t2.`Fine Amount`, {e.MaxDuration} = t2.max_duration, {e.ReminderTime} = t2.ReminderTime")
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
                reloadParameters[p] = item.LoanId;
                reloadParts.Add(p);
            }

            var loaded = await Context.BuildQuery<Loans>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<LoansRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<int, LoansRow>(rows.Count);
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

    protected override bool IsPrimaryKeySet(LoansRow item)
    {
        return item.LoanId != default;
    }
}
