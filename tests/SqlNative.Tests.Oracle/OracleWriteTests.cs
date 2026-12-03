using FluentAssertions;
using SqlNative.Tests.Oracle.Models;
using Xunit;

namespace SqlNative.Tests.Oracle;

/// <summary>
/// The write side of the Oracle fixture. The rows are written through the generated
/// repositories.
/// </summary>
/// <remarks>
/// Every test removes the rows it created, also when it fails, so the seeded rows of the
/// fixture stay the only ones in the table.
/// </remarks>
[Collection(nameof(OracleWriteCollection))]
public class OracleWriteTests : IClassFixture<OracleFixture>
{
    private readonly OracleFixture _fixture;

    public OracleWriteTests(OracleFixture fixture) => _fixture = fixture;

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
            BookAvailable = 1,
            LanguageCode = "en",
        };

        try
        {
            await ctx.Books.InsertAsync(row, OperationOptions.None);

            var stored = ctx.Books.Select(b => $"{b.BookId} = :id", new { id = row.BookId });
            stored.Should().HaveCount(1);
            stored[0].Title.Should().Be("Working Effectively with Legacy Code");
        }
        finally
        {
            await ctx.Books.DeleteAsync(row);
        }

        ctx.Books.Select(b => $"{b.BookId} = :id", new { id = row.BookId }).Should().BeEmpty();
    }

    [Fact]
    public async Task ARowIsUpdated()
    {
        using var ctx = CreateContext();

        var row = new MembersRow
        {
            MemberId = 9003,
            FirstName = "Temp",
            LastName = "User",
            Status = "active",
            LoyaltyPoints = 10,
        };

        try
        {
            await ctx.Members.InsertAsync(row, OperationOptions.None);

            row.FirstName = "Updated";
            row.LoyaltyPoints = 99;
            await ctx.Members.UpdateAsync(row);

            var stored = ctx.Members.Select(m => $"{m.MemberId} = :id", new { id = row.MemberId });
            stored.Should().HaveCount(1);
            stored[0].FirstName.Should().Be("Updated");
            stored[0].LoyaltyPoints.Should().Be(99);
        }
        finally
        {
            await ctx.Members.DeleteAsync(row);
        }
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

        try
        {
            var affected = await ctx.Members.InsertAsync(rows, OperationOptions.None);

            affected.Should().Be(3);
            ctx.Members.Select(m => $"{m.MemberId} > :id", new { id = 9100 }).Should().HaveCount(3);
        }
        finally
        {
            await ctx.Members.DeleteAsync(rows);
        }
    }

    [Fact]
    public async Task RowsAreDeletedByAPredicate()
    {
        using var ctx = CreateContext();

        var rows = new List<MembersRow>
        {
            new() { MemberId = 9201, FirstName = "Doomed", Status = "active" },
            new() { MemberId = 9202, FirstName = "Doomed", Status = "active" },
        };

        try
        {
            await ctx.Members.InsertAsync(rows, OperationOptions.None);

            var deleted = await ctx.Members.DeleteAsync(m => $"{m.MemberId} > 9200");

            deleted.Should().Be(2);
            ctx.Members.Select(m => $"{m.MemberId} > :id", new { id = 9200 }).Should().BeEmpty();
        }
        finally
        {
            await ctx.Members.DeleteAsync(rows);
        }
    }

    [Fact]
    public async Task ARowWithAStringPrimaryKeyIsInsertedUpdatedAndRemoved()
    {
        using var ctx = CreateContext();

        // The primary key of this table is made of two VARCHAR2 columns, so both of
        // them have to be supplied by the application.
        var row = new ExternalReviewsRow
        {
            SourceId = "isbn-9780000000001",
            SourceType = "book",
            Rating = 4,
            Comment = "A row with a composite string key.",
        };

        try
        {
            await ctx.ExternalReviews.InsertAsync(row, OperationOptions.None);

            var stored = ctx.ExternalReviews.Select(r => $"{r.SourceId} = :id", new { id = row.SourceId });
            stored.Should().HaveCount(1);
            stored[0].SourceType.Should().Be("book");
            stored[0].Rating.Should().Be(4);

            row.Rating = 5;
            row.Comment = "Updated.";
            await ctx.ExternalReviews.UpdateAsync(row);

            var updated = ctx.ExternalReviews.Select(r => $"{r.SourceId} = :id", new { id = row.SourceId });
            updated.Should().HaveCount(1);
            updated[0].Rating.Should().Be(5);
            updated[0].Comment.Should().Be("Updated.");
        }
        finally
        {
            await ctx.ExternalReviews.DeleteAsync(row);
        }

        ctx.ExternalReviews.Select(r => $"{r.SourceId} = :id", new { id = row.SourceId }).Should().BeEmpty();
    }

    private OracleLibraryContext CreateContext()
        => _fixture.CreateContext(new OracleLibraryContext());
}

/// <summary>
/// Keeps the write tests of one engine in the same collection, so they never run against
/// the database at the same time.
/// </summary>
[CollectionDefinition(nameof(OracleWriteCollection), DisableParallelization = true)]
public class OracleWriteCollection
{
}