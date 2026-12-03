using FluentAssertions;
using SqlNative.Tests.PostgreSql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.PostgreSql;

/// <summary>
/// The read side of the PostgreSQL fixture. PostgreSQL supports schemas, so the same
/// structure lives in the default schema and in the "library" schema, and both are read.
/// </summary>
public class PostgreSqlReadTests : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public PostgreSqlReadTests(PostgreSqlFixture fixture) => _fixture = fixture;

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

        var books = ctx.PublicBooks.All();

        books.Should().HaveCount(3);
        books.Select(b => b.Title).Should().Contain(new[] { "Clean Code", "The Pragmatic Programmer", "Refactoring" });
    }

    [Fact]
    public void AllMembersAreSeeded()
    {
        using var ctx = CreateContext();

        var members = ctx.PublicMembers.All();

        members.Should().HaveCount(4);
        members.Should().Contain(m => m.FirstName == "Ada" && m.LastName == "Lovelace");
    }

    [Fact]
    public void ReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var reviews = ctx.PublicReviews.All();

        reviews.Should().HaveCount(5);
        reviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
    }

    [Fact]
    public void ReviewRatingsAreSeeded()
    {
        using var ctx = CreateContext();

        ctx.PublicReviewRatings.All().Should().HaveCount(5);
    }

    [Fact]
    public void TheExternalReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var externalReviews = ctx.PublicExternalReviews.All();

        externalReviews.Should().HaveCount(5);
        externalReviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
        externalReviews.Should().Contain(r => r.SourceType == "movie" && r.SourceId == "imdb-tt0111161");
    }

    [Fact]
    public void TheLibrarySchemaHoldsTheSameExternalReviews()
    {
        using var ctx = CreateContext();

        var publicReviews = ctx.PublicExternalReviews.All()
            .Select(r => (r.SourceId, r.SourceType)).OrderBy(r => r.SourceId).ToList();
        var libraryReviews = ctx.LibraryExternalReviews.All()
            .Select(r => (r.SourceId, r.SourceType)).OrderBy(r => r.SourceId).ToList();

        libraryReviews.Should().Equal(publicReviews);
    }

    [Fact]
    public void TheTableNameWithASpaceIsQuoted()
    {
        var structure = new PublicExternalReviews();

        structure.TableName.Should().Be("external reviews");
        structure.QuotedTableName.Should().Be("public.\"external reviews\"");
    }

    [Fact]
    public void LoansAreSeeded()
    {
        using var ctx = CreateContext();

        var loans = ctx.PublicLoans.All();

        loans.Should().HaveCount(3);
        loans.Should().Contain(l => l.LoanId == 2 && l.FineAmount == 2.50m);
    }

    [Fact]
    public void TheLibrarySchemaHoldsTheSameRows()
    {
        using var ctx = CreateContext();

        var books = ctx.LibraryBooks.All();
        var members = ctx.LibraryMembers.All();
        var reviews = ctx.LibraryReviews.All();

        books.Should().HaveCount(3);
        members.Should().HaveCount(4);
        reviews.Should().HaveCount(5);
    }

    [Fact]
    public void TheTwoSchemasHoldTheSameData()
    {
        using var ctx = CreateContext();

        var publicBooks = ctx.PublicBooks.All().Select(b => b.Title).OrderBy(t => t).ToList();
        var libraryBooks = ctx.LibraryBooks.All().Select(b => b.Title).OrderBy(t => t).ToList();

        libraryBooks.Should().Equal(publicBooks);
    }

    [Fact]
    public void AFilteredSelectReturnsOnlyTheMatchingRows()
    {
        using var ctx = CreateContext();

        var books = ctx.PublicBooks.Select(b => $"{b.PublishYear} = @year", new { year = 1999 });

        books.Should().HaveCount(1);
        books[0].Title.Should().Be("The Pragmatic Programmer");
    }

    [Fact]
    public async Task TheCountMatchesTheNumberOfRows()
    {
        using var ctx = CreateContext();

        (await ctx.PublicBooks.CountAsync()).Should().Be(3);
    }

    [Fact]
    public void TheUuidColumnIsReadAsAGuid()
    {
        using var ctx = CreateContext();

        var books = ctx.PublicBooks.All();

        books.Should().Contain(b => b.ExternalId == Guid.Parse("11111111-1111-1111-1111-111111111111"));
    }

    [Fact]
    public void TheBooleanColumnIsReadAsABoolean()
    {
        using var ctx = CreateContext();

        var books = ctx.PublicBooks.All();

        books.Should().Contain(b => b.Title == "Clean Code" && b.BookAvailable == true);
        books.Should().Contain(b => b.Title == "Refactoring" && b.BookAvailable == false);
    }

    [Fact]
    public void TheColumnsWithSpacesAndDashesKeepTheirDatabaseName()
    {
        using var ctx = CreateContext();

        var books = ctx.PublicBooks.All();

        books.Should().Contain(b => b.BookPrice == 39.99m);
        books.Should().Contain(b => b.BookEdition == 1);
        books.Should().Contain(b => b.SummaryXml == "<summary>Software craftsmanship.</summary>");
    }

    [Fact]
    public async Task TheSeededRowCountMatchesTheSeedScript()
    {
        (await _fixture.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM books;")).Should().Be(3);
    }

    private PostgreSqlLibraryContext CreateContext()
        => _fixture.CreateContext(new PostgreSqlLibraryContext());
}
