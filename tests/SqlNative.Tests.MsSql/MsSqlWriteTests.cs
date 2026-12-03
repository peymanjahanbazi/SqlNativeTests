using FluentAssertions;
using SqlNative.Tests.MsSql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.MsSql;

/// <summary>
/// The write side of the SQL Server fixture. The rows are written through the generated
/// repositories, in the "dbo" schema and in the "library" schema.
/// </summary>
[Collection(nameof(MsSqlWriteCollection))]
public class MsSqlWriteTests : IClassFixture<MsSqlFixture>
{
    private readonly MsSqlFixture _fixture;

    public MsSqlWriteTests(MsSqlFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task ARowIsInsertedAndRemoved()
    {
        using var ctx = CreateContext();

        var row = new DboBooksRow
        {
            BookId = 9001,
            Title = "Working Effectively with Legacy Code",
            Author = "Michael C. Feathers",
            PublishYear = 2004,
            Publisher = "Prentice Hall",
            BookPrice = 44.99m,
            BookEdition = 1,
            BookAvailable = true,
            LanguageCode = "en",
        };

        await ctx.DboBooks.InsertAsync(row, OperationOptions.None);

        var stored = ctx.DboBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Title.Should().Be("Working Effectively with Legacy Code");

        await ctx.DboBooks.DeleteAsync(row);

        ctx.DboBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().BeEmpty();
    }

    [Fact]
    public async Task ARowIsInsertedIntoTheLibrarySchema()
    {
        using var ctx = CreateContext();

        var row = new LibraryMembersRow
        {
            MemberId = 9002,
            FirstName = "Temp",
            LastName = "User",
            Status = "active",
            LoyaltyPoints = 10,
        };

        await ctx.LibraryMembers.InsertAsync(row, OperationOptions.None);

        var stored = ctx.LibraryMembers.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId });
        stored.Should().HaveCount(1);
        stored[0].FirstName.Should().Be("Temp");

        // The row is only in the "library" schema, not in "dbo".
        ctx.DboMembers.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId }).Should().BeEmpty();

        await ctx.LibraryMembers.DeleteAsync(row);
    }

    [Fact]
    public async Task ARowIsUpdated()
    {
        using var ctx = CreateContext();

        var row = new DboMembersRow
        {
            MemberId = 9003,
            FirstName = "Temp",
            LastName = "User",
            Status = "active",
            LoyaltyPoints = 10,
        };

        await ctx.DboMembers.InsertAsync(row, OperationOptions.None);

        row.FirstName = "Updated";
        row.LoyaltyPoints = 99;
        await ctx.DboMembers.UpdateAsync(row);

        var stored = ctx.DboMembers.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId });
        stored.Should().HaveCount(1);
        stored[0].FirstName.Should().Be("Updated");
        stored[0].LoyaltyPoints.Should().Be(99);

        await ctx.DboMembers.DeleteAsync(row);
    }

    [Fact]
    public async Task SeveralRowsAreInsertedInOneStatement()
    {
        using var ctx = CreateContext();

        var rows = new List<DboMembersRow>
        {
            new() { MemberId = 9101, FirstName = "Bulk", LastName = "One", Status = "active" },
            new() { MemberId = 9102, FirstName = "Bulk", LastName = "Two", Status = "active" },
            new() { MemberId = 9103, FirstName = "Bulk", LastName = "Three", Status = "inactive" },
        };

        var affected = await ctx.DboMembers.InsertAsync(rows, OperationOptions.None);

        affected.Should().Be(3);
        ctx.DboMembers.Select(m => $"{m.MemberId} > @id", new { id = 9100 }).Should().HaveCount(3);

        await ctx.DboMembers.DeleteAsync(rows);
    }

    [Fact]
    public async Task RowsAreDeletedByAPredicate()
    {
        using var ctx = CreateContext();

        await ctx.DboMembers.InsertAsync(new List<DboMembersRow>
        {
            new() { MemberId = 9201, FirstName = "Doomed", Status = "active" },
            new() { MemberId = 9202, FirstName = "Doomed", Status = "active" },
        }, OperationOptions.None);

        var deleted = await ctx.DboMembers.DeleteAsync(m => $"{m.MemberId} > 9200");

        deleted.Should().Be(2);
        ctx.DboMembers.Select(m => $"{m.MemberId} > @id", new { id = 9200 }).Should().BeEmpty();
    }

    [Fact]
    public async Task InsertOrUpdateUpdatesARowThatAlreadyExists()
    {
        using var ctx = CreateContext();

        // SQL Server has no auto increment on this table, so the key is supplied by the
        // caller and the row is inserted first.
        var row = new DboBooksRow
        {
            BookId = 9401,
            Title = "Insert Or Update",
            PublishYear = 2024,
            LanguageCode = "en",
        };

        await ctx.DboBooks.InsertAsync(row, OperationOptions.None);
        ctx.DboBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().HaveCount(1);

        // The key is set, so the same row is updated.
        row.Publisher = "Updated Publisher";
        await ctx.DboBooks.InsertOrUpdateAsync(new List<DboBooksRow> { row }, OperationOptions.None);

        var stored = ctx.DboBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Publisher.Should().Be("Updated Publisher");

        await ctx.DboBooks.DeleteAsync(row);
    }

    [Fact]
    public async Task ARowWithAStringPrimaryKeyIsInsertedUpdatedAndRemoved()
    {
        using var ctx = CreateContext();

        // The primary key of this table is made of two VARCHAR columns, so both of
        // them have to be supplied by the application.
        var row = new DboExternalReviewsRow
        {
            SourceId = "isbn-9780000000001",
            SourceType = "book",
            Rating = 4,
            Comment = "A row with a composite string key.",
        };

        await ctx.DboExternalReviews.InsertAsync(row, OperationOptions.None);

        var stored = ctx.DboExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        stored.Should().HaveCount(1);
        stored[0].SourceType.Should().Be("book");
        stored[0].Rating.Should().Be(4);

        row.Rating = 5;
        row.Comment = "Updated.";
        await ctx.DboExternalReviews.UpdateAsync(row);

        var updated = ctx.DboExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        updated.Should().HaveCount(1);
        updated[0].Rating.Should().Be(5);
        updated[0].Comment.Should().Be("Updated.");

        await ctx.DboExternalReviews.DeleteAsync(row);

        ctx.DboExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId }).Should().BeEmpty();
    }

    [Fact]
    public async Task ARowIsInsertedIntoTheLibrarySchemaOfTheExternalReviews()
    {
        using var ctx = CreateContext();

        var row = new LibraryExternalReviewsRow
        {
            SourceId = "isbn-9780000000002",
            SourceType = "book",
            Rating = 3,
            Comment = "Only in the library schema.",
        };

        await ctx.LibraryExternalReviews.InsertAsync(row, OperationOptions.None);

        var stored = ctx.LibraryExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        stored.Should().HaveCount(1);

        // The row is only in the "library" schema, not in "dbo".
        ctx.DboExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId }).Should().BeEmpty();

        await ctx.LibraryExternalReviews.DeleteAsync(row);
    }

    [Fact]
    public async Task TheViewIsReadOnly()
    {
        using var ctx = CreateContext();

        // A view cannot be written to, so the database itself refuses the insert.
        var insert = async () => await ctx.DboVwBookRatingSummary.InsertAsync(
            new DboVwBookRatingSummaryRow { BookId = 1, ReviewCount = 0, AverageRating = 0d },
            OperationOptions.None);

        await insert.Should().ThrowAsync<Exception>();
    }

    private MsSqlLibraryContext CreateContext()
        => _fixture.CreateContext(new MsSqlLibraryContext());
}

/// <summary>
/// Keeps the write tests of one engine in the same collection, so they never run against
/// the database at the same time.
/// </summary>
[CollectionDefinition(nameof(MsSqlWriteCollection), DisableParallelization = true)]
public class MsSqlWriteCollection
{
}
