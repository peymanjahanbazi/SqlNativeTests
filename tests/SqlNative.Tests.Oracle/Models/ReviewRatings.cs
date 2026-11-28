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
        ReviewMemberId = new OracleColumn("REVIEW_MEMBER_ID", false, "NUMBER(10)", typeof(long), 0, this);
        ReviewBookId = new OracleColumn("REVIEW_BOOK_ID", false, "NUMBER(10)", typeof(long), 0, this);
        RaterId = new OracleColumn("RATER_ID", false, "NUMBER(10)", typeof(long), 0, this);
        Rating = new OracleColumn("RATING", false, "NUMBER(10)", typeof(long), 0, this);
    }
}

public partial class ReviewRatingsRow : TableRow
{
    public long ReviewMemberId { get; set; }
    public long ReviewBookId { get; set; }
    public long RaterId { get; set; }
    public long? Rating { get; set; }

    public override int[] GetOrders(DbDataReader reader) => new[]
    {
        SafeGetOrdinal(reader, "REVIEW_MEMBER_ID"),
        SafeGetOrdinal(reader, "REVIEW_BOOK_ID"),
        SafeGetOrdinal(reader, "RATER_ID"),
        SafeGetOrdinal(reader, "RATING")
    };

    public override void SetFields(DbDataReader reader, int[] orders)
    {
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) ReviewMemberId = Convert.ToInt64(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) ReviewBookId = Convert.ToInt64(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) RaterId = Convert.ToInt64(reader.GetValue(orders[2]));
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Rating = Convert.ToInt64(reader.GetValue(orders[3]));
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
                var p0 = ":p" + index++;
                parameters[p0] = item.ReviewMemberId;
                placeholders.Add(p0);
                var p1 = ":p" + index++;
                parameters[p1] = item.ReviewBookId;
                placeholders.Add(p1);
                var p2 = ":p" + index++;
                parameters[p2] = item.RaterId;
                placeholders.Add(p2);
            }
            var p3 = ":p" + index++;
            parameters[p3] = item.Rating;
            placeholders.Add(p3);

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
                var pReviewMemberId = ":p" + (reloadIndex + conditionIndex++);
                parameters[pReviewMemberId] = item.ReviewMemberId;
                conditions.Add("REVIEW_MEMBER_ID" + " = " + pReviewMemberId);
                var pReviewBookId = ":p" + (reloadIndex + conditionIndex++);
                parameters[pReviewBookId] = item.ReviewBookId;
                conditions.Add("REVIEW_BOOK_ID" + " = " + pReviewBookId);
                var pRaterId = ":p" + (reloadIndex + conditionIndex++);
                parameters[pRaterId] = item.RaterId;
                conditions.Add("RATER_ID" + " = " + pRaterId);
                reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
            }

            var loaded = await Context.BuildQuery<ReviewRatings>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", reloadParts))
                .AddParameters(reloadParameters)
            ).ExecuteAsync<ReviewRatingsRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<(long, long, long), ReviewRatingsRow>(rows.Count);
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

            parameters[p0] = item.ReviewMemberId;
            parameterTypes[p0] = typeof(long);
            parameters[p1] = item.ReviewBookId;
            parameterTypes[p1] = typeof(long);
            parameters[p2] = item.RaterId;
            parameterTypes[p2] = typeof(long);
            parameters[p3] = item.Rating;
            parameterTypes[p3] = typeof(long);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS NUMBER(10)) AS REVIEW_MEMBER_ID, CAST({p1} AS NUMBER(10)) AS REVIEW_BOOK_ID, CAST({p2} AS NUMBER(10)) AS RATER_ID, CAST({p3} AS NUMBER(10)) AS RATING"
                : $"SELECT CAST({p0} AS NUMBER(10)), CAST({p1} AS NUMBER(10)), CAST({p2} AS NUMBER(10)), CAST({p3} AS NUMBER(10))");
        }

        var source = string.Join(" UNION ALL ", selects);

        // Oracle has no UPDATE ... JOIN, so the batch update is written as a
        // MERGE INTO ... USING (...) t2 ON ... WHEN MATCHED THEN UPDATE SET ...
        var query = Context.BuildQuery<ReviewRatings>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"MERGE INTO {e}")
            .Append($"USING ({source}) t2 ON (t1.REVIEW_MEMBER_ID = t2.REVIEW_MEMBER_ID AND t1.REVIEW_BOOK_ID = t2.REVIEW_BOOK_ID AND t1.RATER_ID = t2.RATER_ID)")
            .Append($"WHEN MATCHED THEN UPDATE SET RATING = t2.RATING")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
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
