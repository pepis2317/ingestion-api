using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Models
{
    public class TkDbContext : BaseDbContext
    {
        public TkDbContext(DbContextOptions<TkDbContext> options)
            : base(options) { }
    }
}
