using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models;

public partial class ReviewRatings : OracleTableStructure
{
    public override string TableName { get; } = "REVIEW_RATINGS";
    public override string QuotedTableName { get; } = "SQLNATIVE.\"REVIEW_RATINGS\"";
    public override string Schema { get; } = "SQLNATIVE";
    public TableColumn ReviewMemberId { get; private set; }
    public TableColumn ReviewBookId { get; private set; }
    public TableColumn RaterId { get; private set; }
    public TableColumn Rating { get; private set; }
    public ReviewRatings()
    {
        ReviewMemberId = new OracleColumn("REVIEW_MEMBER_ID", false, "NUMBER", typeof(decimal), 0, this);
        ReviewBookId = new OracleColumn("REVIEW_BOOK_ID", false, "NUMBER", typeof(decimal), 0, this);
        RaterId = new OracleColumn("RATER_ID", false, "NUMBER", typeof(decimal), 0, this);
        Rating = new OracleColumn("RATING", false, "NUMBER", typeof(decimal), 0, this);
    }
}

public partial class ReviewRatingsRow : TableRow
{
    public decimal ReviewMemberId { get; set; }
    public decimal ReviewBookId { get; set; }
    public decimal RaterId { get; set; }
    public decimal? Rating { get; set; }

    public override int[] GetOrders(DbDataReader reader) => new[]
    {
        SafeGetOrdinal(reader, "REVIEW_MEMBER_ID"),
        SafeGetOrdinal(reader, "REVIEW_BOOK_ID"),
        SafeGetOrdinal(reader, "RATER_ID"),
        SafeGetOrdinal(reader, "RATING")
    };

    public override void SetFields(DbDataReader reader, int[] orders)
    {
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) ReviewMemberId = Convert.ToDecimal(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) ReviewBookId = Convert.ToDecimal(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) RaterId = Convert.ToDecimal(reader.GetValue(orders[2]));
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Rating = Convert.ToDecimal(reader.GetValue(orders[3]));
    }
}

public partial class ReviewRatingsRepository : TableRepositoryOracle<ReviewRatingsRow, ReviewRatings>
{
    private readonly OracleContext ctx;

    public ReviewRatingsRepository(OracleContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<ReviewRatingsRow> rows, CancellationToken ct = default)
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
            var pReviewMemberId = ":p" + (index + conditionIndex++);
            parameters[pReviewMemberId] = item.ReviewMemberId;
            conditions.Add("REVIEW_MEMBER_ID" + " = " + pReviewMemberId);
            var pReviewBookId = ":p" + (index + conditionIndex++);
            parameters[pReviewBookId] = item.ReviewBookId;
            conditions.Add("REVIEW_BOOK_ID" + " = " + pReviewBookId);
            var pRaterId = ":p" + (index + conditionIndex++);
            parameters[pRaterId] = item.RaterId;
            conditions.Add("RATER_ID" + " = " + pRaterId);
            index += conditionIndex;
            keys.Add("(" + string.Join(" AND ", conditions) + ")");
        }

        return Context.BuildQuery<ReviewRatings>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE " + string.Join(" OR ", keys))
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<ReviewRatingsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                placeholders.Add(SqlLiteral.ToLiteral(item.ReviewMemberId));
                placeholders.Add(SqlLiteral.ToLiteral(item.ReviewBookId));
                placeholders.Add(SqlLiteral.ToLiteral(item.RaterId));
            }
            if (item.Rating == null)
            {
                placeholders.Add("NULL");
            }
            else
            {
                placeholders.Add(SqlLiteral.ToLiteral(item.Rating));
            }

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        var affected = await Context.BuildQuery<ReviewRatings>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.Rating}" : $"{e.ReviewMemberId}, {e.ReviewBookId}, {e.RaterId}, {e.Rating}")})")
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
                conditions.Add("REVIEW_MEMBER_ID" + " = " + SqlLiteral.ToLiteral(item.ReviewMemberId));
                conditions.Add("REVIEW_BOOK_ID" + " = " + SqlLiteral.ToLiteral(item.ReviewBookId));
                conditions.Add("RATER_ID" + " = " + SqlLiteral.ToLiteral(item.RaterId));
                reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
            }

            var loaded = await Context.BuildQuery<ReviewRatings>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", reloadParts))
                .AddParameters(reloadParameters)
            ).ExecuteAsync<ReviewRatingsRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<(decimal, decimal, decimal), ReviewRatingsRow>(rows.Count);
            foreach (var src in loaded)
            {
                byKey[(src.ReviewMemberId, src.ReviewBookId, src.RaterId)] = src;
            }

            foreach (var item in rows)
            {
                if (byKey.TryGetValue((item.ReviewMemberId, item.ReviewBookId, item.RaterId), out var source))
                {
            item.ReviewMemberId = source.ReviewMemberId;
            item.ReviewBookId = source.ReviewBookId;
            item.RaterId = source.RaterId;
            item.Rating = source.Rating;
                }
            }
        }

        return affected;
    }

    public override async Task<int> UpdateAsync(List<ReviewRatingsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

            parts.Add(SqlLiteral.ToLiteral(item.ReviewMemberId));
            parts.Add(SqlLiteral.ToLiteral(item.ReviewBookId));
            parts.Add(SqlLiteral.ToLiteral(item.RaterId));
            if (item.Rating == null)
            {
                parts.Add("NULL");
            }
            else
            {
                parts.Add(SqlLiteral.ToLiteral(item.Rating));
            }

            // The first select declares the column names, the rest list the values only.
            if (i == 0)
            {
                var named = new List<string>();
                named.Add(parts[0] + " AS " + "REVIEW_MEMBER_ID");
                named.Add(parts[1] + " AS " + "REVIEW_BOOK_ID");
                named.Add(parts[2] + " AS " + "RATER_ID");
                named.Add(parts[3] + " AS " + "RATING");
                selects.Add("SELECT " + string.Join(", ", named));
            }
            else
            {
                selects.Add("SELECT " + string.Join(", ", parts));
            }
        }

        var source = string.Join(" UNION ALL ", selects);

        var query = Context.BuildQuery<ReviewRatings>((q, e) => q
            .Append($"UPDATE {e}")
            .Append($"JOIN ({source}) t2 ON {e.ReviewMemberId} = t2.REVIEW_MEMBER_ID AND {e.ReviewBookId} = t2.REVIEW_BOOK_ID AND {e.RaterId} = t2.RATER_ID")
            .Append($"SET {e.Rating} = t2.RATING")
            .AddParameters(parameters)
            );

        if (reload)
        {
            var loaded = await query.Append(" RETURNING *").ExecuteAsync<ReviewRatingsRow>(ct).ConfigureAwait(false);
            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source2 = loaded[i];
                var item = rows[i];
            item.ReviewMemberId = source2.ReviewMemberId;
            item.ReviewBookId = source2.ReviewBookId;
            item.RaterId = source2.RaterId;
            item.Rating = source2.Rating;
            }
            return loaded.Count;
        }

        return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    protected override bool IsPrimaryKeySet(ReviewRatingsRow item)
    {
        return item.ReviewMemberId != default
            && item.ReviewBookId != default
            && item.RaterId != default;
    }
}
