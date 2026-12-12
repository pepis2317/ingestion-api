using System.Runtime.CompilerServices;

namespace ingestion_api.Services
{
    public abstract class BaseCsvIngester<TRecord> : ICsvIngester
    {
        private readonly ILogger _logger;

        protected BaseCsvIngester(ILogger logger)
        {
            _logger = logger;
        }

        public abstract IAsyncEnumerable<TRecord> ImportCsvAsync(
            Stream stream,
            [EnumeratorCancellation] CancellationToken ct
        );
        public abstract Task<(long Inserted, long Updated)> InsertToDbAsync(
            IReadOnlyList<TRecord> batch,
            CancellationToken ct
        );

        public async Task<string> IngestAsync(Stream stream, CancellationToken ct = default)
        {
            long inserted = 0,
                updated = 0;
            try
            {
                await foreach (
                    var batch in ImportCsvAsync(stream, ct).Chunk(50_000).WithCancellation(ct)
                )
                {
                    var (Inserted, Updated) = await InsertToDbAsync(batch, ct);
                    inserted += Inserted;
                    updated += Updated;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{Ingester} failed after committing {Inserted} inserts and {Updated} updates",
                    GetType().Name,
                    inserted,
                    updated
                );
                throw;
            }
            return $"Inserted {inserted}, updated {updated}";
        }
    }
}
