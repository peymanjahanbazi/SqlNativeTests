using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models
{
    public partial class Books : OracleTableStructure
    {
        public override string TableName { get; } = "BOOKS";
        public override string QuotedTableName { get; } = "SQLNATIVE.\"BOOKS\"";
        public override string Schema { get; } = "SQLNATIVE";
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
        public TableColumn Externalid { get; private set; }
        public TableColumn BookMetadata { get; private set; }
        public TableColumn Tags { get; private set; }
        public TableColumn LanguageCode { get; private set; }
        public TableColumn SummaryXml { get; private set; }
        public Books()
        {
            BookId = new OracleColumn("BOOK_ID", false, "NUMBER", typeof(decimal), 0, this);
            Title = new OracleColumn("TITLE", false, "VARCHAR2", typeof(string), 255, this);
            Author = new OracleColumn("AUTHOR", false, "VARCHAR2", typeof(string), 255, this);
            PublishYear = new OracleColumn("PUBLISH_YEAR", false, "NUMBER", typeof(decimal), 0, this);
            Publisher = new OracleColumn("PUBLISHER", false, "VARCHAR2", typeof(string), 255, this);
            BookPrice = new OracleColumn("Book Price", true, "NUMBER", typeof(decimal), 0, this);
            BookEdition = new OracleColumn("book-edition", true, "NUMBER", typeof(decimal), 0, this);
            BookAvailable = new OracleColumn("BookAvailable", true, "NUMBER", typeof(decimal), 0, this);
            CoverImage = new OracleColumn("COVER_IMAGE", false, "BLOB", typeof(byte[]), 0, this);
            WeightKg = new OracleColumn("WEIGHT_KG", false, "BINARY_FLOAT", typeof(float), 0, this);
            Externalid = new OracleColumn("EXTERNALID", false, "VARCHAR2", typeof(string), 36, this);
            BookMetadata = new OracleColumn("Book Metadata", true, "NCLOB", typeof(string), 0, this);
            Tags = new OracleColumn("TAGS", false, "NCLOB", typeof(string), 0, this);
            LanguageCode = new OracleColumn("LANGUAGE_CODE", false, "CHAR", typeof(string), 2, this);
            SummaryXml = new OracleColumn("Summary XML", true, "XMLTYPE", typeof(string), 0, this);
        }
    }

    public partial class BooksRow : TableRow
    {
        public decimal BookId { get; set; }
        public string Title { get; set; } = null!;
        public string? Author { get; set; } = null!;
        public decimal? PublishYear { get; set; }
        public string? Publisher { get; set; } = null!;
        public decimal? BookPrice { get; set; }
        public decimal? BookEdition { get; set; }
        public decimal? BookAvailable { get; set; }
        public byte[]? CoverImage { get; set; } = null!;
        public float? WeightKg { get; set; }
        public string? Externalid { get; set; } = null!;
        public string? BookMetadata { get; set; } = null!;
        public string? Tags { get; set; } = null!;
        public string? LanguageCode { get; set; } = null!;
        public string? SummaryXml { get; set; } = null!;

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "BOOK_ID"),
            SafeGetOrdinal(reader, "TITLE"),
            SafeGetOrdinal(reader, "AUTHOR"),
            SafeGetOrdinal(reader, "PUBLISH_YEAR"),
            SafeGetOrdinal(reader, "PUBLISHER"),
            SafeGetOrdinal(reader, "Book Price"),
            SafeGetOrdinal(reader, "book-edition"),
            SafeGetOrdinal(reader, "BookAvailable"),
            SafeGetOrdinal(reader, "COVER_IMAGE"),
            SafeGetOrdinal(reader, "WEIGHT_KG"),
            SafeGetOrdinal(reader, "EXTERNALID"),
            SafeGetOrdinal(reader, "Book Metadata"),
            SafeGetOrdinal(reader, "TAGS"),
            SafeGetOrdinal(reader, "LANGUAGE_CODE"),
            SafeGetOrdinal(reader, "Summary XML")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) BookId = Convert.ToDecimal(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) Title = reader.GetString(orders[1]);
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Author = reader.GetString(orders[2]);
            if (orders[3] != -1 && !reader.IsDBNull(orders[3])) PublishYear = Convert.ToDecimal(reader.GetValue(orders[3]));
            if (orders[4] != -1 && !reader.IsDBNull(orders[4])) Publisher = reader.GetString(orders[4]);
            if (orders[5] != -1 && !reader.IsDBNull(orders[5])) BookPrice = Convert.ToDecimal(reader.GetValue(orders[5]));
            if (orders[6] != -1 && !reader.IsDBNull(orders[6])) BookEdition = Convert.ToDecimal(reader.GetValue(orders[6]));
            if (orders[7] != -1 && !reader.IsDBNull(orders[7])) BookAvailable = Convert.ToDecimal(reader.GetValue(orders[7]));
            if (orders[8] != -1 && !reader.IsDBNull(orders[8])) CoverImage = (byte[])reader.GetValue(orders[8]);
            if (orders[9] != -1 && !reader.IsDBNull(orders[9])) WeightKg = Convert.ToSingle(reader.GetValue(orders[9]));
            if (orders[10] != -1 && !reader.IsDBNull(orders[10])) Externalid = reader.GetString(orders[10]);
            if (orders[11] != -1 && !reader.IsDBNull(orders[11])) BookMetadata = reader.GetString(orders[11]);
            if (orders[12] != -1 && !reader.IsDBNull(orders[12])) Tags = reader.GetString(orders[12]);
            if (orders[13] != -1 && !reader.IsDBNull(orders[13])) LanguageCode = reader.GetString(orders[13]);
            if (orders[14] != -1 && !reader.IsDBNull(orders[14])) SummaryXml = reader.GetString(orders[14]);
        }
    }

    public partial class BooksRepository : TableRepositoryOracle<BooksRow, Books>
    {
        private readonly OracleLibraryContext ctx;

        public BooksRepository(OracleLibraryContext ctx)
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
                    var p1 = ":p" + index++;
                    parameters[p1] = item.Title;
                    placeholders.Add(p1);
                }
                if (item.Author == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p2 = ":p" + index++;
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
                    var p4 = ":p" + index++;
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
                    var p8 = ":p" + index++;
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
                if (item.Externalid == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p10 = ":p" + index++;
                    parameters[p10] = item.Externalid;
                    placeholders.Add(p10);
                }
                if (item.BookMetadata == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p11 = ":p" + index++;
                    parameters[p11] = item.BookMetadata;
                    placeholders.Add(p11);
                }
                if (item.Tags == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p12 = ":p" + index++;
                    parameters[p12] = item.Tags;
                    placeholders.Add(p12);
                }
                if (item.LanguageCode == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p13 = ":p" + index++;
                    parameters[p13] = item.LanguageCode;
                    placeholders.Add(p13);
                }
                if (item.SummaryXml == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    var p14 = ":p" + index++;
                    parameters[p14] = item.SummaryXml;
                    placeholders.Add(p14);
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            var affected = await Context.BuildQuery<Books>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.Externalid}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.Externalid}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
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
                    reloadParts.Add(ToLiteral(item.BookId));
                }

                var loaded = await Context.BuildQuery<Books>((q, e) => q
                    .Append($"SELECT {e.Star}")
                    .Append($"FROM {e}")
                    .Append($"WHERE {e.BookId} IN (" + string.Join(", ", reloadParts) + ")")
                    .AddParameters(reloadParameters)
                ).ExecuteAsync<BooksRow>(ct).ConfigureAwait(false);

                var byKey = new Dictionary<decimal, BooksRow>(rows.Count);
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
                item.Externalid = source.Externalid;
                item.BookMetadata = source.BookMetadata;
                item.Tags = source.Tags;
                item.LanguageCode = source.LanguageCode;
                item.SummaryXml = source.SummaryXml;
                    }
                }
            }

            return affected;
        }

        public override async Task<int> UpdateAsync(List<BooksRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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
                    var p1 = ":p" + index++;
                    parameters[p1] = item.Title;
                    parts.Add(p1);
                }
                if (item.Author == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p2 = ":p" + index++;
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
                    var p4 = ":p" + index++;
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
                    var p8 = ":p" + index++;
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
                if (item.Externalid == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p10 = ":p" + index++;
                    parameters[p10] = item.Externalid;
                    parts.Add(p10);
                }
                if (item.BookMetadata == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p11 = ":p" + index++;
                    parameters[p11] = item.BookMetadata;
                    parts.Add(p11);
                }
                if (item.Tags == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p12 = ":p" + index++;
                    parameters[p12] = item.Tags;
                    parts.Add(p12);
                }
                if (item.LanguageCode == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p13 = ":p" + index++;
                    parameters[p13] = item.LanguageCode;
                    parts.Add(p13);
                }
                if (item.SummaryXml == null)
                {
                    parts.Add("NULL");
                }
                else
                {
                    var p14 = ":p" + index++;
                    parameters[p14] = item.SummaryXml;
                    parts.Add(p14);
                }

                // The first select declares the column names, the rest list the values only.
                if (i == 0)
                {
                    var named = new List<string>();
                    named.Add(parts[0] + " AS " + "BOOK_ID");
                    named.Add(parts[1] + " AS " + "TITLE");
                    named.Add(parts[2] + " AS " + "AUTHOR");
                    named.Add(parts[3] + " AS " + "PUBLISH_YEAR");
                    named.Add(parts[4] + " AS " + "PUBLISHER");
                    named.Add(parts[5] + " AS " + "\"Book Price\"");
                    named.Add(parts[6] + " AS " + "\"book-edition\"");
                    named.Add(parts[7] + " AS " + "\"BookAvailable\"");
                    named.Add(parts[8] + " AS " + "COVER_IMAGE");
                    named.Add(parts[9] + " AS " + "WEIGHT_KG");
                    named.Add(parts[10] + " AS " + "EXTERNALID");
                    named.Add(parts[11] + " AS " + "\"Book Metadata\"");
                    named.Add(parts[12] + " AS " + "TAGS");
                    named.Add(parts[13] + " AS " + "LANGUAGE_CODE");
                    named.Add(parts[14] + " AS " + "\"Summary XML\"");
                    selects.Add("SELECT " + string.Join(", ", named) + " FROM dual");
                }
                else
                {
                    selects.Add("SELECT " + string.Join(", ", parts) + " FROM dual");
                }
            }

            var sourceRows = string.Join(" UNION ALL ", selects);

            var affected = await Context.BuildQuery<Books>((q, e) => q
                .Append($"MERGE INTO {e}")
                .Append($"USING (" + sourceRows + ") t2")
                .Append($"ON ({e.BookId} = t2.BOOK_ID)")
                .Append("WHEN MATCHED THEN")
                .Append($"UPDATE SET {e.Title} = t2.TITLE, {e.Author} = t2.AUTHOR, {e.PublishYear} = t2.PUBLISH_YEAR, {e.Publisher} = t2.PUBLISHER, {e.BookPrice} = t2.\"Book Price\", {e.BookEdition} = t2.\"book-edition\", {e.BookAvailable} = t2.\"BookAvailable\", {e.CoverImage} = t2.COVER_IMAGE, {e.WeightKg} = t2.WEIGHT_KG, {e.Externalid} = t2.EXTERNALID, {e.BookMetadata} = t2.\"Book Metadata\", {e.Tags} = t2.TAGS, {e.LanguageCode} = t2.LANGUAGE_CODE, {e.SummaryXml} = t2.\"Summary XML\"")
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            if (!reload)
            {
                return affected;
            }

            var reloadParameters = new Dictionary<string, object?>();
            var reloadParts = new List<string>();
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

            var byKey = new Dictionary<decimal, BooksRow>(rows.Count);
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
                item.Externalid = source.Externalid;
                item.BookMetadata = source.BookMetadata;
                item.Tags = source.Tags;
                item.LanguageCode = source.LanguageCode;
                item.SummaryXml = source.SummaryXml;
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
