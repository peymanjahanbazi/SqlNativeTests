using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class ExternalReviews : MySqlTableStructure
    {
        public override string TableName { get; } = "external reviews";
        public override string QuotedTableName { get; } = "`external reviews`";
        public TableColumn SourceId { get; private set; }
        public TableColumn SourceType { get; private set; }
        public TableColumn Rating { get; private set; }
        public TableColumn Comment { get; private set; }
        public TableColumn CreatedAt { get; private set; }
        public ExternalReviews()
        {
            SourceId = new MySqlColumn("source_id", false, "varchar(100)", typeof(string), 100, this);
            SourceType = new MySqlColumn("source_type", false, "varchar(100)", typeof(string), 100, this);
            Rating = new MySqlColumn("rating", false, "int", typeof(int), 10, this);
            Comment = new MySqlColumn("comment", false, "text", typeof(string), 65535, this);
            CreatedAt = new MySqlColumn("created_at", false, "timestamp", typeof(DateTime), 0, this);
        }
    }

    public partial class ExternalReviewsRow : TableRow
    {
        public string SourceId { get; set; } = null!;
        public string SourceType { get; set; } = null!;
        public int? Rating { get; set; }
        public string? Comment { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "source_id"),
            SafeGetOrdinal(reader, "source_type"),
            SafeGetOrdinal(reader, "rating"),
            SafeGetOrdinal(reader, "comment"),
            SafeGetOrdinal(reader, "created_at")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) SourceId = reader.GetString(orders[0]);
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) SourceType = reader.GetString(orders[1]);
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Rating = Convert.ToInt32(reader.GetValue(orders[2]));
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Comment = reader.GetString(orders[3]);
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) CreatedAt = Convert.ToDateTime(reader.GetValue(orders[4]));
        }
    }

    public partial class ExternalReviewsRepository : TableRepositoryMySql<ExternalReviewsRow, ExternalReviews>
    {
        private readonly MySqlLibraryContext ctx;

        public ExternalReviewsRepository(MySqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<ExternalReviewsRow> rows, CancellationToken ct = default)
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
                var pSourceId = "@p" + (index + conditionIndex++);
                parameters[pSourceId] = item.SourceId;
                conditions.Add("source_id" + " = " + pSourceId);
                var pSourceType = "@p" + (index + conditionIndex++);
                parameters[pSourceType] = item.SourceType;
                conditions.Add("source_type" + " = " + pSourceType);
                index += conditionIndex;
                keys.Add("(" + string.Join(" AND ", conditions) + ")");
            }

            return Context.BuildQuery<ExternalReviews>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", keys))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<ExternalReviewsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                    if (item.SourceId == null)
                    {
                        placeholders.Add("NULL");
                    }
                    else
                    {
                        var p0 = "@p" + index++;
                        parameters[p0] = item.SourceId;
                        placeholders.Add(p0);
                    }
                    if (item.SourceType == null)
                    {
                        placeholders.Add("NULL");
                    }
                    else
                    {
                        var p1 = "@p" + index++;
                        parameters[p1] = item.SourceType;
                        placeholders.Add(p1);
                    }
                }
                if (item.Rating == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.Rating));
                }
                if (item.Comment == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p3 = "@p" + index++;
                    parameters[p3] = item.Comment;
                    placeholders.Add(p3);
                }
                if (item.CreatedAt == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.CreatedAt));
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            var affected = await Context.BuildQuery<ExternalReviews>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}" : $"{e.SourceId}, {e.SourceType}, {e.Rating}, {e.Comment}, {e.CreatedAt}")})")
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
                    var pSourceId = "@p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceId] = item.SourceId;
                    conditions.Add("source_id" + " = " + pSourceId);
                    var pSourceType = "@p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceType] = item.SourceType;
                    conditions.Add("source_type" + " = " + pSourceType);
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<ExternalReviews>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ExternalReviewsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(string, string), ExternalReviewsRow>(rows.Count);
                foreach (var src in loaded)
                {
                    byKey[(src.SourceId, src.SourceType)] = src;
                }

                foreach (var item in rows)
                {
                    if (byKey.TryGetValue((item.SourceId, item.SourceType), out var source))
                    {
                item.SourceId = source.SourceId;
                item.SourceType = source.SourceType;
                item.Rating = source.Rating;
                item.Comment = source.Comment;
                item.CreatedAt = source.CreatedAt;
                    }
                }
            }

            return affected;
        }

        public override async Task<int> UpdateAsync(List<ExternalReviewsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

                if (item.SourceId == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p0 = "@p" + index++;
                    parameters[p0] = item.SourceId;
                    parts.Add(p0);
                }
                if (item.SourceType == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p1 = "@p" + index++;
                    parameters[p1] = item.SourceType;
                    parts.Add(p1);
                }
                if (item.Rating == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.Rating));
                }
                if (item.Comment == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p3 = "@p" + index++;
                    parameters[p3] = item.Comment;
                    parts.Add(p3);
                }
                if (item.CreatedAt == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.CreatedAt));
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "source_id");
                    named.Add(parts[1] + " AS " + "source_type");
                    named.Add(parts[2] + " AS " + "rating");
                    named.Add(parts[3] + " AS " + "comment");
                    named.Add(parts[4] + " AS " + "created_at");
                    tuples.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    tuples.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var valuesClause = string.Join(" UNION ALL ", tuples);

            var affected = await Context.BuildQuery<ExternalReviews>((q, e) => q
                .Config(() => e.Alias = "t1")
                .Append($"UPDATE {e}")
                .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.SourceId} = t2.source_id AND {e.SourceType} = t2.source_type")
                .Append($"SET {e.Rating} = t2.rating, {e.Comment} = t2.comment, {e.CreatedAt} = t2.created_at")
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
                    var pSourceId = "@p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceId] = item.SourceId;
                    conditions.Add("source_id" + " = " + pSourceId);
                    var pSourceType = "@p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceType] = item.SourceType;
                    conditions.Add("source_type" + " = " + pSourceType);
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<ExternalReviews>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ExternalReviewsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(string, string), ExternalReviewsRow>(rows.Count);
                foreach (var src in loaded)
                {
                    byKey[(src.SourceId, src.SourceType)] = src;
                }

                foreach (var item in rows)
                {
                    if (byKey.TryGetValue((item.SourceId, item.SourceType), out var source))
                    {
                item.SourceId = source.SourceId;
                item.SourceType = source.SourceType;
                item.Rating = source.Rating;
                item.Comment = source.Comment;
                item.CreatedAt = source.CreatedAt;
                    }
                }
            }

            return affected;
        }

        protected override bool IsPrimaryKeySet(ExternalReviewsRow item)
        {
            return item.SourceId != null
                && item.SourceType != null;
        }
    }
}
