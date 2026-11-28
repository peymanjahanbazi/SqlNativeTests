using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models;

public partial class LibraryReviews : MsSqlTableStructure
{
    public override string TableName { get; } = "reviews";
    public override string QuotedTableName { get; } = "library.reviews";
    public override string Schema { get; } = "library";
    public TableColumn MemberId { get; private set; }
    public TableColumn BookId { get; private set; }
    public TableColumn Rating { get; private set; }
    public TableColumn Comment { get; private set; }
    public TableColumn CreatedAt { get; private set; }
    public TableColumn UpdatedAt { get; private set; }
    public TableColumn HelpfulFlags { get; private set; }
    public LibraryReviews()
    {
        MemberId = new MsSqlColumn("member_id", false, "int", typeof(int), 10, this);
        BookId = new MsSqlColumn("book_id", false, "int", typeof(int), 10, this);
        Rating = new MsSqlColumn("rating", false, "int", typeof(int), 10, this);
        Comment = new MsSqlColumn("comment", false, "nvarchar", typeof(string), -1, this);
        CreatedAt = new MsSqlColumn("created_at", false, "datetime2", typeof(DateTime), 0, this);
        UpdatedAt = new MsSqlColumn("Updated At", true, "datetimeoffset", typeof(DateTimeOffset), 0, this);
        HelpfulFlags = new MsSqlColumn("Helpful Flags", true, "binary", typeof(byte[]), 3, this);
    }
}

public partial class LibraryReviewsRow : TableRow
{
    public int MemberId { get; set; }
    public int BookId { get; set; }
    public int? Rating { get; set; }
    public string? Comment { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public byte[]? HelpfulFlags { get; set; } = null!;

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
        if (orders[5] != -1 && !reader.IsDBNull(orders[5])) UpdatedAt = (DateTimeOffset)reader.GetValue(orders[5]);
        if (orders[6] != -1 && !reader.IsDBNull(orders[6])) HelpfulFlags = (byte[])reader.GetValue(orders[6]);
    }
}

public partial class LibraryReviewsRepository : TableRepositoryMsSql<LibraryReviewsRow, LibraryReviews>
{
    private readonly MsSqlContext ctx;

    public LibraryReviewsRepository(MsSqlContext ctx)
    {
        this.ctx = ctx;
    }

    public override SqlNativeContext Context => ctx;

    public override Task<int> DeleteAsync(List<LibraryReviewsRow> rows, CancellationToken ct = default)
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

        return Context.BuildQuery<LibraryReviews>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"DELETE FROM {e}")
            .Append($"WHERE " + string.Join(" OR ", keys))
            .AddParameters(parameters)
            ).ExecuteNonQueryAsync(ct);
    }

    public override async Task<int> InsertAsync(List<LibraryReviewsRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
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
                parameters[p0] = item.MemberId;
                parameterTypes[p0] = typeof(int);
                placeholders.Add(p0);
                var p1 = "@p" + index++;
                parameters[p1] = item.BookId;
                parameterTypes[p1] = typeof(int);
                placeholders.Add(p1);
            }
            var p2 = "@p" + index++;
            parameters[p2] = item.Rating;
            parameterTypes[p2] = typeof(int);
            placeholders.Add(p2);
            var p3 = "@p" + index++;
            parameters[p3] = item.Comment;
            parameterTypes[p3] = typeof(string);
            placeholders.Add(p3);
            var p4 = "@p" + index++;
            parameters[p4] = item.CreatedAt;
            parameterTypes[p4] = typeof(DateTime);
            placeholders.Add(p4);
            var p5 = "@p" + index++;
            parameters[p5] = item.UpdatedAt;
            parameterTypes[p5] = typeof(DateTimeOffset);
            placeholders.Add(p5);
            var p6 = "@p" + index++;
            parameters[p6] = item.HelpfulFlags;
            parameterTypes[p6] = typeof(byte[]);
            placeholders.Add(p6);

            tuples.Add("(" + string.Join(", ", placeholders) + ")");
        }

        if (loadRecord)
        {
            var loaded = await Context.BuildQuery<LibraryReviews>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}" : $"{e.MemberId}, {e.BookId}, {e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}")})")
                .Append("OUTPUT INSERTED.*")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                .AddParameterTypes(parameterTypes)
                ).ExecuteAsync<LibraryReviewsRow>(ct).ConfigureAwait(false);

            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source = loaded[i];
                var row = rows[i];
                row.MemberId = source.MemberId;
                row.BookId = source.BookId;
                row.Rating = source.Rating;
                row.Comment = source.Comment;
                row.CreatedAt = source.CreatedAt;
                row.UpdatedAt = source.UpdatedAt;
                row.HelpfulFlags = source.HelpfulFlags;
            }

            return loaded.Count;
        }

        return await Context.BuildQuery<LibraryReviews>((q, e) => q
            .Config(() => e.DisableAlias = true)
            .Append($"INSERT INTO {e}")
            .Append($"({(skipPrimaryKey ? $"{e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}" : $"{e.MemberId}, {e.BookId}, {e.Rating}, {e.Comment}, {e.CreatedAt}, {e.UpdatedAt}, {e.HelpfulFlags}")})")
            .Append("VALUES " + string.Join(", ", tuples))
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public override async Task<int> UpdateAsync(List<LibraryReviewsRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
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

            parameters[p0] = item.MemberId;
            parameterTypes[p0] = typeof(int);
            parameters[p1] = item.BookId;
            parameterTypes[p1] = typeof(int);
            parameters[p2] = item.Rating;
            parameterTypes[p2] = typeof(int);
            parameters[p3] = item.Comment;
            parameterTypes[p3] = typeof(string);
            parameters[p4] = item.CreatedAt;
            parameterTypes[p4] = typeof(DateTime);
            parameters[p5] = item.UpdatedAt;
            parameterTypes[p5] = typeof(DateTimeOffset);
            parameters[p6] = item.HelpfulFlags;
            parameterTypes[p6] = typeof(byte[]);

            selects.Add(i == 0
                ? $"SELECT CAST({p0} AS int) AS member_id, CAST({p1} AS int) AS book_id, CAST({p2} AS int) AS rating, CAST({p3} AS nvarchar) AS comment, CAST({p4} AS datetime2) AS created_at, CAST({p5} AS datetimeoffset) AS [Updated At], CAST({p6} AS binary) AS [Helpful Flags]"
                : $"SELECT CAST({p0} AS int), CAST({p1} AS int), CAST({p2} AS int), CAST({p3} AS nvarchar), CAST({p4} AS datetime2), CAST({p5} AS datetimeoffset), CAST({p6} AS binary)");
        }

        var source = string.Join(" UNION ALL ", selects);

        // SQL Server does not support UPDATE ... JOIN. The statement is written as
        // UPDATE <alias> SET ... FROM <table> AS <alias> JOIN (<source>) AS t2 ON ...,
        // and the OUTPUT clause has to sit between SET and FROM.
        var query = Context.BuildQuery<LibraryReviews>((q, e) => q
            .Append($"UPDATE {e.Alias}")
            .Append($"SET {e.Rating} = t2.rating, {e.Comment} = t2.comment, {e.CreatedAt} = t2.created_at, {e.UpdatedAt} = t2.[Updated At], {e.HelpfulFlags} = t2.[Helpful Flags]")
            .AppendIf(reload, "OUTPUT INSERTED.*")
            .Append($"FROM {e}")
            .Append($"INNER JOIN ({source}) AS t2 ON {e.MemberId} = t2.member_id AND {e.BookId} = t2.book_id")
            .AddParameters(parameters)
            .AddParameterTypes(parameterTypes)
            );

        if (reload)
        {
            var loaded = await query.ExecuteAsync<LibraryReviewsRow>(ct).ConfigureAwait(false);
            for (var i = 0; i < rows.Count && i < loaded.Count; i++)
            {
                var source2 = loaded[i];
                var item = rows[i];
            item.MemberId = source2.MemberId;
            item.BookId = source2.BookId;
            item.Rating = source2.Rating;
            item.Comment = source2.Comment;
            item.CreatedAt = source2.CreatedAt;
            item.UpdatedAt = source2.UpdatedAt;
            item.HelpfulFlags = source2.HelpfulFlags;
            }
            return loaded.Count;
        }

        return await query.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    protected override bool IsPrimaryKeySet(LibraryReviewsRow item)
    {
        return item.MemberId != default
            && item.BookId != default;
    }
}
