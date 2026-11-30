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
        MemberId = new OracleColumn("MEMBER_ID", false, "NUMBER", typeof(decimal), 0, this);
        BookId = new OracleColumn("BOOK_ID", false, "NUMBER", typeof(decimal), 0, this);
        Rating = new OracleColumn("RATING", false, "NUMBER", typeof(decimal), 0, this);
        Comment = new OracleColumn("COMMENT", true, "NCLOB", typeof(OracleClob), 0, this);
        CreatedAt = new OracleColumn("CREATED_AT", false, "TIMESTAMP(6)", typeof(DateTime), 0, this);
        UpdatedAt = new OracleColumn("Updated At", true, "TIMESTAMP(6) WITH TIME ZONE", typeof(string), 0, this);
        HelpfulFlags = new OracleColumn("Helpful Flags", true, "NUMBER", typeof(decimal), 0, this);
    }
}

public partial class ReviewsRow : TableRow
{
    public decimal MemberId { get; set; }
    public decimal BookId { get; set; }
    public decimal? Rating { get; set; }
    public OracleClob Comment { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? UpdatedAt { get; set; } = null!;
    public decimal? HelpfulFlags { get; set; }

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
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) MemberId = Convert.ToDecimal(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToDecimal(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Rating = Convert.ToDecimal(reader.GetValue(orders[2]));
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Comment = (OracleClob)reader.GetValue(orders[3]);
        if (orders[4] != -1 && !reader.IsDBNull(orders[4])) CreatedAt = Convert.ToDateTime(reader.GetValue(orders[4]));
        if (orders[5] != -1 && !reader.IsDBNull(orders[5])) UpdatedAt = reader.GetString(orders[5]);
        if (orders[6] != -1 && !reader.IsDBNull(orders[6])) HelpfulFlags = Convert.ToDecimal(reader.GetValue(orders[6]));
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
                placeholders.Add(SqlLiteral.ToLiteral(item.MemberId));
                placeholders.Add(SqlLiteral.ToLiteral(item.BookId));
            }
            if (item.Rating == null)
            {
                placeholders.Add("NULL");
            }
            else
            {
                placeholders.Add(SqlLiteral.ToLiteral(item.Rating));
            }
            var p3 = ":p" + index++;
            parameters[p3] = item.Comment;
            placeholders.Add(p3);
            if (item.CreatedAt == null)
            {
                placeholders.Add("NULL");
            }
            else
            {
                placeholders.Add(SqlLiteral.ToLiteral(item.CreatedAt));
            }
            if (item.UpdatedAt == null)
            {
                placeholders.Add("NULL");
            }
            else
            {
                var p5 = ":p" + index++;
                parameters[p5] = item.UpdatedAt;
                placeholders.Add(p5);
            }
            if (item.HelpfulFlags == null)
            {
                placeholders.Add("NULL");
            }
            else
            {
                placeholders.Add(SqlLiteral.ToLiteral(item.HelpfulFlags));
            }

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
                conditions.Add("MEMBER_ID" + " = " + SqlLiteral.ToLiteral(item.MemberId));
                conditions.Add("BOOK_ID" + " = " + SqlLiteral.ToLiteral(item.BookId));
                reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
            }

            var loaded = await Context.BuildQuery<Reviews>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", reloadParts))
                .AddParameters(reloadParameters)
            ).ExecuteAsync<ReviewsRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<(decimal, decimal), ReviewsRow>(rows.Count);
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
        var selects = new List<string>();
        var index = 1;

        for (var i = 0; i < rows.Count; i++)
        {
            var item = rows[i];
            var parts = new List<string>();

            parts.Add(SqlLiteral.ToLiteral(item.MemberId));
            parts.Add(SqlLiteral.ToLiteral(item.BookId));
            if (item.Rating == null)
            {
                parts.Add("NULL");
            }
            else
            {
                parts.Add(SqlLiteral.ToLiteral(item.Rating));
            }
            var p3 = ":p" + index++;
            parameters[p3] = item.Comment;
            parts.Add(p3);
            if (item.CreatedAt == null)
            {
                parts.Add("NULL");
            }
            else
            {
                parts.Add(SqlLiteral.ToLiteral(item.CreatedAt));
            }
            if (item.UpdatedAt == null)
            {
                parts.Add("NULL");
            }
            else
            {
                var p5 = ":p" + index++;
                parameters[p5] = item.UpdatedAt;
                parts.Add(p5);
            }
            if (item.HelpfulFlags == null)
            {
                parts.Add("NULL");
            }
            else
            {
                parts.Add(SqlLiteral.ToLiteral(item.HelpfulFlags));
            }

            // The first select declares the column names, the rest list the values only.
            if (i == 0)
            {
                var named = new List<string>();
                named.Add(parts[0] + " AS " + "MEMBER_ID");
                named.Add(parts[1] + " AS " + "BOOK_ID");
                named.Add(parts[2] + " AS " + "RATING");
                named.Add(parts[3] + " AS " + "\"COMMENT\"");
                named.Add(parts[4] + " AS " + "CREATED_AT");
                named.Add(parts[5] + " AS " + "\"Updated At\"");
                named.Add(parts[6] + " AS " + "\"Helpful Flags\"");
                selects.Add("SELECT " + string.Join(", ", named));
            }
            else
            {
                selects.Add("SELECT " + string.Join(", ", parts));
            }
        }

        var source = string.Join(" UNION ALL ", selects);

        var query = Context.BuildQuery<Reviews>((q, e) => q
            .Append($"UPDATE {e}")
            .Append($"JOIN ({source}) t2 ON {e.MemberId} = t2.MEMBER_ID AND {e.BookId} = t2.BOOK_ID")
            .Append($"SET {e.Rating} = t2.RATING, {e.Comment} = t2.\"COMMENT\", {e.CreatedAt} = t2.CREATED_AT, {e.UpdatedAt} = t2.\"Updated At\", {e.HelpfulFlags} = t2.\"Helpful Flags\"")
            .AddParameters(parameters)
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
