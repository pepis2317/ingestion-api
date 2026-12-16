using System.Text.Json;
using StackExchange.Redis;

namespace ingestion_api.Services
{
    public class CacheService : ICacheService
    {
        private readonly IDatabase _db;

        public CacheService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                RedisValue json = await _db.StringGetAsync(key);
                return json.IsNullOrEmpty
                    ? default
                    : JsonSerializer.Deserialize<T>(json.ToString());
            }
            catch
            {
                return default;
            }
        }

        public async Task<Dictionary<string, T>> GetManyAsync<T>(IReadOnlyList<string> keys)
        {
            try
            {
                var redisKeys = keys.Select(k => (RedisKey)k).ToArray();
                RedisValue[] values = await _db.StringGetAsync(redisKeys);

                var result = new Dictionary<string, T>(keys.Count);
                for (int i = 0; i < keys.Count; i++)
                {
                    if (!values[i].IsNullOrEmpty)
                    {
                        var item = JsonSerializer.Deserialize<T>(values[i].ToString());
                        if (item != null)
                            result[keys[i]] = item;
                    }
                }
                return result;
            }
            catch
            {
                return [];
            }
        }

        public Task<long> IncrementAsync(string key)
        {
            return _db.StringIncrementAsync(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                await _db.StringSetAsync(
                    key,
                    JsonSerializer.Serialize(value),
                    expiry ?? TimeSpan.FromMinutes(5)
                );
            }
            catch { }
        }

        public async Task SetManyAsync<T>(
            IEnumerable<KeyValuePair<string, T>> items,
            TimeSpan? expiry = null
        )
        {
            try
            {
                var ttl = expiry ?? TimeSpan.FromMinutes(5);
                await Task.WhenAll(
                    items.Select(kv =>
                        _db.StringSetAsync(kv.Key, JsonSerializer.Serialize(kv.Value), ttl)
                    )
                );
            }
            catch { }
        }
    }
}
