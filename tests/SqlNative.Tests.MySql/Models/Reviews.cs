using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class Reviews : MySqlTableStructure
    {
        public override string TableName { get; } = "reviews";
        public override string QuotedTableName { get; } = "reviews";
        public TableColumn MemberId { get; private set; }
        public TableColumn BookId { get; private set; }
        public TableColumn Rating { get; private set; }
        public TableColumn Comment { get; private set; }
        public TableColumn CreatedAt { get; private set; }
        public TableColumn UpdatedAt { get; private set; }
        public TableColumn HelpfulFlags { get; private set; }
        public Reviews()
        {
            MemberId = new MySqlColumn("member_id", false, "int", typeof(int), 10, this);
            BookId = new MySqlColumn("book_id", false, "int", typeof(int), 10, this);
            Rating = new MySqlColumn("rating", false, "int", typeof(int), 10, this);
            Comment = new MySqlColumn("comment", false, "text", typeof(string), 65535, this);
            CreatedAt = new MySqlColumn("created_at", false, "timestamp", typeof(DateTime), 0, this);
            UpdatedAt = new MySqlColumn("Updated At", true, "timestamp", typeof(DateTime), 0, this);
            HelpfulFlags = new MySqlColumn("Helpful Flags", true, "bit(3)", typeof(ulong), 3, this);
        }
    }

    public partial class ReviewsRow : TableRow
    {
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ulong? HelpfulFlags { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "member_id"),
            SafeGetOrdinal(reader, "book_id"),
            SafeGetOrdinal(reader, "rating"),
            SafeGetOrdinal(reader, "comment"),
            SafeGetOrdinal(reader, "created_at"),
            SafeGetOrdinal(reader, "Updated At"),
            SafeGetOrdinal(reader, "Helpful Flags")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) MemberId = Convert.ToInt32(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) BookId = Convert.ToInt32(reader.GetValue(orders[1]));
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Rating = Convert.ToInt32(reader.GetValue(orders[2]));
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) Comment = reader.GetString(orders[3]);
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) CreatedAt = Convert.ToDateTime(reader.GetValue(orders[4]));
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) UpdatedAt = Convert.ToDateTime(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) HelpfulFlags = Convert.ToUInt64(reader.GetValue(orders[6]));
        }
    }

    public partial class ReviewsRepository : TableRepositoryMySql<ReviewsRow, Reviews>
    {
        private readonly MySqlLibraryContext ctx;

        public ReviewsRepository(MySqlLibraryContext ctx)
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
                var pMemberId = "@p" + (index + conditionIndex++);
                parameters[pMemberId] = item.MemberId;
                conditions.Add("member_id" + " = " + pMemberId);
                var pBookId = "@p" + (index + conditionIndex++);
                parameters[pBookId] = item.BookId;
                conditions.Add("book_id" + " = " + pBookId);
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
                    placeholders.Add(ToLiteral(item.MemberId));
                    placeholders.Add(ToLiteral(item.BookId));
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
                if (item.UpdatedAt == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.UpdatedAt));
                }
                if (item.HelpfulFlags == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.HelpfulFlags));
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
                    conditions.Add("member_id" + " = " + ToLiteral(item.MemberId));
                    conditions.Add("book_id" + " = " + ToLiteral(item.BookId));
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<Reviews>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ReviewsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(int, int), ReviewsRow>(rows.Count);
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
            var tuples = new List<string>();
            var index = 1;

            for (var i = 0; i < rows.Count; i++)
            {
                var item = rows[i];
                var parts = new List<string>();

                parts.Add(ToLiteral(item.MemberId));
                parts.Add(ToLiteral(item.BookId));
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
                if (item.UpdatedAt == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.UpdatedAt));
                }
                if (item.HelpfulFlags == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.HelpfulFlags));
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "member_id");
                    named.Add(parts[1] + " AS " + "book_id");
                    named.Add(parts[2] + " AS " + "rating");
                    named.Add(parts[3] + " AS " + "comment");
                    named.Add(parts[4] + " AS " + "created_at");
                    named.Add(parts[5] + " AS " + "`Updated At`");
                    named.Add(parts[6] + " AS " + "`Helpful Flags`");
                    tuples.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    tuples.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var valuesClause = string.Join(" UNION ALL ", tuples);

            var affected = await Context.BuildQuery<Reviews>((q, e) => q
                .Config(() => e.Alias = "t1")
                .Append($"UPDATE {e}")
                .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.MemberId} = t2.member_id AND {e.BookId} = t2.book_id")
                .Append($"SET {e.Rating} = t2.rating, {e.Comment} = t2.comment, {e.CreatedAt} = t2.created_at, {e.UpdatedAt} = t2.`Updated At`, {e.HelpfulFlags} = t2.`Helpful Flags`")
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
                    conditions.Add("member_id" + " = " + ToLiteral(item.MemberId));
                    conditions.Add("book_id" + " = " + ToLiteral(item.BookId));
                    reloadIndex += conditionIndex;
                    reloadParts.Add("(" + string.Join(" AND ", conditions) + ")");
                }

                var loaded = await Context.BuildQuery<Reviews>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE " + string.Join(" OR ", reloadParts))
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<ReviewsRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<(int, int), ReviewsRow>(rows.Count);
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

        protected override bool IsPrimaryKeySet(ReviewsRow item)
        {
            return item.MemberId != default
                && item.BookId != default;
        }
    }
}
