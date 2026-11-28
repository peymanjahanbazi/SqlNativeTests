using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.PostgreSql.Models;

public partial class LibraryBooks : PostgresTableStructure
{
    public override string TableName { get; } = "books";
    public override string QuotedTableName { get; } = "library.\"books\"";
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
        BookId = new PostgresColumn("book_id", true, "int4", typeof(int), 32, this);
        Title = new PostgresColumn("title", true, "varchar", typeof(string), 255, this);
        Author = new PostgresColumn("author", true, "varchar", typeof(string), 255, this);
        PublishYear = new PostgresColumn("publish_year", true, "int4", typeof(int), 32, this);
        Publisher = new PostgresColumn("publisher", true, "varchar", typeof(string), 255, this);
        BookPrice = new PostgresColumn("Book Price", true, "numeric", typeof(decimal), 10, this);
        BookEdition = new PostgresColumn("book-edition", true, "int2", typeof(short), 16, this);
        BookAvailable = new PostgresColumn("BookAvailable", true, "bool", typeof(bool), 0, this);
        CoverImage = new PostgresColumn("cover_image", true, "bytea", typeof(byte[]), 0, this);
        WeightKg = new PostgresColumn("WEIGHT_KG", true, "float4", typeof(float), 24, this);
        ExternalId = new PostgresColumn("externalId", true, "uuid", typeof(Guid), 0, this);
        BookMetadata = new PostgresColumn("Book Metadata", true, "jsonb", typeof(string), 0, this);
        Tags = new PostgresColumn("tags", true, "_text", typeof(string[]), 0, this);
        LanguageCode = new PostgresColumn("language_code", true, "bpchar", typeof(string), 2, this);
        SummaryXml = new PostgresColumn("Summary XML", true, "xml", typeof(string), 0, this);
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
    public string[]? Tags { get; set; }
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
        if (orders[12] != -1 && !reader.IsDBNull(orders[12])) Tags = (string[])reader.GetValue(orders[12]);
        if (orders[13] != -1 && !reader.IsDBNull(orders[13])) LanguageCode = reader.GetString(orders[13]);
        if (orders[14] != -1 && !reader.IsDBNull(orders[14])) SummaryXml = reader.GetString(orders[14]);
    }
}

public partial class LibraryBooksRepository : TableRepositoryPostgres<LibraryBooksRow, LibraryBooks>
{
    private readonly PostgreSqlContext ctx;

    public LibraryBooksRepository(PostgreSqlContext ctx)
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
                placeholders.Add(CastPlaceholder(p0, "int4"));
            }
            var p1 = "@p" + index++;
            parameters[p1] = item.Title;
            parameterTypes[p1] = typeof(string);
            placeholders.Add(CastPlaceholder(p1, "varchar"));
            var p2 = "@p" + index++;
            parameters[p2] = item.Author;
            parameterTypes[p2] = typeof(string);
            placeholders.Add(CastPlaceholder(p2, "varchar"));
            var p3 = "@p" + index++;
            parameters[p3] = item.PublishYear;
            parameterTypes[p3] = typeof(int);
            placeholders.Add(CastPlaceholder(p3, "int4"));
            var p4 = "@p" + index++;
            parameters[p4] = item.Publisher;
            parameterTypes[p4] = typeof(string);
            placeholders.Add(CastPlaceholder(p4, "varchar"));
            var p5 = "@p" + index++;
            parameters[p5] = item.BookPrice;
            parameterTypes[p5] = typeof(decimal);
            placeholders.Add(CastPlaceholder(p5, "numeric"));
            var p6 = "@p" + index++;
            parameters[p6] = item.BookEdition;
            parameterTypes[p6] = typeof(short);
            placeholders.Add(CastPlaceholder(p6, "int2"));
            var p7 = "@p" + index++;
            parameters[p7] = item.BookAvailable;
            parameterTypes[p7] = typeof(bool);
            placeholders.Add(CastPlaceholder(p7, "bool"));
            var p8 = "@p" + index++;
            parameters[p8] = item.CoverImage;
            parameterTypes[p8] = typeof(byte[]);
            placeholders.Add(CastPlaceholder(p8, "bytea"));
            var p9 = "@p" + index++;
            parameters[p9] = item.WeightKg;
            parameterTypes[p9] = typeof(float);
            placeholders.Add(CastPlaceholder(p9, "float4"));
            var p10 = "@p" + index++;
            parameters[p10] = item.ExternalId;
            parameterTypes[p10] = typeof(Guid);
            placeholders.Add(CastPlaceholder(p10, "uuid"));
            var p11 = "@p" + index++;
            parameters[p11] = item.BookMetadata;
            parameterTypes[p11] = typeof(string);
            placeholders.Add(CastPlaceholder(p11, "jsonb"));
            var p12 = "@p" + index++;
            parameters[p12] = item.Tags;
            parameterTypes[p12] = typeof(string[]);
            placeholders.Add(CastPlaceholder(p12, "_text"));
            var p13 = "@p" + index++;
            parameters[p13] = item.LanguageCode;
            parameterTypes[p13] = typeof(string);
            placeholders.Add(CastPlaceholder(p13, "bpchar"));
            var p14 = "@p" + index++;
            parameters[p14] = item.SummaryXml;
            parameterTypes[p14] = typeof(string);
            placeholders.Add(CastPlaceholder(p14, "xml"));

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        if (loadRecord)
        {
            var loaded = await Context.BuildQuery<LibraryBooks>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}" : $"{e.BookId}, {e.Title}, {e.Author}, {e.PublishYear}, {e.Publisher}, {e.BookPrice}, {e.BookEdition}, {e.BookAvailable}, {e.CoverImage}, {e.WeightKg}, {e.ExternalId}, {e.BookMetadata}, {e.Tags}, {e.LanguageCode}, {e.SummaryXml}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .Append("RETURNING *")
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
            parameterTypes[p12] = typeof(string[]);
            parameters[p13] = item.LanguageCode;
            parameterTypes[p13] = typeof(string);
            parameters[p14] = item.SummaryXml;
            parameterTypes[p14] = typeof(string);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int4) AS book_id, CAST({p1} AS varchar) AS title, CAST({p2} AS varchar) AS author, CAST({p3} AS int4) AS publish_year, CAST({p4} AS varchar) AS publisher, CAST({p5} AS numeric) AS \"Book Price\", CAST({p6} AS int2) AS \"book-edition\", CAST({p7} AS bool) AS \"BookAvailable\", CAST({p8} AS bytea) AS cover_image, CAST({p9} AS float4) AS \"WEIGHT_KG\", CAST({p10} AS uuid) AS \"externalId\", CAST({p11} AS jsonb) AS \"Book Metadata\", CAST({p12} AS text[]) AS tags, CAST({p13} AS bpchar) AS language_code, CAST({p14} AS xml) AS \"Summary XML\""
                : $"SELECT CAST({p0} AS int4), CAST({p1} AS varchar), CAST({p2} AS varchar), CAST({p3} AS int4), CAST({p4} AS varchar), CAST({p5} AS numeric), CAST({p6} AS int2), CAST({p7} AS bool), CAST({p8} AS bytea), CAST({p9} AS float4), CAST({p10} AS uuid), CAST({p11} AS jsonb), CAST({p12} AS text[]), CAST({p13} AS bpchar), CAST({p14} AS xml)");
        }

        var source = string.Join(" UNION ALL ", selects);

        var query = Context.BuildQuery<LibraryBooks>((q, e) => q
            .Append($"UPDATE {e}")
            .Append($"SET title = t2.title, author = t2.author, publish_year = t2.publish_year, publisher = t2.publisher, \"Book Price\" = t2.\"Book Price\", \"book-edition\" = t2.\"book-edition\", \"BookAvailable\" = t2.\"BookAvailable\", cover_image = t2.cover_image, \"WEIGHT_KG\" = t2.\"WEIGHT_KG\", \"externalId\" = t2.\"externalId\", \"Book Metadata\" = t2.\"Book Metadata\", tags = t2.tags, language_code = t2.language_code, \"Summary XML\" = t2.\"Summary XML\"")
            .Append($"FROM ({source}) AS t2")
            .Append($"WHERE {e.BookId} = t2.book_id")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.Append("RETURNING *").ExecuteAsync<LibraryBooksRow>(ct).ConfigureAwait(false);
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
