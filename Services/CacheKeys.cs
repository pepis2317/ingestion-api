using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ingestion_api.Models.Items;

namespace ingestion_api.Services
{
    public static class CacheKeys
    {
        public static string GetItems(GetItemsRequest r)
        {
            var raw = JsonSerializer.Serialize(
                new
                {
                    Query = r.Query?.Trim().ToLowerInvariant(),
                    r.Type,
                    r.Brand,
                    r.OrderBy,
                    r.Descending,
                    r.Page,
                    r.PageSize,
                }
            );

            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
            return $"get-items:{hash}";
        }
    }
}
