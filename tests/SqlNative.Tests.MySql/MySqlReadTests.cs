using FluentAssertions;
using SqlNative.Tests.MySql.Models;
using SqlNative.Tests.Shared;
using Xunit;

namespace SqlNative.Tests.MySql;

/// <summary>
/// The read side of the MySQL fixture: the seeded rows are selected through the generated
/// models and through raw SQL.
/// </summary>
public class MySqlReadTests : IClassFixture<MySqlFixture>
{
    private readonly MySqlFixture _fixture;

    public MySqlReadTests(MySqlFixture fixture) => _fixture = fixture;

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

        var ratings = ctx.ReviewRatings.All();

        ratings.Should().HaveCount(5);
    }

    [Fact]
    public void TheExternalReviewsAreSeeded()
    {
        using var ctx = CreateContext();

        var externalReviews = ctx.ExternalReviews.All();

        externalReviews.Should().HaveCount(5);
        externalReviews.Should().OnlyContain(r => r.Rating >= 1 && r.Rating <= 5);
        externalReviews.Should().Contain(r => r.SourceType == "book" && r.SourceId == "amazon-9780132350884");
    }

    [Fact]
    public void TheTableNameWithASpaceIsQuoted()
    {
        var structure = new ExternalReviews();

        structure.TableName.Should().Be("external reviews");
        structure.QuotedTableName.Should().Be("`external reviews`");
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

        var books = ctx.Books.Select(b => $"{b.PublishYear} = @year", new { year = 1999 });

        books.Should().HaveCount(1);
        books[0].Title.Should().Be("The Pragmatic Programmer");
        books[0].PublishYear.Should().Be(1999);
    }

    [Fact]
    public async Task TheCountMatchesTheNumberOfRows()
    {
        using var ctx = CreateContext();

        var count = await ctx.Books.CountAsync();

        count.Should().Be(3);
    }

    [Fact]
    public void TheColumnsWithSpacesAndDashesKeepTheirDatabaseName()
    {
        using var ctx = CreateContext();

        var books = ctx.Books.All();

        books.Should().Contain(b => b.BookPrice == 39.99m);
        books.Should().Contain(b => b.BookEdition == 1);
        books.Should().Contain(b => b.SummaryXml == "<summary>Software craftsmanship.</summary>");
    }

    [Fact]
    public void TheViewSummarisesTheReviewsPerBook()
    {
        using var ctx = CreateContext();

        var rows = ctx.VwBookRatingSummary.All();

        rows.Should().NotBeEmpty();
        rows.Should().Contain(r => r.BookId == 1);
    }

    [Fact]
    public async Task TheSeededRowCountMatchesTheSeedScript()
    {
        var count = await _fixture.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM books;");

        count.Should().Be(3);
    }

    private MySqlLibraryContext CreateContext()
        => _fixture.CreateContext(new MySqlLibraryContext());
}
