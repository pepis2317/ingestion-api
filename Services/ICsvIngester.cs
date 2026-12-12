namespace ingestion_api.Services
{
    public interface ICsvIngester
    {
        Task<string> IngestAsync(Stream stream, CancellationToken ct = default);
    }
}
