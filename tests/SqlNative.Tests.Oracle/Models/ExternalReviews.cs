using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models
{
    public partial class ExternalReviews : OracleTableStructure
    {
        public override string TableName { get; } = "external reviews";
        public override string QuotedTableName { get; } = "SQLNATIVE.\"external reviews\"";
        public override string Schema { get; } = "SQLNATIVE";
        public TableColumn SourceId { get; private set; }
        public TableColumn SourceType { get; private set; }
        public TableColumn Rating { get; private set; }
        public TableColumn Comment { get; private set; }
        public TableColumn CreatedAt { get; private set; }
        public ExternalReviews()
        {
            SourceId = new OracleColumn("SOURCE_ID", false, "VARCHAR2", typeof(string), 100, this);
            SourceType = new OracleColumn("SOURCE_TYPE", false, "VARCHAR2", typeof(string), 100, this);
            Rating = new OracleColumn("RATING", false, "NUMBER", typeof(decimal), 0, this);
            Comment = new OracleColumn("COMMENT", true, "NCLOB", typeof(string), 0, this);
            CreatedAt = new OracleColumn("CREATED_AT", false, "TIMESTAMP(6)", typeof(DateTime), 0, this);
        }
    }

    public partial class ExternalReviewsRow : TableRow
    {
        public string SourceId { get; set; } = null!;
        public string SourceType { get; set; } = null!;
        public decimal? Rating { get; set; }
        public string? Comment { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "SOURCE_ID"),
            SafeGetOrdinal(reader, "SOURCE_TYPE"),
            SafeGetOrdinal(reader, "RATING"),
            SafeGetOrdinal(reader, "COMMENT"),
            SafeGetOrdinal(reader, "CREATED_AT")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) SourceId = reader.GetString(orders[0]);
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) SourceType = reader.GetString(orders[1]);
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Rating = Convert.ToDecimal(reader.GetValue(orders[2]));
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Comment = reader.GetString(orders[3]);
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) CreatedAt = Convert.ToDateTime(reader.GetValue(orders[4]));
        }
    }

    public partial class ExternalReviewsRepository : TableRepositoryOracle<ExternalReviewsRow, ExternalReviews>
    {
        private readonly OracleLibraryContext ctx;

        public ExternalReviewsRepository(OracleLibraryContext ctx)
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
                var pSourceId = ":p" + (index + conditionIndex++);
                parameters[pSourceId] = item.SourceId;
                conditions.Add("SOURCE_ID" + " = " + pSourceId);
                var pSourceType = ":p" + (index + conditionIndex++);
                parameters[pSourceType] = item.SourceType;
                conditions.Add("SOURCE_TYPE" + " = " + pSourceType);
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
                        var p0 = ":p" + index++;
                        parameters[p0] = item.SourceId;
                        placeholders.Add(p0);
                    }
                    if (item.SourceType == null)
                    {
                        placeholders.Add("NULL");
                    }
                    else
                    {
                        var p1 = ":p" + index++;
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
                    var p3 = ":p" + index++;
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
                    var pSourceId = ":p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceId] = item.SourceId;
                    conditions.Add("SOURCE_ID" + " = " + pSourceId);
                    var pSourceType = ":p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceType] = item.SourceType;
                    conditions.Add("SOURCE_TYPE" + " = " + pSourceType);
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
            var selects = new List<string>();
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
                    var p0 = ":p" + index++;
                    parameters[p0] = item.SourceId;
                    parts.Add(p0);
                }
                if (item.SourceType == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p1 = ":p" + index++;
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
                    var p3 = ":p" + index++;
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
                    named.Add(parts[0] + " AS " + "SOURCE_ID");
                    named.Add(parts[1] + " AS " + "SOURCE_TYPE");
                    named.Add(parts[2] + " AS " + "RATING");
                    named.Add(parts[3] + " AS " + "\"COMMENT\"");
                    named.Add(parts[4] + " AS " + "CREATED_AT");
                    selects.Add("SELECT " + string.Join(", ", named) + " FROM dual");
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts) + " FROM dual");
                }
            }

            var sourceRows = string.Join(" UNION ALL ", selects);

            var affected = await Context.BuildQuery<ExternalReviews>((q, e) => q
                .Append($"MERGE INTO {e}")
                .Append($"USING (" + sourceRows + ") t2")
                .Append($"ON ({e.SourceId} = t2.SOURCE_ID AND {e.SourceType} = t2.SOURCE_TYPE)")
                .Append("WHEN MATCHED THEN")
                .Append($"UPDATE SET {e.Rating} = t2.RATING, {e.Comment} = t2.\"COMMENT\", {e.CreatedAt} = t2.CREATED_AT")
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (!reload)
            {
                return affected;
            }

            var reloadParameters = new Dictionary<string, object?>();
            var reloadParts = new List<string>();
            var reloadIndex = 1;
            foreach (var item in rows)
            {
                    var conditions = new List<string>();
                    var conditionIndex = 0;
                    var pSourceId = ":p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceId] = item.SourceId;
                    conditions.Add("SOURCE_ID" + " = " + pSourceId);
                    var pSourceType = ":p" + (reloadIndex + conditionIndex++);
                    reloadParameters[pSourceType] = item.SourceType;
                    conditions.Add("SOURCE_TYPE" + " = " + pSourceType);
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

            return affected;
        }

        protected override bool IsPrimaryKeySet(ExternalReviewsRow item)
        {
            return item.SourceId != null
                && item.SourceType != null;
        }
    }
}
