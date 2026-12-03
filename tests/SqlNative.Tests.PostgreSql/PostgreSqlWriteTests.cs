using FluentAssertions;
using SqlNative.Tests.PostgreSql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.PostgreSql;

/// <summary>
/// The write side of the PostgreSQL fixture. The rows are written through the generated
/// repositories, in the default schema and in the "library" schema.
/// </summary>
[Collection(nameof(PostgreSqlWriteCollection))]
public class PostgreSqlWriteTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public PostgreSqlWriteTests(PostgreSqlFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task ARowIsInsertedAndRemoved()
    {
        using var ctx = CreateContext();

        var row = new PublicBooksRow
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

        await ctx.PublicBooks.InsertAsync(row, OperationOptions.None);

        var stored = ctx.PublicBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Title.Should().Be("Working Effectively with Legacy Code");

        await ctx.PublicBooks.DeleteAsync(row);

        ctx.PublicBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().BeEmpty();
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

        // The row is only in the "library" schema, not in the default one.
        ctx.PublicMembers.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId }).Should().BeEmpty();

        await ctx.LibraryMembers.DeleteAsync(row);
    }

    [Fact]
    public async Task ARowIsUpdated()
    {
        using var ctx = CreateContext();

        var row = new PublicMembersRow
        {
            MemberId = 9003,
            FirstName = "Temp",
            LastName = "User",
            Status = "active",
            LoyaltyPoints = 10,
        };

        await ctx.PublicMembers.InsertAsync(row, OperationOptions.None);

        row.FirstName = "Updated";
        row.LoyaltyPoints = 99;
        await ctx.PublicMembers.UpdateAsync(row);

        var stored = ctx.PublicMembers.Select(m => $"{m.MemberId} = @id", new { id = row.MemberId });
        stored.Should().HaveCount(1);
        stored[0].FirstName.Should().Be("Updated");
        stored[0].LoyaltyPoints.Should().Be(99);

        await ctx.PublicMembers.DeleteAsync(row);
    }

    [Fact]
    public async Task SeveralRowsAreInsertedInOneStatement()
    {
        using var ctx = CreateContext();

        var rows = new List<PublicMembersRow>
        {
            new() { MemberId = 9101, FirstName = "Bulk", LastName = "One", Status = "active" },
            new() { MemberId = 9102, FirstName = "Bulk", LastName = "Two", Status = "active" },
            new() { MemberId = 9103, FirstName = "Bulk", LastName = "Three", Status = "inactive" },
        };

        var affected = await ctx.PublicMembers.InsertAsync(rows, OperationOptions.None);

        affected.Should().Be(3);
        ctx.PublicMembers.Select(m => $"{m.MemberId} > @id", new { id = 9100 }).Should().HaveCount(3);

        await ctx.PublicMembers.DeleteAsync(rows);
    }

    [Fact]
    public async Task RowsAreDeletedByAPredicate()
    {
        using var ctx = CreateContext();

        await ctx.PublicMembers.InsertAsync(new List<PublicMembersRow>
        {
            new() { MemberId = 9201, FirstName = "Doomed", Status = "active" },
            new() { MemberId = 9202, FirstName = "Doomed", Status = "active" },
        }, OperationOptions.None);

        var deleted = await ctx.PublicMembers.DeleteAsync(m => $"{m.MemberId} > 9200");

        deleted.Should().Be(2);
        ctx.PublicMembers.Select(m => $"{m.MemberId} > @id", new { id = 9200 }).Should().BeEmpty();
    }

    [Fact]
    public async Task InsertOrUpdateInsertsWhenTheKeyIsNotSetAndUpdatesWhenItIs()
    {
        using var ctx = CreateContext();

        // The key is not set, so the row is inserted and the database assigns one.
        var row = new PublicBooksRow
        {
            Title = "Insert Or Update",
            PublishYear = 2024,
            LanguageCode = "en",
        };

        await ctx.PublicBooks.InsertOrUpdateAsync(new List<PublicBooksRow> { row }, OperationOptions.LoadAndSkip);
        row.BookId.Should().BeGreaterThan(0);

        ctx.PublicBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId }).Should().HaveCount(1);

        // The key is set now, so the same row is updated.
        row.Publisher = "Updated Publisher";
        await ctx.PublicBooks.InsertOrUpdateAsync(new List<PublicBooksRow> { row }, OperationOptions.None);

        var stored = ctx.PublicBooks.Select(b => $"{b.BookId} = @id", new { id = row.BookId });
        stored.Should().HaveCount(1);
        stored[0].Publisher.Should().Be("Updated Publisher");

        await ctx.PublicBooks.DeleteAsync(row);
    }

    [Fact]
    public async Task ARowWithAStringPrimaryKeyIsInsertedUpdatedAndRemoved()
    {
        using var ctx = CreateContext();

        // The primary key of this table is made of two VARCHAR columns, so both of
        // them have to be supplied by the application.
        var row = new PublicExternalReviewsRow
        {
            SourceId = "isbn-9780000000001",
            SourceType = "book",
            Rating = 4,
            Comment = "A row with a composite string key.",
        };

        await ctx.PublicExternalReviews.InsertAsync(row, OperationOptions.None);

        var stored = ctx.PublicExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        stored.Should().HaveCount(1);
        stored[0].SourceType.Should().Be("book");
        stored[0].Rating.Should().Be(4);

        row.Rating = 5;
        row.Comment = "Updated.";
        await ctx.PublicExternalReviews.UpdateAsync(row);

        var updated = ctx.PublicExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId });
        updated.Should().HaveCount(1);
        updated[0].Rating.Should().Be(5);
        updated[0].Comment.Should().Be("Updated.");

        await ctx.PublicExternalReviews.DeleteAsync(row);

        ctx.PublicExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId }).Should().BeEmpty();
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

        // The row is only in the "library" schema, not in the default one.
        ctx.PublicExternalReviews.Select(r => $"{r.SourceId} = @id", new { id = row.SourceId }).Should().BeEmpty();

        await ctx.LibraryExternalReviews.DeleteAsync(row);
    }

    private PostgreSqlLibraryContext CreateContext()
        => _fixture.CreateContext(new PostgreSqlLibraryContext());
}

/// <summary>
/// Keeps the write tests of one engine in the same collection, so they never run against
/// the database at the same time.
/// </summary>
[CollectionDefinition(nameof(PostgreSqlWriteCollection), DisableParallelization = true)]
public class PostgreSqlWriteCollection
{
}