using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class ReviewRatings : MySqlTableStructure
    {
        public override string TableName { get; } = "review_ratings";
        public override string QuotedTableName { get; } = "review_ratings";
        public TableColumn ReviewMemberId { get; private set; }
        public TableColumn ReviewBookId { get; private set; }
        public TableColumn RaterId { get; private set; }
        public TableColumn Rating { get; private set; }
        public ReviewRatings()
        {
            ReviewMemberId = new MySqlColumn("review_member_id", false, "int", typeof(int), 10, this);
            ReviewBookId = new MySqlColumn("review_book_id", false, "int", typeof(int), 10, this);
            RaterId = new MySqlColumn("rater_id", false, "int", typeof(int), 10, this);
            Rating = new MySqlColumn("rating", false, "int", typeof(int), 10, this);
        }
    }

    public partial class ReviewRatingsRow : TableRow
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

    public partial class ReviewRatingsRepository : TableRepositoryMySql<ReviewRatingsRow, ReviewRatings>
    {
        private readonly MySqlLibraryContext ctx;

        public ReviewRatingsRepository(MySqlLibraryContext ctx)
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
                    placeholders.Add(ToLiteral(item.ReviewMemberId));
                    placeholders.Add(ToLiteral(item.ReviewBookId));
                    placeholders.Add(ToLiteral(item.RaterId));
                }
                if (item.Rating == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.Rating));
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
                    conditions.Add("review_member_id" + " = " + ToLiteral(item.ReviewMemberId));
                    conditions.Add("review_book_id" + " = " + ToLiteral(item.ReviewBookId));
                    conditions.Add("rater_id" + " = " + ToLiteral(item.RaterId));
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<ReviewRatings>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ReviewRatingsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(int, int, int), ReviewRatingsRow>(rows.Count);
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
            var tuples = new List<string>();
            var index = 1;

            for (var i = 0; i < rows.Count; i++)
            {
                var item = rows[i];
                var parts = new List<string>();

                parts.Add(ToLiteral(item.ReviewMemberId));
                parts.Add(ToLiteral(item.ReviewBookId));
                parts.Add(ToLiteral(item.RaterId));
                if (item.Rating == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.Rating));
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "review_member_id");
                    named.Add(parts[1] + " AS " + "review_book_id");
                    named.Add(parts[2] + " AS " + "rater_id");
                    named.Add(parts[3] + " AS " + "rating");
                    tuples.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    tuples.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var valuesClause = string.Join(" UNION ALL ", tuples);

            var affected = await Context.BuildQuery<ReviewRatings>((q, e) => q
                .Config(() => e.Alias = "t1")
                .Append($"UPDATE {e}")
                .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.ReviewMemberId} = t2.review_member_id AND {e.ReviewBookId} = t2.review_book_id AND {e.RaterId} = t2.rater_id")
                .Append($"SET {e.Rating} = t2.rating")
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (reload)
            {
                var reloadParameters = new Dictionary<string, object?>();
                var reloadParts = new List<string>();
                var reloadIndex = 1;
                foreach (var item in rows)
                {
                    var conditions = new List<string>();
                    var conditionIndex = 0;
                    conditions.Add("review_member_id" + " = " + ToLiteral(item.ReviewMemberId));
                    conditions.Add("review_book_id" + " = " + ToLiteral(item.ReviewBookId));
                    conditions.Add("rater_id" + " = " + ToLiteral(item.RaterId));
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<ReviewRatings>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ReviewRatingsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(int, int, int), ReviewRatingsRow>(rows.Count);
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

        protected override bool IsPrimaryKeySet(ReviewRatingsRow item)
        {
            return item.ReviewMemberId != default
                && item.ReviewBookId != default
                && item.RaterId != default;
        }
    }
}
