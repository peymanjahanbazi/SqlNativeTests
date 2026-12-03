using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SqlNative;

namespace SqlNative.Tests.MySql.Models
{
    public partial class VwBookRatingSummary : MySqlTableStructure
    {
        public override string TableName { get; } = "vw_book_rating_summary";
        public override string QuotedTableName { get; } = "vw_book_rating_summary";
        public TableColumn BookId { get; private set; }
        public TableColumn ReviewCount { get; private set; }
        public TableColumn AverageRating { get; private set; }
        public VwBookRatingSummary()
        {
            BookId = new MySqlColumn("book_id", false, "int", typeof(int), 10, this);
            ReviewCount = new MySqlColumn("review_count", false, "bigint", typeof(long), 19, this);
            AverageRating = new MySqlColumn("average_rating", false, "decimal(14,4)", typeof(decimal), 14, this);
        }
    }

    public partial class VwBookRatingSummaryRow : TableRow
    {
        public int BookId { get; set; }
        public long ReviewCount { get; set; }
        public decimal? AverageRating { get; set; }

        public override int[] GetOrders(DbDataReader reader) => new[]
        {
            SafeGetOrdinal(reader, "book_id"),
            SafeGetOrdinal(reader, "review_count"),
            SafeGetOrdinal(reader, "average_rating")
        };

        public override void SetFields(DbDataReader reader, int[] orders)
        {
            if (orders[0] != -1 && !reader.IsDBNull(orders[0])) BookId = Convert.ToInt32(reader.GetValue(orders[0]));
            if (orders[1] != -1 && !reader.IsDBNull(orders[1])) ReviewCount = Convert.ToInt64(reader.GetValue(orders[1]));
            if (orders[2] != -1 && !reader.IsDBNull(orders[2])) AverageRating = Convert.ToDecimal(reader.GetValue(orders[2]));
        }
    }

    public partial class VwBookRatingSummaryRepository : TableRepositoryMySql<VwBookRatingSummaryRow, VwBookRatingSummary>
    {
        private readonly MySqlLibraryContext ctx;

        public VwBookRatingSummaryRepository(MySqlLibraryContext ctx)
        {
            this.ctx = ctx;
        }

        public override SqlNativeContext Context => ctx;

        public override Task<int> DeleteAsync(List<VwBookRatingSummaryRow> rows, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public override async Task<int> InsertAsync(List<VwBookRatingSummaryRow> rows, OperationOptions options = OperationOptions.SkipPrimaryKey, CancellationToken ct = default)
        {
            if (rows == null || rows.Count == 0)
            {
                return 0;
            }

            var skipPrimaryKey = options == OperationOptions.SkipPrimaryKey || options == OperationOptions.LoadAndSkip;
            var loadRecord = options == OperationOptions.LoadRecord || options == OperationOptions.LoadAndSkip;

            if (loadRecord)
            {
                throw new NotImplementedException("Cannot load inserted rows: table has no primary key.");
            }

            var parameters = new Dictionary<string, object?>();
            var tuples = new List<string>();
            var index = 1;

            foreach (var item in rows)
            {
                var placeholders = new List<string>();

                placeholders.Add(ToLiteral(item.BookId));
                placeholders.Add(ToLiteral(item.ReviewCount));
                if (item.AverageRating == null)
                {
                    placeholders.Add("NULL");
                }
                else
                {
                    placeholders.Add(ToLiteral(item.AverageRating));
                }

                tuples.Add("(" + string.Join(", ", placeholders) + ")");
            }

            var affected = await Context.BuildQuery<VwBookRatingSummary>((q, e) => q
                .Config(() => e.DisableAlias = true)
                .Append($"INSERT INTO {e}")
                .Append($"({(skipPrimaryKey ? $"{e.BookId}, {e.ReviewCount}, {e.AverageRating}" : $"{e.BookId}, {e.ReviewCount}, {e.AverageRating}")})")
                .Append("VALUES " + string.Join(", ", tuples))
                .AddParameters(parameters)
                ).ExecuteNonQueryAsync(ct).ConfigureAwait(false);

            return affected;
        }

        public override async Task<int> UpdateAsync(List<VwBookRatingSummaryRow> rows, OperationOptions options = OperationOptions.None, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        protected override bool IsPrimaryKeySet(VwBookRatingSummaryRow item)
        {
            // The table has no primary key, so the key is never considered set.
            return false;
        }
    }
}
