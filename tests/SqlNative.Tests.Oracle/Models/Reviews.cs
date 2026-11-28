using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models;

public partial class Reviews : OracleTableStructure
{
    public override string TableName { get; } = "REVIEWS";
    public override string QuotedTableName { get; } = "SQLNATIVE.\"REVIEWS\"";
    public override string Schema { get; } = "SQLNATIVE";
    public TableColumn MemberId { get; private set; }
    public TableColumn BookId { get; private set; }
    public TableColumn Rating { get; private set; }
    public TableColumn Comment { get; private set; }
    public TableColumn CreatedAt { get; private set; }
    public TableColumn UpdatedAt { get; private set; }
    public TableColumn HelpfulFlags { get; private set; }
    public Reviews()
    {
        MemberId = new OracleColumn("MEMBER_ID", false, "NUMBER(10)", typeof(long), 0, this);
        BookId = new OracleColumn("BOOK_ID", false, "NUMBER(10)", typeof(long), 0, this);
        Rating = new OracleColumn("RATING", false, "NUMBER(10)", typeof(long), 0, this);
        Comment = new OracleColumn("COMMENT", true, "NCLOB", typeof(string), 0, this);
        CreatedAt = new OracleColumn("CREATED_AT", false, "TIMESTAMP(6)", typeof(DateTime), 0, this);
        UpdatedAt = new OracleColumn("Updated At", true, "TIMESTAMP(6) WITH TIME ZONE", typeof(string), 0, this);
        HelpfulFlags = new OracleColumn("Helpful Flags", true, "NUMBER(3)", typeof(short), 0, this);
    }
}

public partial class ReviewsRow : TableRow
{
    public long MemberId { get; set; }
    public long BookId { get; set; }
    public long? Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? UpdatedAt { get; set; } = null!;
    public short? HelpfulFlags { get; set; }

    public override int[] GetOrders(DbDataReader reader) => new[]
    {
        SafeGetOrdinal(reader, "MEMBER_ID"),
        SafeGetOrdinal(reader, "BOOK_ID"),
        SafeGetOrdinal(reader, "RATING"),
        SafeGetOrdinal(reader, "COMMENT"),
        SafeGetOrdinal(reader, "CREATED_AT"),
        SafeGetOrdinal(reader, "Updated At"),
        SafeGetOrdinal(reader, "Helpful Flags")
    };

    public override void SetFields(DbDataReader reader, int[] orders)
    {
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) MemberId = Convert.ToInt64(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToInt64(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Rating = Convert.ToInt64(reader.GetValue(orders[2]));
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Comment = reader.GetString(orders[3]);
        if (orders[4] != -1 && !reader.IsDBNull(orders[4])) CreatedAt = Convert.ToDateTime(reader.GetValue(orders[4]));
        if (orders[5] != -1 && !reader.IsDBNull(orders[5])) UpdatedAt = reader.GetString(orders[5]);
        if (orders[6] != -1 && !reader.IsDBNull(orders[6])) HelpfulFlags = Convert.ToInt16(reader.GetValue(orders[6]));
    }
}

public partial class ReviewsRepository : TableRepositoryOracle<ReviewsRow, Reviews>
{
    private readonly OracleContext ctx;

    public ReviewsRepository(OracleContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<ReviewsRow> rows, CancellationToken ct = default)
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
            var conditions = new List<string>();
            var conditionIndex = 0;
            var pMemberId = ":p" + (index + conditionIndex++);
            parameters[pMemberId] = item.MemberId;
            conditions.Add("MEMBER_ID" + " = " + pMemberId);
            var pBookId = ":p" + (index + conditionIndex++);
            parameters[pBookId] = item.BookId;
            conditions.Add("BOOK_ID" + " = " + pBookId);
            index += conditionIndex;
            keys.Add("(" + string.Join(" AND ", conditions) + ")");
        }

        return Context.BuildQuery<Reviews>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE " + string.Join(" OR ", keys))
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<ReviewsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                parameters[p0] = item.MemberId;
                placeholders.Add(p0);
                var p1 = ":p" + index++;
                parameters[p1] = item.BookId;
                placeholders.Add(p1);
            }
            var p2 = ":p" + index++;
            parameters[p2] = item.Rating;
            placeholders.Add(p2);
            var p3 = ":p" + index++;
            parameters[p3] = item.Comment;
            placeholders.Add(p3);
            var p4 = ":p" + index++;
            parameters[p4] = item.CreatedAt;
            placeholders.Add(p4);
            var p5 = ":p" + index++;
            parameters[p5] = item.UpdatedAt;
            placeholders.Add(p5);
            var p6 = ":p" + index++;
            parameters[p6] = item.HelpfulFlags;
            placeholders.Add(p6);

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        var affected = await Context.BuildQuery<Reviews>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}" : $"{e.MemberId}, {e.BookId}, {e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}")})")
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
                var conditions = new List<string>();
                var conditionIndex = 0;
                var pMemberId = ":p" + (reloadIndex + conditionIndex++);
                parameters[pMemberId] = item.MemberId;
                conditions.Add("MEMBER_ID" + " = " + pMemberId);
                var pBookId = ":p" + (reloadIndex + conditionIndex++);
                parameters[pBookId] = item.BookId;
                conditions.Add("BOOK_ID" + " = " + pBookId);
                reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
            }

            var loaded = await Context.BuildQuery<Reviews>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", reloadParts))
                .AddParameters(reloadParameters)
            ).ExecuteAsync<ReviewsRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<(long, long), ReviewsRow>(rows.Count);
            foreach (var src in loaded)
            {
                byKey[(src.MemberId, src.BookId)] = src;
            }

            foreach (var item in rows)
            {
                if (byKey.TryGetValue((item.MemberId, item.BookId), out var source))
                {
            item.MemberId = source.MemberId;
            item.BookId = source.BookId;
            item.Rating = source.Rating;
            item.Comment = source.Comment;
            item.CreatedAt = source.CreatedAt;
            item.UpdatedAt = source.UpdatedAt;
            item.HelpfulFlags = source.HelpfulFlags;
                }
            }
        }

        return affected;
    }

    public override async Task<int> UpdateAsync(List<ReviewsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

            parameters[p0] = item.MemberId;
            parameterTypes[p0] = typeof(long);
            parameters[p1] = item.BookId;
            parameterTypes[p1] = typeof(long);
            parameters[p2] = item.Rating;
            parameterTypes[p2] = typeof(long);
            parameters[p3] = item.Comment;
            parameterTypes[p3] = typeof(string);
            parameters[p4] = item.CreatedAt;
            parameterTypes[p4] = typeof(DateTime);
            parameters[p5] = item.UpdatedAt;
            parameterTypes[p5] = typeof(string);
            parameters[p6] = item.HelpfulFlags;
            parameterTypes[p6] = typeof(short);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS NUMBER(10)) AS MEMBER_ID, CAST({p1} AS NUMBER(10)) AS BOOK_ID, CAST({p2} AS NUMBER(10)) AS RATING, CAST({p3} AS VARCHAR2(4000)) AS \"COMMENT\", CAST({p4} AS TIMESTAMP(6)) AS CREATED_AT, CAST({p5} AS TIMESTAMP(6) WITH TIME ZONE) AS \"Updated At\", CAST({p6} AS NUMBER(3)) AS \"Helpful Flags\""
                : $"SELECT CAST({p0} AS NUMBER(10)), CAST({p1} AS NUMBER(10)), CAST({p2} AS NUMBER(10)), CAST({p3} AS VARCHAR2(4000)), CAST({p4} AS TIMESTAMP(6)), CAST({p5} AS TIMESTAMP(6) WITH TIME ZONE), CAST({p6} AS NUMBER(3))");
        }

        var source = string.Join(" UNION ALL ", selects);

        // Oracle has no UPDATE ... JOIN, so the batch update is written as a
        // MERGE INTO ... USING (...) t2 ON ... WHEN MATCHED THEN UPDATE SET ...
        var query = Context.BuildQuery<Reviews>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"MERGE INTO {e}")
            .Append($"USING ({source}) t2 ON (t1.MEMBER_ID = t2.MEMBER_ID AND t1.BOOK_ID = t2.BOOK_ID)")
            .Append($"WHEN MATCHED THEN UPDATE SET RATING = t2.RATING, \"COMMENT\" = t2.\"COMMENT\", CREATED_AT = t2.CREATED_AT, \"Updated At\" = t2.\"Updated At\", \"Helpful Flags\" = t2.\"Helpful Flags\"")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.Append(" RETURNING *").ExecuteAsync<ReviewsRow>(ct).ConfigureAwait(false);
            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source2 = loaded[i];
                var item = rows[i];
            item.MemberId = source2.MemberId;
            item.BookId = source2.BookId;
            item.Rating = source2.Rating;
            item.Comment = source2.Comment;
            item.CreatedAt = source2.CreatedAt;
            item.UpdatedAt = source2.UpdatedAt;
            item.HelpfulFlags = source2.HelpfulFlags;
            }
            return loaded.Count;
        }

        return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    protected override bool IsPrimaryKeySet(ReviewsRow item)
    {
        return item.MemberId != default
            && item.BookId != default;
    }
}
