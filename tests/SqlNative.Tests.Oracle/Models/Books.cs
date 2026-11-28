using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.Oracle.Models;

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
        BookId = new OracleColumn("BOOK_ID", false, "NUMBER(10)", typeof(long), 0, this);
        Title = new OracleColumn("TITLE", false, "VARCHAR2(255)", typeof(string), 255, this);
        Author = new OracleColumn("AUTHOR", false, "VARCHAR2(255)", typeof(string), 255, this);
        PublishYear = new OracleColumn("PUBLISH_YEAR", false, "NUMBER(10)", typeof(long), 0, this);
        Publisher = new OracleColumn("PUBLISHER", false, "VARCHAR2(255)", typeof(string), 255, this);
        BookPrice = new OracleColumn("Book Price", true, "NUMBER(10,2)", typeof(decimal), 0, this);
        BookEdition = new OracleColumn("book-edition", true, "NUMBER(5)", typeof(int), 0, this);
        BookAvailable = new OracleColumn("BookAvailable", true, "NUMBER(1)", typeof(bool), 0, this);
        CoverImage = new OracleColumn("COVER_IMAGE", false, "BLOB", typeof(byte[]), 0, this);
        WeightKg = new OracleColumn("WEIGHT_KG", false, "BINARY_FLOAT", typeof(float), 0, this);
        Externalid = new OracleColumn("EXTERNALID", false, "VARCHAR2(36)", typeof(string), 36, this);
        BookMetadata = new OracleColumn("Book Metadata", true, "NCLOB", typeof(string), 0, this);
        Tags = new OracleColumn("TAGS", false, "NCLOB", typeof(string), 0, this);
        LanguageCode = new OracleColumn("LANGUAGE_CODE", false, "CHAR", typeof(string), 2, this);
        SummaryXml = new OracleColumn("Summary XML", true, "XMLTYPE", typeof(string), 0, this);
    }
}

public partial class BooksRow : TableRow
{
    public long BookId { get; set; }
    public string Title { get; set; } = null!;
    public string? Author { get; set; } = null!;
    public long? PublishYear { get; set; }
    public string? Publisher { get; set; } = null!;
    public decimal? BookPrice { get; set; }
    public int? BookEdition { get; set; }
    public bool? BookAvailable { get; set; }
    public byte[]? CoverImage { get; set; } = null!;
    public float? WeightKg { get; set; }
    public string? Externalid { get; set; } = null!;
    public string? BookMetadata { get; set; }
    public string? Tags { get; set; }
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
        if (orders[0] != -1 && !reader.IsDBNull(orders[0])) BookId = Convert.ToInt64(reader.GetValue(orders[0]));
        if (orders[1] != -1 && !reader.IsDBNull(orders[1])) Title = reader.GetString(orders[1]);
        if (orders[2] != -1 && !reader.IsDBNull(orders[2])) Author = reader.GetString(orders[2]);
        if (orders[3] != -1 && !reader.IsDBNull(orders[3])) PublishYear = Convert.ToInt64(reader.GetValue(orders[3]));
        if (orders[4] != -1 && !reader.IsDBNull(orders[4])) Publisher = reader.GetString(orders[4]);
        if (orders[5] != -1 && !reader.IsDBNull(orders[5])) BookPrice = Convert.ToDecimal(reader.GetValue(orders[5]));
        if (orders[6] != -1 && !reader.IsDBNull(orders[6])) BookEdition = Convert.ToInt32(reader.GetValue(orders[6]));
        if (orders[7] != -1 && !reader.IsDBNull(orders[7])) BookAvailable = Convert.ToBoolean(reader.GetValue(orders[7]));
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
    private readonly OracleContext ctx;

    public BooksRepository(OracleContext ctx)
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
        var parameters = new Dictionary<string, object?>();
        var index = 1;
        foreach (var item in rows)
        {
            var p = ":p" + index++;
            parameters[p] = item.BookId;
            keys.Add(p);
        }

        return Context.BuildQuery<Books>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE {e.BookId} IN (" + string.Join(", ", keys) + ")")
            .AddParameters(parameters)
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
                var p0 = ":p" + index++;
                parameters[p0] = item.BookId;
                placeholders.Add(p0);
            }
            var p1 = ":p" + index++;
            parameters[p1] = item.Title;
            placeholders.Add(p1);
            var p2 = ":p" + index++;
            parameters[p2] = item.Author;
            placeholders.Add(p2);
            var p3 = ":p" + index++;
            parameters[p3] = item.PublishYear;
            placeholders.Add(p3);
            var p4 = ":p" + index++;
            parameters[p4] = item.Publisher;
            placeholders.Add(p4);
            var p5 = ":p" + index++;
            parameters[p5] = item.BookPrice;
            placeholders.Add(p5);
            var p6 = ":p" + index++;
            parameters[p6] = item.BookEdition;
            placeholders.Add(p6);
            var p7 = ":p" + index++;
            parameters[p7] = item.BookAvailable;
            placeholders.Add(p7);
            var p8 = ":p" + index++;
            parameters[p8] = item.CoverImage;
            placeholders.Add(p8);
            var p9 = ":p" + index++;
            parameters[p9] = item.WeightKg;
            placeholders.Add(p9);
            var p10 = ":p" + index++;
            parameters[p10] = item.Externalid;
            placeholders.Add(p10);
            var p11 = ":p" + index++;
            parameters[p11] = item.BookMetadata;
            placeholders.Add(p11);
            var p12 = ":p" + index++;
            parameters[p12] = item.Tags;
            placeholders.Add(p12);
            var p13 = ":p" + index++;
            parameters[p13] = item.LanguageCode;
            placeholders.Add(p13);
            var p14 = ":p" + index++;
            parameters[p14] = item.SummaryXml;
            placeholders.Add(p14);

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
                var p = ":p" + reloadIndex++;
                reloadParameters[p] = item.BookId;
                reloadParts.Add(p);
            }

            var loaded = await Context.BuildQuery<Books>((q, e) => q
                .Append($"SELECT {e.Star}")
                .Append($"FROM {e}")
                .Append($"WHERE {e.BookId} IN (" + string.Join(", ", reloadParts) + ")")
                .AddParameters(reloadParameters)
            ).ExecuteAsync<BooksRow>(ct).ConfigureAwait(false);

            var byKey = new Dictionary<long, BooksRow>(rows.Count);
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
        var parameterTypes = new Dictionary<string, Type>();
        var selects = new List<string>();
        var index = 1;

        for (var i = 0; i < rows.Count; i++)
        {
            var item = rows[i];
            var p0 = ":p" + index++;
            var p1 = ":p" + index++;
            var p2 = ":p" + index++;
            var p3 = ":p" + index++;
            var p4 = ":p" + index++;
            var p5 = ":p" + index++;
            var p6 = ":p" + index++;
            var p7 = ":p" + index++;
            var p8 = ":p" + index++;
            var p9 = ":p" + index++;
            var p10 = ":p" + index++;
            var p11 = ":p" + index++;
            var p12 = ":p" + index++;
            var p13 = ":p" + index++;
            var p14 = ":p" + index++;

            parameters[p0] = item.BookId;
            parameterTypes[p0] = typeof(long);
            parameters[p1] = item.Title;
            parameterTypes[p1] = typeof(string);
            parameters[p2] = item.Author;
            parameterTypes[p2] = typeof(string);
            parameters[p3] = item.PublishYear;
            parameterTypes[p3] = typeof(long);
            parameters[p4] = item.Publisher;
            parameterTypes[p4] = typeof(string);
            parameters[p5] = item.BookPrice;
            parameterTypes[p5] = typeof(decimal);
            parameters[p6] = item.BookEdition;
            parameterTypes[p6] = typeof(int);
            parameters[p7] = item.BookAvailable;
            parameterTypes[p7] = typeof(bool);
            parameters[p8] = item.CoverImage;
            parameterTypes[p8] = typeof(byte[]);
            parameters[p9] = item.WeightKg;
            parameterTypes[p9] = typeof(float);
            parameters[p10] = item.Externalid;
            parameterTypes[p10] = typeof(string);
            parameters[p11] = item.BookMetadata;
            parameterTypes[p11] = typeof(string);
            parameters[p12] = item.Tags;
            parameterTypes[p12] = typeof(string);
            parameters[p13] = item.LanguageCode;
            parameterTypes[p13] = typeof(string);
            parameters[p14] = item.SummaryXml;
            parameterTypes[p14] = typeof(string);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS NUMBER(10)) AS BOOK_ID, CAST({p1} AS VARCHAR2(255)) AS TITLE, CAST({p2} AS VARCHAR2(255)) AS AUTHOR, CAST({p3} AS NUMBER(10)) AS PUBLISH_YEAR, CAST({p4} AS VARCHAR2(255)) AS PUBLISHER, CAST({p5} AS NUMBER(10,2)) AS \"Book Price\", CAST({p6} AS NUMBER(5)) AS \"book-edition\", CAST({p7} AS NUMBER(1)) AS \"BookAvailable\", CAST({p8} AS VARCHAR2(4000)) AS COVER_IMAGE, CAST({p9} AS BINARY_FLOAT) AS WEIGHT_KG, CAST({p10} AS VARCHAR2(36)) AS EXTERNALID, CAST({p11} AS VARCHAR2(4000)) AS \"Book Metadata\", CAST({p12} AS VARCHAR2(4000)) AS TAGS, CAST({p13} AS CHAR) AS LANGUAGE_CODE, CAST({p14} AS XMLTYPE) AS \"Summary XML\""
                : $"SELECT CAST({p0} AS NUMBER(10)), CAST({p1} AS VARCHAR2(255)), CAST({p2} AS VARCHAR2(255)), CAST({p3} AS NUMBER(10)), CAST({p4} AS VARCHAR2(255)), CAST({p5} AS NUMBER(10,2)), CAST({p6} AS NUMBER(5)), CAST({p7} AS NUMBER(1)), CAST({p8} AS VARCHAR2(4000)), CAST({p9} AS BINARY_FLOAT), CAST({p10} AS VARCHAR2(36)), CAST({p11} AS VARCHAR2(4000)), CAST({p12} AS VARCHAR2(4000)), CAST({p13} AS CHAR), CAST({p14} AS XMLTYPE)");
        }

        var source = string.Join(" UNION ALL ", selects);

        // Oracle has no UPDATE ... JOIN, so the batch update is written as a
        // MERGE INTO ... USING (...) t2 ON ... WHEN MATCHED THEN UPDATE SET ...
        var query = Context.BuildQuery<Books>((q, e) => q
            .Config(() => e.Alias = "t1")
            .Append($"MERGE INTO {e}")
            .Append($"USING ({source}) t2 ON (t1.BOOK_ID = t2.BOOK_ID)")
            .Append($"WHEN MATCHED THEN UPDATE SET TITLE = t2.TITLE, AUTHOR = t2.AUTHOR, PUBLISH_YEAR = t2.PUBLISH_YEAR, PUBLISHER = t2.PUBLISHER, \"Book Price\" = t2.\"Book Price\", \"book-edition\" = t2.\"book-edition\", \"BookAvailable\" = t2.\"BookAvailable\", COVER_IMAGE = t2.COVER_IMAGE, WEIGHT_KG = t2.WEIGHT_KG, EXTERNALID = t2.EXTERNALID, \"Book Metadata\" = t2.\"Book Metadata\", TAGS = t2.TAGS, LANGUAGE_CODE = t2.LANGUAGE_CODE, \"Summary XML\" = t2.\"Summary XML\"")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.Append(" RETURNING *").ExecuteAsync<BooksRow>(ct).ConfigureAwait(false);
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
            item.Externalid = source2.Externalid;
            item.BookMetadata = source2.BookMetadata;
            item.Tags = source2.Tags;
            item.LanguageCode = source2.LanguageCode;
            item.SummaryXml = source2.SummaryXml;
            }
            return loaded.Count;
        }

        return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    protected override bool IsPrimaryKeySet(BooksRow item)
    {
        return item.BookId != default;
    }
}
