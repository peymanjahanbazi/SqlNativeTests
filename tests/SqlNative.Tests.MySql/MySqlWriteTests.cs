using FluentAssertions;
using SqlNative.Tests.MySql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.MySql;

/// <summary>
/// The write side of the MySQL fixture: rows are inserted, updated and deleted through the
/// generated repositories. Every test cleans up after itself, so the fixture stays seeded.
/// </summary>
/// <remarks>
/// The primary keys of the fixture tables are supplied by the application, not by the
/// database, so the inserts use <see cref="OperationOptions.None"/> and write the key.
/// </remarks>
[Collection(nameof(MySqlWriteCollection))]
public class MySqlWriteTests : IClassFixture<MySqlFixture>
{
    private readonly MySqlFixture _fixture;

    public MySqlWriteTests(MySqlFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task ARowIsInsertedAndRemoved()
    {
        using var ctx = CreateContext();

        var row = new BooksRow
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

        await ctx.Books.InsertAsync(row, OperationOptions.None);

        var stored = ctx.Books.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Title.Should().Be("Working Effectively with Legacy Code");

        await ctx.Books.DeleteAsync(row);

        ctx.Books.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().BeEmpty();
    }

    [Fact]
    public async Task ARowIsUpdated()
    {
        using var ctx = CreateContext();

        var row = new MembersRow
        {
            MemberId = 9002,
            FirstName = "Temp",
            LastName = "User",
            Status = "active",
            LoyaltyPoints = 10,
        };

        await ctx.Members.InsertAsync(row, OperationOptions.None);

        row.FirstName = "Updated";
        row.LoyaltyPoints = 99;
        await ctx.Members.UpdateAsync(row);

        var stored = ctx.Members.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId });
        stored.Should().HaveCount(1);
        stored[0].FirstName.Should().Be("Updated");
        stored[0].LoyaltyPoints.Should().Be(99);

        await ctx.Members.DeleteAsync(row);
    }

    [Fact]
    public async Task SeveralRowsAreInsertedInOneStatement()
    {
        using var ctx = CreateContext();

        var rows = new List<MembersRow>
        {
            new() { MemberId = 9101, FirstName = "Bulk", LastName = "One", Status = "active" },
            new() { MemberId = 9102, FirstName = "Bulk", LastName = "Two", Status = "active" },
            new() { MemberId = 9103, FirstName = "Bulk", LastName = "Three", Status = "inactive" },
        };

        var affected = await ctx.Members.InsertAsync(rows, OperationOptions.None);

        affected.Should().Be(3);
        ctx.Members.Select(m => $"{m.MemberId} > @id", new { id = 9100 }).Should().HaveCount(3);

        await ctx.Members.DeleteAsync(rows);
    }

    [Fact]
    public async Task RowsAreDeletedByAPredicate()
    {
        using var ctx = CreateContext();

        await ctx.Members.InsertAsync(new List<MembersRow>
        {
            new() { MemberId = 9201, FirstName = "Doomed", Status = "active" },
            new() { MemberId = 9202, FirstName = "Doomed", Status = "active" },
        }, OperationOptions.None);

        var deleted = await ctx.Members.DeleteAsync(m => $"{m.MemberId} > 9200");

        deleted.Should().Be(2);
        ctx.Members.Select(m => $"{m.MemberId} > @id", new { id = 9200 }).Should().BeEmpty();
    }

    [Fact]
    public async Task InsertOrUpdateInsertsWhenTheKeyIsNotSetAndUpdatesWhenItIs()
    {
        using var ctx = CreateContext();

        // The key is not set, so the row is inserted and the database assigns one.
        // LoadAndSkip leaves the key out of the INSERT and reads it back afterwards.
        var row = new BooksRow
        {
            Title = "Insert Or Update",
            PublishYear = 2024,
            LanguageCode = "en",
        };

        await ctx.Books.InsertOrUpdateAsync(new List<BooksRow> { row }, OperationOptions.LoadAndSkip);
        row.BookId.Should().BeGreaterThan(0);

        ctx.Books.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().HaveCount(1);

        // The key is set now, so the same row is updated.
        row.Publisher = "Updated Publisher";
        await ctx.Books.InsertOrUpdateAsync(new List<BooksRow> { row }, OperationOptions.None);

        var stored = ctx.Books.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Publisher.Should().Be("Updated Publisher");

        await ctx.Books.DeleteAsync(row);
    }

    [Fact]
    public async Task ARowWithAStringPrimaryKeyIsInsertedUpdatedAndRemoved()
    {
        using var ctx = CreateContext();

        // The primary key of this table is made of two VARCHAR columns, so both of
        // them have to be supplied by the application.
        var row = new ExternalReviewsRow
        {
            SourceId = "isbn-9780000000001",
            SourceType = "book",
            Rating = 4,
            Comment = "A row with a composite string key.",
        };

        await ctx.ExternalReviews.InsertAsync(row, OperationOptions.None);

        var stored = ctx.ExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        stored.Should().HaveCount(1);
        stored[0].SourceType.Should().Be("book");
        stored[0].Rating.Should().Be(4);

        row.Rating = 5;
        row.Comment = "Updated.";
        await ctx.ExternalReviews.UpdateAsync(row);

        var updated = ctx.ExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        updated.Should().HaveCount(1);
        updated[0].Rating.Should().Be(5);
        updated[0].Comment.Should().Be("Updated.");

        await ctx.ExternalReviews.DeleteAsync(row);

        ctx.ExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId }).Should().BeEmpty();
    }

    [Fact]
    public async Task TheViewIsReadOnly()
    {
        using var ctx = CreateContext();

        var rows = ctx.VwBookRatingSummary.All();

        rows.Should().NotBeEmpty();

        // A view cannot be written to, so the database itself refuses the insert.
        var insert = async () => await ctx.VwBookRatingSummary.InsertAsync(
            new VwBookRatingSummaryRow { BookId = 1, ReviewCount = 0, AverageRating = 0m },
            OperationOptions.None);

        await insert.Should().ThrowAsync<Exception>();
    }

    private MySqlLibraryContext CreateContext()
        => _fixture.CreateContext(new MySqlLibraryContext());
}
/// <summary>
/// Keeps the write tests of one engine in the same collection, so they never run against
/// the database at the same time.
/// </summary>
[CollectionDefinition(nameof(MySqlWriteCollection), DisableParallelization = true)]
public class MySqlWriteCollection
{
}
