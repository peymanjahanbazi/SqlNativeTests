using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.PostgreSql.Models;

public partial class LibraryReviewRatings : PostgresTableStructure
{
    public override string TableName { get; } = "review_ratings";
    public override string QuotedTableName { get; } = "library.\"review_ratings\"";
    public override string Schema { get; } = "library";
    public TableColumn ReviewMemberId { get; private set; }
    public TableColumn ReviewBookId { get; private set; }
    public TableColumn RaterId { get; private set; }
    public TableColumn Rating { get; private set; }
    public LibraryReviewRatings()
    {
        ReviewMemberId = new PostgresColumn("review_member_id", true, "int4", typeof(int), 32, this);
        ReviewBookId = new PostgresColumn("review_book_id", true, "int4", typeof(int), 32, this);
        RaterId = new PostgresColumn("rater_id", true, "int4", typeof(int), 32, this);
        Rating = new PostgresColumn("rating", true, "int4", typeof(int), 32, this);
    }
}

public partial class LibraryReviewRatingsRow : TableRow
{
    public int ReviewMemberId { get; set; }
    public int ReviewBookId { get; set; }
    public int RaterId { get; set; }
    public int? Rating { get; set; }

    public override int[] GetOrders(DbDataReader reader) => new[]
    {
        SafeGetOrdinal(reader, "review_member_id"),
        SafeGetOrdinal(reader, "review_book_id"),
        SafeGetOrdinal(reader, "rater_id"),
        SafeGetOrdinal(reader, "rating")
    };

    public override void SetFields(DbDataReader reader, int[] orders)
    {
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) ReviewMemberId = Convert.ToInt32(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) ReviewBookId = Convert.ToInt32(reader.GetValue(orders[1]));
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) RaterId = Convert.ToInt32(reader.GetValue(orders[2]));
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Rating = Convert.ToInt32(reader.GetValue(orders[3]));
    }
}

public partial class LibraryReviewRatingsRepository : TableRepositoryPostgres<LibraryReviewRatingsRow, LibraryReviewRatings>
{
    private readonly PostgreSqlContext ctx;

    public LibraryReviewRatingsRepository(PostgreSqlContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<LibraryReviewRatingsRow> rows, CancellationToken ct = default)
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
            var pReviewMemberId = "@p" + (index + conditionIndex++);
            parameters[pReviewMemberId] = item.ReviewMemberId;
            conditions.Add("review_member_id" + " = " + pReviewMemberId);
            var pReviewBookId = "@p" + (index + conditionIndex++);
            parameters[pReviewBookId] = item.ReviewBookId;
            conditions.Add("review_book_id" + " = " + pReviewBookId);
            var pRaterId = "@p" + (index + conditionIndex++);
            parameters[pRaterId] = item.RaterId;
            conditions.Add("rater_id" + " = " + pRaterId);
            index += conditionIndex;
            keys.Add("(" + string.Join(" AND ", conditions) + ")");
        }

        return Context.BuildQuery<LibraryReviewRatings>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE " + string.Join(" OR ", keys))
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<LibraryReviewRatingsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                parameters[p0] = item.ReviewMemberId;
                parameterTypes[p0] = typeof(int);
                placeholders.Add(CastPlaceholder(p0, "int4"));
                var p1 = "@p" + index++;
                parameters[p1] = item.ReviewBookId;
                parameterTypes[p1] = typeof(int);
                placeholders.Add(CastPlaceholder(p1, "int4"));
                var p2 = "@p" + index++;
                parameters[p2] = item.RaterId;
                parameterTypes[p2] = typeof(int);
                placeholders.Add(CastPlaceholder(p2, "int4"));
            }
            var p3 = "@p" + index++;
            parameters[p3] = item.Rating;
            parameterTypes[p3] = typeof(int);
            placeholders.Add(CastPlaceholder(p3, "int4"));

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        if (loadRecord)
        {
            var loaded = await Context.BuildQuery<LibraryReviewRatings>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Rating}" : $"{e.ReviewMemberId}, {e.ReviewBookId}, {e.RaterId}, {e.Rating}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .Append("RETURNING *")
                .AddParameters(parameters)
                .AddParameterTypes(parameterTypes)
                ).ExecuteAsync<LibraryReviewRatingsRow>(ct).ConfigureAwait(false);

            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source = loaded[i];
                var row = rows[i];
                row.ReviewMemberId = source.ReviewMemberId;
                row.ReviewBookId = source.ReviewBookId;
                row.RaterId = source.RaterId;
                row.Rating = source.Rating;
            }

            return loaded.Count;
        }

        return await Context.BuildQuery<LibraryReviewRatings>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.Rating}" : $"{e.ReviewMemberId}, {e.ReviewBookId}, {e.RaterId}, {e.Rating}")})")
            .Append("VALUES " + string.Join(", ", tuples))
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public override async Task<int> UpdateAsync(List<LibraryReviewRatingsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

            parameters[p0] = item.ReviewMemberId;
            parameterTypes[p0] = typeof(int);
            parameters[p1] = item.ReviewBookId;
            parameterTypes[p1] = typeof(int);
            parameters[p2] = item.RaterId;
            parameterTypes[p2] = typeof(int);
            parameters[p3] = item.Rating;
            parameterTypes[p3] = typeof(int);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int4) AS review_member_id, CAST({p1} AS int4) AS review_book_id, CAST({p2} AS int4) AS rater_id, CAST({p3} AS int4) AS rating"
                : $"SELECT CAST({p0} AS int4), CAST({p1} AS int4), CAST({p2} AS int4), CAST({p3} AS int4)");
        }

        var source = string.Join(" UNION ALL ", selects);

        var query = Context.BuildQuery<LibraryReviewRatings>((q, e) => q
            .Append($"UPDATE {e}")
            .Append($"SET rating = t2.rating")
            .Append($"FROM ({source}) AS t2")
            .Append($"WHERE {e.ReviewMemberId} = t2.review_member_id AND {e.ReviewBookId} = t2.review_book_id AND {e.RaterId} = t2.rater_id")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.Append("RETURNING *").ExecuteAsync<LibraryReviewRatingsRow>(ct).ConfigureAwait(false);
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

    protected override bool IsPrimaryKeySet(LibraryReviewRatingsRow item)
    {
        return item.ReviewMemberId != default
            && item.ReviewBookId != default
            && item.RaterId != default;
    }

    /// <summary>Returns the placeholder of a parameter, cast to the type of its column.</summary>
    private static string CastPlaceholder(string placeholder, string columnType)
    {
        var type = (columnType ?? string.Empty).Trim();

        // The catalog reports an array column with its internal name, e.g. "_text".
        if (type.StartsWith("_", StringComparison.Ordinal) && type.Length > 1)
        {
            type = ArrayElementType(type.Substring(1)) + "[]";
        }

        if (type.Length == 0)
        {
            return placeholder;
        }

        return "CAST(" + placeholder + " AS " + type + ")";
    }

    /// <summary>Returns the name of the element type of an array column.</summary>
    private static string ArrayElementType(string elementType)
    {
        return elementType switch
        {
            "int2" => "smallint",
            "int4" => "integer",
            "int8" => "bigint",
            "float4" => "real",
            "float8" => "double precision",
            "bpchar" => "character",
            var other => other,
        };
    }
}
