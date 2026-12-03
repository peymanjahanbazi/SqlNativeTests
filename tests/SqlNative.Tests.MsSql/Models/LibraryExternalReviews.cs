using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models
{
    public partial class LibraryExternalReviews : MsSqlTableStructure
    {
        public override string TableName { get; } = "external reviews";
        public override string QuotedTableName { get; } = "library.[external reviews]";
        public override string Schema { get; } = "library";
        public TableColumn SourceId { get; private set; }
        public TableColumn SourceType { get; private set; }
        public TableColumn Rating { get; private set; }
        public TableColumn Comment { get; private set; }
        public TableColumn CreatedAt { get; private set; }
        public LibraryExternalReviews()
        {
            SourceId = new MsSqlColumn("source_id", false, "varchar", typeof(string), 100, this);
            SourceType = new MsSqlColumn("source_type", false, "varchar", typeof(string), 100, this);
            Rating = new MsSqlColumn("rating", false, "int", typeof(int), 10, this);
            Comment = new MsSqlColumn("comment", false, "nvarchar", typeof(string), -1, this);
            CreatedAt = new MsSqlColumn("created_at", false, "datetime2", typeof(DateTime), 0, this);
        }
    }

    public partial class LibraryExternalReviewsRow : TableRow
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

    public partial class LibraryExternalReviewsRepository : TableRepositoryMsSql<LibraryExternalReviewsRow, LibraryExternalReviews>
    {
        private readonly MsSqlLibraryContext ctx;

        public LibraryExternalReviewsRepository(MsSqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<LibraryExternalReviewsRow> rows, CancellationToken ct = default)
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

            return Context.BuildQuery<LibraryExternalReviews>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE " + string.Join(" OR ", keys))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<LibraryExternalReviewsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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

            if (loadRecord)
            {
                var loaded = await Context.BuildQuery<LibraryExternalReviews>((q, e) => q
                    .Config(() => e.DisableAlias = true)
                    .Append($"INSERT INTO {e}")
                    .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}" : $"{e.SourceId}, {e.SourceType}, {e.Rating}, {e.Comment}, {e.CreatedAt}")})")
                    .Append("OUTPUT INSERTED.*")
                    .Append("VALUES " + string.Join(", ", tuples))
                    .AddParameters(parameters)
                    ).ExecuteAsync<LibraryExternalReviewsRow>(ct).ConfigureAwait(false);

                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source = loaded[i];
                    var row = rows[i];
                    row.SourceId = source.SourceId;
                    row.SourceType = source.SourceType;
                    row.Rating = source.Rating;
                    row.Comment = source.Comment;
                    row.CreatedAt = source.CreatedAt;
                }

                return loaded.Count;
            }

            return await Context.BuildQuery<LibraryExternalReviews>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}" : $"{e.SourceId}, {e.SourceType}, {e.Rating}, {e.Comment}, {e.CreatedAt}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        public override async Task<int> UpdateAsync(List<LibraryExternalReviewsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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
                    selects.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var source = string.Join(" UNION ALL ", selects);

            // SQL Server does not support UPDATE ... JOIN. The statement is written as
            // UPDATE <alias> SET ... FROM <table> AS <alias> JOIN (<source>) AS t2 ON ...,
            // and the OUTPUT clause has to sit between SET and FROM.
            var query = Context.BuildQuery<LibraryExternalReviews>((q, e) => q
                .Append($"UPDATE {e.Alias}")
                .Append($"SET {e.Rating} = t2.rating, {e.Comment} = t2.comment, {e.CreatedAt} = t2.created_at")
                .AppendIf(reload, "OUTPUT INSERTED.*")
                .Append($"FROM {e}")
                .Append($"INNER JOIN ({source}) AS t2 ON {e.SourceId} = t2.source_id AND {e.SourceType} = t2.source_type")
                .AddParameters(parameters)
                );

            if (reload)
            {
                var loaded = await query.ExecuteAsync<LibraryExternalReviewsRow>(ct).ConfigureAwait(false);
                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source2 = loaded[i];
                    var item = rows[i];
                item.SourceId = source2.SourceId;
                item.SourceType = source2.SourceType;
                item.Rating = source2.Rating;
                item.Comment = source2.Comment;
                item.CreatedAt = source2.CreatedAt;
                }
                return loaded.Count;
            }

            return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        protected override bool IsPrimaryKeySet(LibraryExternalReviewsRow item)
        {
            return item.SourceId != null
                && item.SourceType != null;
        }
    }
}
