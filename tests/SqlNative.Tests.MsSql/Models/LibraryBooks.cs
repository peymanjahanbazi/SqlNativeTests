using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models
{
    public partial class LibraryBooks : MsSqlTableStructure
    {
        public override string TableName { get; } = "books";
        public override string QuotedTableName { get; } = "library.books";
        public override string Schema { get; } = "library";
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
        public LibraryBooks()
        {
            BookId = new MsSqlColumn("book_id", false, "int", typeof(int), 10, this);
            Title = new MsSqlColumn("title", false, "varchar", typeof(string), 255, this);
            Author = new MsSqlColumn("author", false, "varchar", typeof(string), 255, this);
            PublishYear = new MsSqlColumn("publish_year", false, "int", typeof(int), 10, this);
            Publisher = new MsSqlColumn("publisher", false, "varchar", typeof(string), 255, this);
            BookPrice = new MsSqlColumn("Book Price", true, "decimal", typeof(decimal), 10, this);
            BookEdition = new MsSqlColumn("book-edition", true, "smallint", typeof(short), 5, this);
            BookAvailable = new MsSqlColumn("BookAvailable", false, "bit", typeof(bool), 0, this);
            CoverImage = new MsSqlColumn("cover_image", false, "varbinary", typeof(byte[]), -1, this);
            WeightKg = new MsSqlColumn("WEIGHT_KG", false, "real", typeof(float), 24, this);
            ExternalId = new MsSqlColumn("externalId", false, "uniqueidentifier", typeof(Guid), 0, this);
            BookMetadata = new MsSqlColumn("Book Metadata", true, "nvarchar", typeof(string), -1, this);
            Tags = new MsSqlColumn("tags", false, "nvarchar", typeof(string), -1, this);
            LanguageCode = new MsSqlColumn("language_code", false, "char", typeof(string), 2, this);
            SummaryXml = new MsSqlColumn("Summary XML", true, "xml", typeof(string), -1, this);
        }
    }

    public partial class LibraryBooksRow : TableRow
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
        public Guid ExternalId { get; set; }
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
            if (orders[10] != -1 && !reader.IsDBNull(orders[10])) ExternalId = reader.GetGuid(orders[10]);
            if (orders[11] != -1 && !reader.IsDBNull(orders[11])) BookMetadata = reader.GetString(orders[11]);
            if (orders[12] != -1 && !reader.IsDBNull(orders[12])) Tags = reader.GetString(orders[12]);
            if (orders[13] != -1 && !reader.IsDBNull(orders[13])) LanguageCode = reader.GetString(orders[13]);
            if (orders[14] != -1 && !reader.IsDBNull(orders[14])) SummaryXml = reader.GetString(orders[14]);
        }
    }

    public partial class LibraryBooksRepository : TableRepositoryMsSql<LibraryBooksRow, LibraryBooks>
    {
        private readonly MsSqlLibraryContext ctx;

        public LibraryBooksRepository(MsSqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<LibraryBooksRow> rows, CancellationToken ct = default)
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

            return Context.BuildQuery<LibraryBooks>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"DELETE FROM {e}")
                .Append($"WHERE {e.BookId} IN (" + string.Join(", ", keys) + ")")
                ).ExecuteNonQueryAsync(ct);
        }

        public override async Task<int> InsertAsync(List<LibraryBooksRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                placeholders.Add(ToLiteral(item.ExternalId));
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

            if (loadRecord)
            {
                var loaded = await Context.BuildQuery<LibraryBooks>((q, e) => q
                    .Config(() => e.DisableAlias = true)
                    .Append($"INSERT INTO {e}")
                    .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
                    .Append("OUTPUT INSERTED.*")
                    .Append("VALUES " + string.Join(", ", tuples))
                    .AddParameters(parameters)
                    ).ExecuteAsync<LibraryBooksRow>(ct).ConfigureAwait(false);

                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source = loaded[i];
                    var row = rows[i];
                    row.BookId = source.BookId;
                    row.Title = source.Title;
                    row.Author = source.Author;
                    row.PublishYear = source.PublishYear;
                    row.Publisher = source.Publisher;
                    row.BookPrice = source.BookPrice;
                    row.BookEdition = source.BookEdition;
                    row.BookAvailable = source.BookAvailable;
                    row.CoverImage = source.CoverImage;
                    row.WeightKg = source.WeightKg;
                    row.ExternalId = source.ExternalId;
                    row.BookMetadata = source.BookMetadata;
                    row.Tags = source.Tags;
                    row.LanguageCode = source.LanguageCode;
                    row.SummaryXml = source.SummaryXml;
                }

                return loaded.Count;
            }

            return await Context.BuildQuery<LibraryBooks>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        public override async Task<int> UpdateAsync(List<LibraryBooksRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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
                parts.Add(ToLiteral(item.ExternalId));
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
                    named.Add(parts[5] + " AS " + "[Book Price]");
                    named.Add(parts[6] + " AS " + "[book-edition]");
                    named.Add(parts[7] + " AS " + "BookAvailable");
                    named.Add(parts[8] + " AS " + "cover_image");
                    named.Add(parts[9] + " AS " + "WEIGHT_KG");
                    named.Add(parts[10] + " AS " + "externalId");
                    named.Add(parts[11] + " AS " + "[Book Metadata]");
                    named.Add(parts[12] + " AS " + "tags");
                    named.Add(parts[13] + " AS " + "language_code");
                    named.Add(parts[14] + " AS " + "[Summary XML]");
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
            var query = Context.BuildQuery<LibraryBooks>((q, e) => q
                .Append($"UPDATE {e.Alias}")
                .Append($"SET {e.Title} = t2.title, {e.Author} = t2.author, {e.PublishYear} = t2.publish_year, {e.Publisher} = t2.publisher, {e.BookPrice} = t2.[Book Price], {e.BookEdition} = t2.[book-edition], {e.BookAvailable} = t2.BookAvailable, {e.CoverImage} = t2.cover_image, {e.WeightKg} = t2.WEIGHT_KG, {e.ExternalId} = t2.externalId, {e.BookMetadata} = t2.[Book Metadata], {e.Tags} = t2.tags, {e.LanguageCode} = t2.language_code, {e.SummaryXml} = t2.[Summary XML]")
                .AppendIf(reload, "OUTPUT INSERTED.*")
                .Append($"FROM {e}")
                .Append($"INNER JOIN ({source}) AS t2 ON {e.BookId} = t2.book_id")
                .AddParameters(parameters)
                );

            if (reload)
            {
                var loaded = await query.ExecuteAsync<LibraryBooksRow>(ct).ConfigureAwait(false);
                for (var i = 0; i < rows.Count && i < loaded.Count; i++)
                {
                    var source2 = loaded[i];
                    var item = rows[i];
                item.BookId = source2.BookId;
                item.Title = source2.Title;
                item.Author = source2.Author;
                item.PublishYear = source2.PublishYear;
                item.Publisher = source2.Publisher;
                item.BookPrice = source2.BookPrice;
                item.BookEdition = source2.BookEdition;
                item.BookAvailable = source2.BookAvailable;
                item.CoverImage = source2.CoverImage;
                item.WeightKg = source2.WeightKg;
                item.ExternalId = source2.ExternalId;
                item.BookMetadata = source2.BookMetadata;
                item.Tags = source2.Tags;
                item.LanguageCode = source2.LanguageCode;
                item.SummaryXml = source2.SummaryXml;
                }
                return loaded.Count;
            }

            return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }

        protected override bool IsPrimaryKeySet(LibraryBooksRow item)
        {
            return item.BookId != default;
        }
    }
}
