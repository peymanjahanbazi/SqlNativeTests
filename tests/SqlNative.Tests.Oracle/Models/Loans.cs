using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models;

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
        LoanId = new OracleColumn("LOAN_ID", false, "NUMBER(10)", typeof(long), 0, this);
        BookId = new OracleColumn("BOOK_ID", false, "NUMBER(10)", typeof(long), 0, this);
        MemberId = new OracleColumn("MEMBER_ID", false, "NUMBER(10)", typeof(long), 0, this);
        LoanDate = new OracleColumn("LOAN_DATE", false, "DATE", typeof(DateTime), 0, this);
        DueDate = new OracleColumn("DUE_DATE", false, "DATE", typeof(DateTime), 0, this);
        ReturnDate = new OracleColumn("RETURN_DATE", false, "DATE", typeof(DateTime), 0, this);
        FineAmount = new OracleColumn("Fine Amount", true, "NUMBER(12,2)", typeof(decimal), 0, this);
        MaxDuration = new OracleColumn("MAX_DURATION", false, "INTERVAL DAY(2) TO SECOND(6)", typeof(string), 0, this);
        ReminderTime = new OracleColumn("ReminderTime", true, "INTERVAL DAY(2) TO SECOND(6)", typeof(string), 0, this);
    }
}

public partial class LoansRow : TableRow
{
    public long LoanId { get; set; }
    public long? BookId { get; set; }
    public long? MemberId { get; set; }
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
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) LoanId = Convert.ToInt64(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToInt64(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) MemberId = Convert.ToInt64(reader.GetValue(orders[2]));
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
    private readonly OracleContext ctx;

    public LoansRepository(OracleContext ctx)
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
            var p = ":p" + index++;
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

        var parameters = new Dictionary<string, object?>();
        var tuples = new List<string>();
        var index = 1;

        foreach (var item in rows)
        {
            var placeholders = new List<string>();

            if (!skipPrimaryKey)
            {
                var p0 = ":p" + index++;
                parameters[p0] = item.LoanId;
                placeholders.Add(p0);
            }
            var p1 = ":p" + index++;
            parameters[p1] = item.BookId;
            placeholders.Add(p1);
            var p2 = ":p" + index++;
            parameters[p2] = item.MemberId;
            placeholders.Add(p2);
            var p3 = ":p" + index++;
            parameters[p3] = item.LoanDate;
            placeholders.Add(p3);
            var p4 = ":p" + index++;
            parameters[p4] = item.DueDate;
            placeholders.Add(p4);
            var p5 = ":p" + index++;
            parameters[p5] = item.ReturnDate;
            placeholders.Add(p5);
            var p6 = ":p" + index++;
            parameters[p6] = item.FineAmount;
            placeholders.Add(p6);
            var p7 = ":p" + index++;
            parameters[p7] = item.MaxDuration;
            placeholders.Add(p7);
            var p8 = ":p" + index++;
            parameters[p8] = item.ReminderTime;
            placeholders.Add(p8);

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
                var p = ":p" + reloadIndex++;
                reloadParameters[p] = item.LoanId;
                reloadParts.Add(p);
            }

            var loaded = await Context.BuildQuery<Loans>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.LoanId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<LoansRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<long, LoansRow>(rows.Count);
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
        var parameterTypes = new Dictionary<string, Type>();
        var selects = new List<string>();
        var index = 1;

        for (var i = 0; i < rows.Count; i++)
        {
            var item = rows[i];
            var p0 = ":p" + index++;
            var p1 = ":p" + index++;
            var p2 = ":p" + index++;
            var p3 = ":p" + index++;
            var p4 = ":p" + index++;
            var p5 = ":p" + index++;
            var p6 = ":p" + index++;
            var p7 = ":p" + index++;
            var p8 = ":p" + index++;

            parameters[p0] = item.LoanId;
            parameterTypes[p0] = typeof(long);
            parameters[p1] = item.BookId;
            parameterTypes[p1] = typeof(long);
            parameters[p2] = item.MemberId;
            parameterTypes[p2] = typeof(long);
            parameters[p3] = item.LoanDate;
            parameterTypes[p3] = typeof(DateTime);
            parameters[p4] = item.DueDate;
            parameterTypes[p4] = typeof(DateTime);
            parameters[p5] = item.ReturnDate;
            parameterTypes[p5] = typeof(DateTime);
            parameters[p6] = item.FineAmount;
            parameterTypes[p6] = typeof(decimal);
            parameters[p7] = item.MaxDuration;
            parameterTypes[p7] = typeof(string);
            parameters[p8] = item.ReminderTime;
            parameterTypes[p8] = typeof(string);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS NUMBER(10)) AS LOAN_ID, CAST({p1} AS NUMBER(10)) AS BOOK_ID, CAST({p2} AS NUMBER(10)) AS MEMBER_ID, CAST({p3} AS DATE) AS LOAN_DATE, CAST({p4} AS DATE) AS DUE_DATE, CAST({p5} AS DATE) AS RETURN_DATE, CAST({p6} AS NUMBER(12,2)) AS \"Fine Amount\", CAST({p7} AS INTERVAL DAY(2) TO SECOND(6)) AS MAX_DURATION, CAST({p8} AS INTERVAL DAY(2) TO SECOND(6)) AS \"ReminderTime\""
                : $"SELECT CAST({p0} AS NUMBER(10)), CAST({p1} AS NUMBER(10)), CAST({p2} AS NUMBER(10)), CAST({p3} AS DATE), CAST({p4} AS DATE), CAST({p5} AS DATE), CAST({p6} AS NUMBER(12,2)), CAST({p7} AS INTERVAL DAY(2) TO SECOND(6)), CAST({p8} AS INTERVAL DAY(2) TO SECOND(6))");
        }

        var source = string.Join(" UNION ALL ", selects);

        // Oracle has no UPDATE ... JOIN, so the batch update is written as a
        // MERGE INTO ... USING (...) t2 ON ... WHEN MATCHED THEN UPDATE SET ...
        var query = Context.BuildQuery<Loans>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"MERGE INTO {e}")
            .Append($"USING ({source}) t2 ON (t1.LOAN_ID = t2.LOAN_ID)")
            .Append($"WHEN MATCHED THEN UPDATE SET BOOK_ID = t2.BOOK_ID, MEMBER_ID = t2.MEMBER_ID, LOAN_DATE = t2.LOAN_DATE, DUE_DATE = t2.DUE_DATE, RETURN_DATE = t2.RETURN_DATE, \"Fine Amount\" = t2.\"Fine Amount\", MAX_DURATION = t2.MAX_DURATION, \"ReminderTime\" = t2.\"ReminderTime\"")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.Append(" RETURNING *").ExecuteAsync<LoansRow>(ct).ConfigureAwait(false);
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

    protected override bool IsPrimaryKeySet(LoansRow item)
    {
        return item.LoanId != default;
    }
}
