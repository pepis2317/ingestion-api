namespace ingestion_api.Services
{
    public interface ICacheService
    {
        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
        public Task<T?> GetAsync<T>(string key);
        public Task<Dictionary<string, T>> GetManyAsync<T>(IReadOnlyList<string> keys);
        public Task SetManyAsync<T>(
            IEnumerable<KeyValuePair<string, T>> items,
            TimeSpan? expiry = null
        );
        public Task<long> IncrementAsync(string key);
    }
}
