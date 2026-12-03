using SqlNative;

namespace SqlNative.Tests.PostgreSql.Models
{
    public partial class PostgreSqlLibraryContext : PostgresContext
    {
        private LibraryBooksRepository? _LibraryBooks;

        public LibraryBooksRepository LibraryBooks => _LibraryBooks ??= new(this);

        private LibraryExternalReviewsRepository? _LibraryExternalReviews;

        public LibraryExternalReviewsRepository LibraryExternalReviews => _LibraryExternalReviews ??= new(this);

        private LibraryLoansRepository? _LibraryLoans;

        public LibraryLoansRepository LibraryLoans => _LibraryLoans ??= new(this);

        private LibraryMembersRepository? _LibraryMembers;

        public LibraryMembersRepository LibraryMembers => _LibraryMembers ??= new(this);

        private LibraryReviewsRepository? _LibraryReviews;

        public LibraryReviewsRepository LibraryReviews => _LibraryReviews ??= new(this);

        private LibraryReviewRatingsRepository? _LibraryReviewRatings;

        public LibraryReviewRatingsRepository LibraryReviewRatings => _LibraryReviewRatings ??= new(this);

        private PublicBooksRepository? _PublicBooks;

        public PublicBooksRepository PublicBooks => _PublicBooks ??= new(this);

        private PublicExternalReviewsRepository? _PublicExternalReviews;

        public PublicExternalReviewsRepository PublicExternalReviews => _PublicExternalReviews ??= new(this);

        private PublicLoansRepository? _PublicLoans;

        public PublicLoansRepository PublicLoans => _PublicLoans ??= new(this);

        private PublicMembersRepository? _PublicMembers;

        public PublicMembersRepository PublicMembers => _PublicMembers ??= new(this);

        private PublicReviewsRepository? _PublicReviews;

        public PublicReviewsRepository PublicReviews => _PublicReviews ??= new(this);

        private PublicReviewRatingsRepository? _PublicReviewRatings;

        public PublicReviewRatingsRepository PublicReviewRatings => _PublicReviewRatings ??= new(this);

    }
}
