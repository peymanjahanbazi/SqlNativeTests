using SqlNative;

namespace SqlNative.Tests.MsSql.Models
{
    public partial class MsSqlLibraryContext : MsSqlContext
    {
        private DboBooksRepository? _DboBooks;

        public DboBooksRepository DboBooks => _DboBooks ??= new(this);

        private DboExternalReviewsRepository? _DboExternalReviews;

        public DboExternalReviewsRepository DboExternalReviews => _DboExternalReviews ??= new(this);

        private DboLoansRepository? _DboLoans;

        public DboLoansRepository DboLoans => _DboLoans ??= new(this);

        private DboMembersRepository? _DboMembers;

        public DboMembersRepository DboMembers => _DboMembers ??= new(this);

        private DboReviewsRepository? _DboReviews;

        public DboReviewsRepository DboReviews => _DboReviews ??= new(this);

        private DboReviewRatingsRepository? _DboReviewRatings;

        public DboReviewRatingsRepository DboReviewRatings => _DboReviewRatings ??= new(this);

        private DboVwBookRatingSummaryRepository? _DboVwBookRatingSummary;

        public DboVwBookRatingSummaryRepository DboVwBookRatingSummary => _DboVwBookRatingSummary ??= new(this);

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

        private LibraryVwBookRatingSummaryRepository? _LibraryVwBookRatingSummary;

        public LibraryVwBookRatingSummaryRepository LibraryVwBookRatingSummary => _LibraryVwBookRatingSummary ??= new(this);

    }
}
