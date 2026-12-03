using FluentAssertions;
using SqlNative.Tests.Oracle.Models;
using Xunit;

namespace SqlNative.Tests.Oracle;

/// <summary>
/// The read side of the Oracle fixture. Oracle's schema is the connected user, so the
/// tables are not schema-prefixed and the model classes carry no schema either.
/// </summary>
public class OracleReadTests : IClassFixture<OracleFixture>
{
    private readonly OracleFixture _fixture;

    public OracleReadTests(OracleFixture fixture) => _fixture = fixture;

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

        var books = ctx.Books.All();

        books.Should().HaveCount(3);
        books.Select(b => b.Title).Should().Contain(new[] { "Clean Code", "The Pragmatic Programmer", "Refactoring" });
    }

    [Fact]
    public void AllMembersAreSeeded()
    {
        using var ctx = CreateContext();

        var members = ctx.Members.All();

        members.Should().HaveCount(4);
        members.Should().Contain(m => m.FirstName == "Ada" && m.LastName == "Lovelace");
    }

    [Fact]
    public void ReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var reviews = ctx.Reviews.All();

        reviews.Should().HaveCount(5);
        reviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
    }

    [Fact]
    public void ReviewRatingsAreSeeded()
    {
        using var ctx = CreateContext();

        ctx.ReviewRatings.All().Should().HaveCount(5);
    }

    [Fact]
    public void TheExternalReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var externalReviews = ctx.ExternalReviews.All();

        externalReviews.Should().HaveCount(5);
        externalReviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
        externalReviews.Should().Contain(r => r.SourceType == "movie" && r.SourceId == "imdb-tt0111161");
    }

    [Fact]
    public void TheTableNameWithASpaceIsQuoted()
    {
        var structure = new ExternalReviews();

        structure.TableName.Should().Be("external reviews");
        structure.QuotedTableName.Should().Be("SQLNATIVE.\"external reviews\"");
    }

    [Fact]
    public void LoansAreSeeded()
    {
        using var ctx = CreateContext();

        var loans = ctx.Loans.All();

        loans.Should().HaveCount(3);
        loans.Should().Contain(l => l.LoanId == 2 && l.FineAmount == 2.50m);
    }

    [Fact]
    public void AFilteredSelectReturnsOnlyTheMatchingRows()
    {
        using var ctx = CreateContext();

        var books = ctx.Books.Select(b => $"{b.PublishYear} = :year", new { year = 1999 });

        books.Should().HaveCount(1);
        books[0].Title.Should().Be("The Pragmatic Programmer");
    }

    [Fact]
    public async Task TheCountMatchesTheNumberOfRows()
    {
        using var ctx = CreateContext();

        (await ctx.Books.CountAsync()).Should().Be(3);
    }

    [Fact]
    public void TheColumnsWithSpacesAndDashesKeepTheirDatabaseName()
    {
        using var ctx = CreateContext();

        var books = ctx.Books.All();

        books.Should().Contain(b => b.BookPrice == 39.99m);
        books.Should().Contain(b => b.BookEdition == 1);

        // Oracle keeps the line break of the XML literal, so the value is compared
        // without its trailing whitespace.
        books.Should().Contain(b => b.SummaryXml != null && b.SummaryXml.Trim() == "<summary>Software craftsmanship.</summary>");
    }

    [Fact]
    public void TheNumberColumnsAreReadAsDecimals()
    {
        using var ctx = CreateContext();

        var books = ctx.Books.All();

        // Oracle's NUMBER is exact and unconstrained, so it maps to decimal.
        books.Should().Contain(b => b.BookId == 1);
        books.Should().Contain(b => b.BookPrice == 39.99m);
    }

    [Fact]
    public async Task TheSeededRowCountMatchesTheSeedScript()
    {
        (await _fixture.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM books")).Should().Be(3);
    }

    private OracleLibraryContext CreateContext()
        => _fixture.CreateContext(new OracleLibraryContext());
}