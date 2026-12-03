using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class Books : MySqlTableStructure
    {
        public override string TableName { get; } = "books";
        public override string QuotedTableName { get; } = "books";
        public TableColumn BookId { get; private set; }
        public TableColumn Title { get; private set; }
        public TableColumn Author { get; private set; }
        public TableColumn PublishYear { get; private set; }
        public TableColumn Publisher { get; private set; }
        public TableColumn BookPrice { get; private set; }
        public TableColumn BookEdition { get; private set; }
        public TableColumn BookAvailable { get; private set; }
        public TableColumn CoverImage { get; private set; }
        public TableColumn WeightKg { get; private set; }
        public TableColumn ExternalId { get; private set; }
        public TableColumn BookMetadata { get; private set; }
        public TableColumn Tags { get; private set; }
        public TableColumn LanguageCode { get; private set; }
        public TableColumn SummaryXml { get; private set; }
        public Books()
        {
            BookId = new MySqlColumn("book_id", false, "int", typeof(int), 10, this);
            Title = new MySqlColumn("title", false, "varchar(255)", typeof(string), 255, this);
            Author = new MySqlColumn("author", false, "varchar(255)", typeof(string), 255, this);
            PublishYear = new MySqlColumn("publish_year", false, "int", typeof(int), 10, this);
            Publisher = new MySqlColumn("publisher", false, "varchar(255)", typeof(string), 255, this);
            BookPrice = new MySqlColumn("Book Price", true, "decimal(10,2)", typeof(decimal), 10, this);
            BookEdition = new MySqlColumn("book-edition", true, "smallint", typeof(short), 5, this);
            BookAvailable = new MySqlColumn("BookAvailable", false, "tinyint(1)", typeof(bool), 3, this);
            CoverImage = new MySqlColumn("cover_image", false, "longblob", typeof(byte[]), 4294967295, this);
            WeightKg = new MySqlColumn("WEIGHT_KG", false, "float", typeof(float), 12, this);
            ExternalId = new MySqlColumn("externalId", false, "varchar(36)", typeof(string), 36, this);
            BookMetadata = new MySqlColumn("Book Metadata", true, "json", typeof(string), 0, this);
            Tags = new MySqlColumn("tags", false, "json", typeof(string), 0, this);
            LanguageCode = new MySqlColumn("language_code", false, "char(2)", typeof(string), 2, this);
            SummaryXml = new MySqlColumn("Summary XML", true, "longtext", typeof(string), 4294967295, this);
        }
    }

    public partial class BooksRow : TableRow
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string? Author { get; set; } = null!;
        public int? PublishYear { get; set; }
        public string? Publisher { get; set; } = null!;
        public decimal? BookPrice { get; set; }
        public short? BookEdition { get; set; }
        public bool? BookAvailable { get; set; }
        public byte[]? CoverImage { get; set; } = null!;
        public float? WeightKg { get; set; }
        public string? ExternalId { get; set; } = null!;
        public string? BookMetadata { get; set; } = null!;
        public string? Tags { get; set; } = null!;
        public string? LanguageCode { get; set; } = null!;
        public string? SummaryXml { get; set; } = null!;

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "book_id"),
            SafeGetOrdinal(reader, "title"),
            SafeGetOrdinal(reader, "author"),
            SafeGetOrdinal(reader, "publish_year"),
            SafeGetOrdinal(reader, "publisher"),
            SafeGetOrdinal(reader, "Book Price"),
            SafeGetOrdinal(reader, "book-edition"),
            SafeGetOrdinal(reader, "BookAvailable"),
            SafeGetOrdinal(reader, "cover_image"),
            SafeGetOrdinal(reader, "WEIGHT_KG"),
            SafeGetOrdinal(reader, "externalId"),
            SafeGetOrdinal(reader, "Book Metadata"),
            SafeGetOrdinal(reader, "tags"),
            SafeGetOrdinal(reader, "language_code"),
            SafeGetOrdinal(reader, "Summary XML")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) BookId = Convert.ToInt32(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) Title = reader.GetString(orders[1]);
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Author = reader.GetString(orders[2]);
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) PublishYear = Convert.ToInt32(reader.GetValue(orders[3]));
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) Publisher = reader.GetString(orders[4]);
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) BookPrice = Convert.ToDecimal(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) BookEdition = Convert.ToInt16(reader.GetValue(orders[6]));
            if (orders[7] != -1 && !reader.IsDBNull(orders[7])) BookAvailable = Convert.ToBoolean(reader.GetValue(orders[7]));
            if (orders[8] != -1 && !reader.IsDBNull(orders[8])) CoverImage = (byte[])reader.GetValue(orders[8]);
            if (orders[9] != -1 && !reader.IsDBNull(orders[9])) WeightKg = Convert.ToSingle(reader.GetValue(orders[9]));
            if (orders[10] != -1 && !reader.IsDBNull(orders[10])) ExternalId = reader.GetString(orders[10]);
            if (orders[11] != -1 && !reader.IsDBNull(orders[11])) BookMetadata = reader.GetString(orders[11]);
            if (orders[12] != -1 && !reader.IsDBNull(orders[12])) Tags = reader.GetString(orders[12]);
            if (orders[13] != -1 && !reader.IsDBNull(orders[13])) LanguageCode = reader.GetString(orders[13]);
            if (orders[14] != -1 && !reader.IsDBNull(orders[14])) SummaryXml = reader.GetString(orders[14]);
        }
    }

    public partial class BooksRepository : TableRepositoryMySql<BooksRow, Books>
    {
        private readonly MySqlLibraryContext ctx;

        public BooksRepository(MySqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<BooksRow> rows, CancellationToken ct = default)
        {
            if (rows == null || rows.Count == 0)
            {
                return Task.FromResult(0);
            }

            var keys = new List<string>();
            foreach (var item in rows)
            {
                keys.Add(ToLiteral(item.BookId));
            }

            return Context.BuildQuery<Books>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE {e.BookId} IN (" + string.Join(", ", keys) + ")")
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<BooksRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
        {
            if (rows == null || rows.Count == 0)
            {
                return 0;
            }

            var skipPrimaryKey = options == OperationOptions.SkipPrimaryKey || options == OperationOptions.LoadAndSkip;
            var loadRecord = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;

            if (loadRecord)
            {
                foreach (var item in rows)
                {
                    var insertParameters = new Dictionary<string, object?>();
                    var values = new List<string>();
                    var insertIndex = 1;

                    if (!skipPrimaryKey)
                    {
                        values.Add(ToLiteral(item.BookId));
                    }

                    if (item.Title == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p1 = "@p" + insertIndex++;
                        insertParameters[p1] = item.Title;
                        values.Add(p1);
                    }
                    if (item.Author == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p2 = "@p" + insertIndex++;
                        insertParameters[p2] = item.Author;
                        values.Add(p2);
                    }
                    if (item.PublishYear == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        values.Add(ToLiteral(item.PublishYear));
                    }
                    if (item.Publisher == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p4 = "@p" + insertIndex++;
                        insertParameters[p4] = item.Publisher;
                        values.Add(p4);
                    }
                    if (item.BookPrice == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        values.Add(ToLiteral(item.BookPrice));
                    }
                    if (item.BookEdition == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        values.Add(ToLiteral(item.BookEdition));
                    }
                    if (item.BookAvailable == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        values.Add(ToLiteral(item.BookAvailable));
                    }
                    if (item.CoverImage == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p8 = "@p" + insertIndex++;
                        insertParameters[p8] = item.CoverImage;
                        values.Add(p8);
                    }
                    if (item.WeightKg == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        values.Add(ToLiteral(item.WeightKg));
                    }
                    if (item.ExternalId == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p10 = "@p" + insertIndex++;
                        insertParameters[p10] = item.ExternalId;
                        values.Add(p10);
                    }
                    if (item.BookMetadata == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p11 = "@p" + insertIndex++;
                        insertParameters[p11] = item.BookMetadata;
                        values.Add(p11);
                    }
                    if (item.Tags == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p12 = "@p" + insertIndex++;
                        insertParameters[p12] = item.Tags;
                        values.Add(p12);
                    }
                    if (item.LanguageCode == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p13 = "@p" + insertIndex++;
                        insertParameters[p13] = item.LanguageCode;
                        values.Add(p13);
                    }
                    if (item.SummaryXml == null)
                    {
                        values.Add("NULL");
                    }
                    else
                    {
                        var p14 = "@p" + insertIndex++;
                        insertParameters[p14] = item.SummaryXml;
                        values.Add(p14);
                    }

                    await Context.BuildQuery<Books>((q, e) => q
                        .Config(() => e.DisableAlias = true)
                        .Append($"INSERT INTO {e}")
                        .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
                        .Append("VALUES (" + string.Join(", ", values) + ")")
                        .AddParameters(insertParameters)
                        ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

                    var loaded = await SelectAsync(t => $"{t.BookId} = {(skipPrimaryKey ? "LAST_INSERT_ID()" : ToLiteral(item.BookId))}", null, ct).ConfigureAwait(false);
                    if (loaded.Count > 0)
                    {
                        var source = loaded[0];
                item.BookId = source.BookId;
                item.Title = source.Title;
                item.Author = source.Author;
                item.PublishYear = source.PublishYear;
                item.Publisher = source.Publisher;
                item.BookPrice = source.BookPrice;
                item.BookEdition = source.BookEdition;
                item.BookAvailable = source.BookAvailable;
                item.CoverImage = source.CoverImage;
                item.WeightKg = source.WeightKg;
                item.ExternalId = source.ExternalId;
                item.BookMetadata = source.BookMetadata;
                item.Tags = source.Tags;
                item.LanguageCode = source.LanguageCode;
                item.SummaryXml = source.SummaryXml;
                    }
                }

                return rows.Count;
            }

            var parameters = new Dictionary<string, object?>();
            var tuples = new List<string>();
            var index = 1;

            foreach (var item in rows)
            {
                var placeholders = new List<string>();
                if (!skipPrimaryKey)
                {
                    placeholders.Add(ToLiteral(item.BookId));
                }

                if (item.Title == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p1 = "@p" + index++;
                    parameters[p1] = item.Title;
                    placeholders.Add(p1);
                }
                if (item.Author == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p2 = "@p" + index++;
                    parameters[p2] = item.Author;
                    placeholders.Add(p2);
                }
                if (item.PublishYear == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.PublishYear));
                }
                if (item.Publisher == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p4 = "@p" + index++;
                    parameters[p4] = item.Publisher;
                    placeholders.Add(p4);
                }
                if (item.BookPrice == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.BookPrice));
                }
                if (item.BookEdition == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.BookEdition));
                }
                if (item.BookAvailable == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.BookAvailable));
                }
                if (item.CoverImage == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p8 = "@p" + index++;
                    parameters[p8] = item.CoverImage;
                    placeholders.Add(p8);
                }
                if (item.WeightKg == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.WeightKg));
                }
                if (item.ExternalId == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p10 = "@p" + index++;
                    parameters[p10] = item.ExternalId;
                    placeholders.Add(p10);
                }
                if (item.BookMetadata == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p11 = "@p" + index++;
                    parameters[p11] = item.BookMetadata;
                    placeholders.Add(p11);
                }
                if (item.Tags == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p12 = "@p" + index++;
                    parameters[p12] = item.Tags;
                    placeholders.Add(p12);
                }
                if (item.LanguageCode == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p13 = "@p" + index++;
                    parameters[p13] = item.LanguageCode;
                    placeholders.Add(p13);
                }
                if (item.SummaryXml == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p14 = "@p" + index++;
                    parameters[p14] = item.SummaryXml;
                    placeholders.Add(p14);
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            return await Context.BuildQuery<Books>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        public override async Task<int> UpdateAsync(List<BooksRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

                parts.Add(ToLiteral(item.BookId));
                if (item.Title == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p1 = "@p" + index++;
                    parameters[p1] = item.Title;
                    parts.Add(p1);
                }
                if (item.Author == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p2 = "@p" + index++;
                    parameters[p2] = item.Author;
                    parts.Add(p2);
                }
                if (item.PublishYear == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.PublishYear));
                }
                if (item.Publisher == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p4 = "@p" + index++;
                    parameters[p4] = item.Publisher;
                    parts.Add(p4);
                }
                if (item.BookPrice == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.BookPrice));
                }
                if (item.BookEdition == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.BookEdition));
                }
                if (item.BookAvailable == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.BookAvailable));
                }
                if (item.CoverImage == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p8 = "@p" + index++;
                    parameters[p8] = item.CoverImage;
                    parts.Add(p8);
                }
                if (item.WeightKg == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    parts.Add(ToLiteral(item.WeightKg));
                }
                if (item.ExternalId == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p10 = "@p" + index++;
                    parameters[p10] = item.ExternalId;
                    parts.Add(p10);
                }
                if (item.BookMetadata == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p11 = "@p" + index++;
                    parameters[p11] = item.BookMetadata;
                    parts.Add(p11);
                }
                if (item.Tags == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p12 = "@p" + index++;
                    parameters[p12] = item.Tags;
                    parts.Add(p12);
                }
                if (item.LanguageCode == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p13 = "@p" + index++;
                    parameters[p13] = item.LanguageCode;
                    parts.Add(p13);
                }
                if (item.SummaryXml == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p14 = "@p" + index++;
                    parameters[p14] = item.SummaryXml;
                    parts.Add(p14);
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "book_id");
                    named.Add(parts[1] + " AS " + "title");
                    named.Add(parts[2] + " AS " + "author");
                    named.Add(parts[3] + " AS " + "publish_year");
                    named.Add(parts[4] + " AS " + "publisher");
                    named.Add(parts[5] + " AS " + "`Book Price`");
                    named.Add(parts[6] + " AS " + "`book-edition`");
                    named.Add(parts[7] + " AS " + "BookAvailable");
                    named.Add(parts[8] + " AS " + "cover_image");
                    named.Add(parts[9] + " AS " + "WEIGHT_KG");
                    named.Add(parts[10] + " AS " + "externalId");
                    named.Add(parts[11] + " AS " + "`Book Metadata`");
                    named.Add(parts[12] + " AS " + "tags");
                    named.Add(parts[13] + " AS " + "language_code");
                    named.Add(parts[14] + " AS " + "`Summary XML`");
                    tuples.Add("SELECT " + string.Join(", ", named));
                }
                else
                {
                    tuples.Add("SELECT " + string.Join(", ", parts));
                }
            }

            var valuesClause = string.Join(" UNION ALL ", tuples);

            var affected = await Context.BuildQuery<Books>((q, e) => q
                .Config(() => e.Alias = "t1")
                .Append($"UPDATE {e}")
                .Append($"INNER JOIN (" + valuesClause + $") AS t2 ON {e.BookId} = t2.book_id")
                .Append($"SET {e.Title} = t2.title, {e.Author} = t2.author, {e.PublishYear} = t2.publish_year, {e.Publisher} = t2.publisher, {e.BookPrice} = t2.`Book Price`, {e.BookEdition} = t2.`book-edition`, {e.BookAvailable} = t2.BookAvailable, {e.CoverImage} = t2.cover_image, {e.WeightKg} = t2.WEIGHT_KG, {e.ExternalId} = t2.externalId, {e.BookMetadata} = t2.`Book Metadata`, {e.Tags} = t2.tags, {e.LanguageCode} = t2.language_code, {e.SummaryXml} = t2.`Summary XML`")
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (reload)
            {
                var reloadParameters = new Dictionary<string, object?>();
                var reloadParts = new List<string>();
                var reloadIndex = 1;
                foreach (var item in rows)
                {
                    reloadParts.Add(ToLiteral(item.BookId));
                }

                var loaded = await Context.BuildQuery<Books>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE {e.BookId} IN (" + string.Join(", ", reloadParts) + ")")
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<BooksRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<int, BooksRow>(rows.Count);
                foreach (var src in loaded)
                {
                    byKey[src.BookId] = src;
                }

                foreach (var item in rows)
                {
                    if (byKey.TryGetValue(item.BookId, out var source))
                    {
                item.BookId = source.BookId;
                item.Title = source.Title;
                item.Author = source.Author;
                item.PublishYear = source.PublishYear;
                item.Publisher = source.Publisher;
                item.BookPrice = source.BookPrice;
                item.BookEdition = source.BookEdition;
                item.BookAvailable = source.BookAvailable;
                item.CoverImage = source.CoverImage;
                item.WeightKg = source.WeightKg;
                item.ExternalId = source.ExternalId;
                item.BookMetadata = source.BookMetadata;
                item.Tags = source.Tags;
                item.LanguageCode = source.LanguageCode;
                item.SummaryXml = source.SummaryXml;
                    }
                }
            }

            return affected;
        }

        protected override bool IsPrimaryKeySet(BooksRow item)
        {
            return item.BookId != default;
        }
    }
}
