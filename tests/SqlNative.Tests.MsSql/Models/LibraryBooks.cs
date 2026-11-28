using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models;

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
    private readonly MsSqlContext ctx;

    public LibraryBooksRepository(MsSqlContext ctx)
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
        var parameters = new Dictionary<string, object?>();
        var index = 1;
        foreach (var item in rows)
        {
            var p = "@p" + index++;
            parameters[p] = item.BookId;
            keys.Add(p);
        }

        return Context.BuildQuery<LibraryBooks>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.BookId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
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
        var parameterTypes = new Dictionary<string, Type>();
        var tuples = new List<string>();
        var index = 1;

        foreach (var item in rows)
        {
            var placeholders = new List<string>();

            if (!skipPrimaryKey)
            {
                var p0 = "@p" + index++;
                parameters[p0] = item.BookId;
                parameterTypes[p0] = typeof(int);
                placeholders.Add(p0);
            }
            var p1 = "@p" + index++;
            parameters[p1] = item.Title;
            parameterTypes[p1] = typeof(string);
            placeholders.Add(p1);
            var p2 = "@p" + index++;
            parameters[p2] = item.Author;
            parameterTypes[p2] = typeof(string);
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.PublishYear;
            parameterTypes[p3] = typeof(int);
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.Publisher;
            parameterTypes[p4] = typeof(string);
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.BookPrice;
            parameterTypes[p5] = typeof(decimal);
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.BookEdition;
            parameterTypes[p6] = typeof(short);
            placeholders.Add(p6);
            var p7 = "@p" + index++;
            parameters[p7] = item.BookAvailable;
            parameterTypes[p7] = typeof(bool);
            placeholders.Add(p7);
            var p8 = "@p" + index++;
            parameters[p8] = item.CoverImage;
            parameterTypes[p8] = typeof(byte[]);
            placeholders.Add(p8);
            var p9 = "@p" + index++;
            parameters[p9] = item.WeightKg;
            parameterTypes[p9] = typeof(float);
            placeholders.Add(p9);
            var p10 = "@p" + index++;
            parameters[p10] = item.ExternalId;
            parameterTypes[p10] = typeof(Guid);
            placeholders.Add(p10);
            var p11 = "@p" + index++;
            parameters[p11] = item.BookMetadata;
            parameterTypes[p11] = typeof(string);
            placeholders.Add(p11);
            var p12 = "@p" + index++;
            parameters[p12] = item.Tags;
            parameterTypes[p12] = typeof(string);
            placeholders.Add(p12);
            var p13 = "@p" + index++;
            parameters[p13] = item.LanguageCode;
            parameterTypes[p13] = typeof(string);
            placeholders.Add(p13);
            var p14 = "@p" + index++;
            parameters[p14] = item.SummaryXml;
            parameterTypes[p14] = typeof(string);
            placeholders.Add(p14);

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
                .AddParameterTypes(parameterTypes)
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
            .AddParameterTypes(parameterTypes)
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
            var p4 = "@p" + index++;
            var p5 = "@p" + index++;
            var p6 = "@p" + index++;
            var p7 = "@p" + index++;
            var p8 = "@p" + index++;
            var p9 = "@p" + index++;
            var p10 = "@p" + index++;
            var p11 = "@p" + index++;
            var p12 = "@p" + index++;
            var p13 = "@p" + index++;
            var p14 = "@p" + index++;

            parameters[p0] = item.BookId;
            parameterTypes[p0] = typeof(int);
            parameters[p1] = item.Title;
            parameterTypes[p1] = typeof(string);
            parameters[p2] = item.Author;
            parameterTypes[p2] = typeof(string);
            parameters[p3] = item.PublishYear;
            parameterTypes[p3] = typeof(int);
            parameters[p4] = item.Publisher;
            parameterTypes[p4] = typeof(string);
            parameters[p5] = item.BookPrice;
            parameterTypes[p5] = typeof(decimal);
            parameters[p6] = item.BookEdition;
            parameterTypes[p6] = typeof(short);
            parameters[p7] = item.BookAvailable;
            parameterTypes[p7] = typeof(bool);
            parameters[p8] = item.CoverImage;
            parameterTypes[p8] = typeof(byte[]);
            parameters[p9] = item.WeightKg;
            parameterTypes[p9] = typeof(float);
            parameters[p10] = item.ExternalId;
            parameterTypes[p10] = typeof(Guid);
            parameters[p11] = item.BookMetadata;
            parameterTypes[p11] = typeof(string);
            parameters[p12] = item.Tags;
            parameterTypes[p12] = typeof(string);
            parameters[p13] = item.LanguageCode;
            parameterTypes[p13] = typeof(string);
            parameters[p14] = item.SummaryXml;
            parameterTypes[p14] = typeof(string);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int) AS book_id, CAST({p1} AS varchar) AS title, CAST({p2} AS varchar) AS author, CAST({p3} AS int) AS publish_year, CAST({p4} AS varchar) AS publisher, CAST({p5} AS decimal) AS [Book Price], CAST({p6} AS smallint) AS [book-edition], CAST({p7} AS bit) AS BookAvailable, CAST({p8} AS varbinary) AS cover_image, CAST({p9} AS real) AS WEIGHT_KG, CAST({p10} AS uniqueidentifier) AS externalId, CAST({p11} AS nvarchar) AS [Book Metadata], CAST({p12} AS nvarchar) AS tags, CAST({p13} AS char) AS language_code, CAST({p14} AS xml) AS [Summary XML]"
                : $"SELECT CAST({p0} AS int), CAST({p1} AS varchar), CAST({p2} AS varchar), CAST({p3} AS int), CAST({p4} AS varchar), CAST({p5} AS decimal), CAST({p6} AS smallint), CAST({p7} AS bit), CAST({p8} AS varbinary), CAST({p9} AS real), CAST({p10} AS uniqueidentifier), CAST({p11} AS nvarchar), CAST({p12} AS nvarchar), CAST({p13} AS char), CAST({p14} AS xml)");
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
            .AddParameterTypes(parameterTypes)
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
