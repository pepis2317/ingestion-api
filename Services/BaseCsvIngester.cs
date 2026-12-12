namespace ingestion_api.Services
{
    public class CsvIngestionException : Exception
    {
        public string Stage { get; }

        public CsvIngestionException(string stage, string message, Exception inner)
            : base(message, inner)
        {
            Stage = stage;
        }
    }

    public abstract class BaseCsvIngester<TRecord> : ICsvIngester
    {
        private readonly ILogger _logger;

        protected BaseCsvIngester(ILogger logger)
        {
            _logger = logger;
        }

        public abstract Task<IReadOnlyList<TRecord>> ImportCsvAsync(
            Stream stream,
            CancellationToken ct
        );
        public abstract Task<string> InsertToDbAsync(
            IReadOnlyList<TRecord> records,
            CancellationToken ct
        );

        public async Task<string> IngestAsync(Stream stream, CancellationToken ct = default)
        {
            IReadOnlyList<TRecord> records;
            try
            {
                records = await ImportCsvAsync(stream, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{GetType().Name} failed during CSV parsing");
                throw new CsvIngestionException("Import", "Failed to parse CSV", ex);
            }

            string? message;
            try
            {
                message = await InsertToDbAsync(records, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{GetType().Name} failed during DB insert");
                throw new CsvIngestionException("Insert", "Failed to save records", ex);
            }
            return message;
        }
    }
}
