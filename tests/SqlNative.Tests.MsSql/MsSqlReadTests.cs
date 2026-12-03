using FluentAssertions;
using SqlNative.Tests.MsSql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.MsSql;

/// <summary>
/// The read side of the SQL Server fixture. SQL Server supports schemas, so the same
/// structure lives in the "dbo" schema and in the "library" schema, and both are read.
/// </summary>
public class MsSqlReadTests : IClassFixture<MsSqlFixture>
{
    private readonly MsSqlFixture _fixture;

    public MsSqlReadTests(MsSqlFixture fixture) => _fixture = fixture;

    [Fact]
    public void TheDatabaseIsReachable()
    {
        _fixture.ShouldBeReachable();
        _fixture.Connection.State.Should().Be(System.Data.ConnectionState.Open);
    }

    [Fact]
    public void AllBooksAreSeeded()
    {
        using var ctx = CreateContext();

        var books = ctx.DboBooks.All();

        books.Should().HaveCount(3);
        books.Select(b => b.Title).Should().Contain(new[] { "Clean Code", "The Pragmatic Programmer", "Refactoring" });
    }

    [Fact]
    public void AllMembersAreSeeded()
    {
        using var ctx = CreateContext();

        var members = ctx.DboMembers.All();

        members.Should().HaveCount(4);
        members.Should().Contain(m => m.FirstName == "Ada" && m.LastName == "Lovelace");
    }

    [Fact]
    public void ReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var reviews = ctx.DboReviews.All();

        reviews.Should().HaveCount(5);
        reviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
    }

    [Fact]
    public void ReviewRatingsAreSeeded()
    {
        using var ctx = CreateContext();

        ctx.DboReviewRatings.All().Should().HaveCount(5);
    }

    [Fact]
    public void TheExternalReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var externalReviews = ctx.DboExternalReviews.All();

        externalReviews.Should().HaveCount(5);
        externalReviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
        externalReviews.Should().Contain(r => r.SourceType == "book" && r.SourceId == "amazon-9780132350884");
    }

    [Fact]
    public void TheLibrarySchemaHoldsTheSameExternalReviews()
    {
        using var ctx = CreateContext();

        var dboReviews = ctx.DboExternalReviews.All()
            .Select(r => (r.SourceId, r.SourceType)).OrderBy(r => r.SourceId).ToList();
        var libraryReviews = ctx.LibraryExternalReviews.All()
            .Select(r => (r.SourceId, r.SourceType)).OrderBy(r => r.SourceId).ToList();

        libraryReviews.Should().Equal(dboReviews);
    }

    [Fact]
    public void TheTableNameWithASpaceIsQuoted()
    {
        var structure = new DboExternalReviews();

        structure.TableName.Should().Be("external reviews");
        structure.QuotedTableName.Should().Be("dbo.[external reviews]");
    }

    [Fact]
    public void LoansAreSeeded()
    {
        using var ctx = CreateContext();

        var loans = ctx.DboLoans.All();

        loans.Should().HaveCount(3);
        loans.Should().Contain(l => l.LoanId == 2 && l.FineAmount == 2.50m);
    }

    [Fact]
    public void TheLibrarySchemaHoldsTheSameRows()
    {
        using var ctx = CreateContext();

        ctx.LibraryBooks.All().Should().HaveCount(3);
        ctx.LibraryMembers.All().Should().HaveCount(4);
        ctx.LibraryReviews.All().Should().HaveCount(5);
    }

    [Fact]
    public void TheTwoSchemasHoldTheSameData()
    {
        using var ctx = CreateContext();

        var dboBooks = ctx.DboBooks.All().Select(b => b.Title).OrderBy(t => t).ToList();
        var libraryBooks = ctx.LibraryBooks.All().Select(b => b.Title).OrderBy(t => t).ToList();

        libraryBooks.Should().Equal(dboBooks);
    }

    [Fact]
    public void AFilteredSelectReturnsOnlyTheMatchingRows()
    {
        using var ctx = CreateContext();

        var books = ctx.DboBooks.Select(b => $"{b.PublishYear} = @year", new { year = 1999 });

        books.Should().HaveCount(1);
        books[0].Title.Should().Be("The Pragmatic Programmer");
    }

    [Fact]
    public async Task TheCountMatchesTheNumberOfRows()
    {
        using var ctx = CreateContext();

        (await ctx.DboBooks.CountAsync()).Should().Be(3);
    }

    [Fact]
    public void TheUniqueIdentifierColumnIsReadAsAGuid()
    {
        using var ctx = CreateContext();

        var books = ctx.DboBooks.All();

        books.Should().Contain(b => b.ExternalId == Guid.Parse("11111111-1111-1111-1111-111111111111"));
    }

    [Fact]
    public void TheBooleanColumnIsReadAsABoolean()
    {
        using var ctx = CreateContext();

        var books = ctx.DboBooks.All();

        books.Should().Contain(b => b.Title == "Clean Code" && b.BookAvailable == true);
        books.Should().Contain(b => b.Title == "Refactoring" && b.BookAvailable == false);
    }

    [Fact]
    public void TheColumnsWithSpacesAndDashesKeepTheirDatabaseName()
    {
        using var ctx = CreateContext();

        var books = ctx.DboBooks.All();

        books.Should().Contain(b => b.BookPrice == 39.99m);
        books.Should().Contain(b => b.BookEdition == 1);
        books.Should().Contain(b => b.SummaryXml == "<summary>Software craftsmanship.</summary>");
    }

    [Fact]
    public void TheViewIsGeneratedForSqlServer()
    {
        using var ctx = CreateContext();

        var rows = ctx.DboVwBookRatingSummary.All();

        rows.Should().NotBeEmpty();
        rows.Should().Contain(r => r.BookId == 1);
    }

    [Fact]
    public async Task TheSeededRowCountMatchesTheSeedScript()
    {
        (await _fixture.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM dbo.books;")).Should().Be(3);
    }

    private MsSqlLibraryContext CreateContext()
        => _fixture.CreateContext(new MsSqlLibraryContext());
}
