using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MsSql.Models
{
    public partial class LibraryVwBookRatingSummary : MsSqlTableStructure
    {
        public override string TableName { get; } = "vw_book_rating_summary";
        public override string QuotedTableName { get; } = "library.vw_book_rating_summary";
        public override string Schema { get; } = "library";
        public TableColumn BookId { get; private set; }
        public TableColumn ReviewCount { get; private set; }
        public TableColumn AverageRating { get; private set; }
        public LibraryVwBookRatingSummary()
        {
            BookId = new MsSqlColumn("book_id", false, "int", typeof(int), 10, this);
            ReviewCount = new MsSqlColumn("review_count", false, "int", typeof(int), 10, this);
            AverageRating = new MsSqlColumn("average_rating", false, "float", typeof(double), 53, this);
        }
    }

    public partial class LibraryVwBookRatingSummaryRow : TableRow
    {
        public int BookId { get; set; }
        public int? ReviewCount { get; set; }
        public double? AverageRating { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "book_id"),
            SafeGetOrdinal(reader, "review_count"),
            SafeGetOrdinal(reader, "average_rating")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) BookId = Convert.ToInt32(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) ReviewCount = Convert.ToInt32(reader.GetValue(orders[1]));
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) AverageRating = Convert.ToDouble(reader.GetValue(orders[2]));
        }
    }

    public partial class LibraryVwBookRatingSummaryRepository : TableRepositoryMsSql<LibraryVwBookRatingSummaryRow, LibraryVwBookRatingSummary>
    {
        private readonly MsSqlLibraryContext ctx;

        public LibraryVwBookRatingSummaryRepository(MsSqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<LibraryVwBookRatingSummaryRow> rows, CancellationToken ct = default)
        {
            throw new NotImplementedException("DeleteAsync is not supported: the object is a view and is read-only.");
        }

        public override Task<int> InsertAsync(List<LibraryVwBookRatingSummaryRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
        {
            throw new NotImplementedException("InsertAsync is not supported: the object is a view and is read-only.");
        }

        public override async Task<int> UpdateAsync(List<LibraryVwBookRatingSummaryRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
        {
            throw new NotImplementedException("UpdateAsync is not supported: the object is a view and is read-only.");
        }

        protected override bool IsPrimaryKeySet(LibraryVwBookRatingSummaryRow item)
        {
            // The table has no primary key, so the key is never considered set.
            return false;
        }
    }
}
