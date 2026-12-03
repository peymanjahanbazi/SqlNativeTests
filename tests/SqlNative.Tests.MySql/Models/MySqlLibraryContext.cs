using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class MySqlLibraryContext : MySqlContext
    {
        private BooksRepository? _Books;

        public BooksRepository Books => _Books ??= new(this);

        private ExternalReviewsRepository? _ExternalReviews;

        public ExternalReviewsRepository ExternalReviews => _ExternalReviews ??= new(this);

        private LoansRepository? _Loans;

        public LoansRepository Loans => _Loans ??= new(this);

        private MembersRepository? _Members;

        public MembersRepository Members => _Members ??= new(this);

        private ReviewsRepository? _Reviews;

        public ReviewsRepository Reviews => _Reviews ??= new(this);

        private ReviewRatingsRepository? _ReviewRatings;

        public ReviewRatingsRepository ReviewRatings => _ReviewRatings ??= new(this);

        private VwBookRatingSummaryRepository? _VwBookRatingSummary;

        public VwBookRatingSummaryRepository VwBookRatingSummary => _VwBookRatingSummary ??= new(this);

    }
}
