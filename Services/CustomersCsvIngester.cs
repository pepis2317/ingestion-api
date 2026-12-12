using System.Runtime.CompilerServices;
using CsvHelper;
using ingestion_api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ingestion_api.Services
{
    public class CustomersCsvIngester<TContext> : BaseCsvIngester<Customer>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;
        private const string COLS = """ "Id", "Name", "Address", "Province", "Phone" """;

        public CustomersCsvIngester(TContext db, ILogger<CustomersCsvIngester<TContext>> logger)
            : base(logger)
        {
            _db = db;
        }

        public override async IAsyncEnumerable<Customer> ImportCsvAsync(
            Stream stream,
            [EnumeratorCancellation] CancellationToken ct
        )
        {
            var options = new CsvReaderOptions { Separator = ';' };
            await using var reader = CsvReader.Create(stream, options);
            await foreach (var i in reader.GetRecordsAsync<CsvCustomer>(ct))
            {
                yield return new Customer
                {
                    Id = i.Id,
                    Name = i.Name,
                    Address = i.Address,
                    Province = i.Province,
                    Phone = i.Phone,
                };
            }
        }

        public override async Task<(long Inserted, long Updated)> InsertToDbAsync(
            IReadOnlyList<Customer> batch,
            CancellationToken ct
        )
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            var conn = (NpgsqlConnection)_db.Database.GetDbConnection();
            await _db.Database.ExecuteSqlRawAsync(
                $"""CREATE TEMP TABLE tmp_customers ON COMMIT DROP AS SELECT {COLS} FROM "Customers" WITH NO DATA""",
                ct
            );

            await using (
                var writer = await conn.BeginBinaryImportAsync(
                    $"COPY tmp_customers ({COLS}) FROM STDIN (FORMAT BINARY)",
                    ct
                )
            )
            {
                foreach (var s in batch)
                {
                    await writer.StartRowAsync(ct);
                    await writer.WriteAsync(s.Id, ct);
                    await writer.WriteAsync(s.Name, ct);
                    await writer.WriteAsync(s.Address, ct);
                    await writer.WriteAsync(s.Province, ct);
                    await writer.WriteAsync(s.Phone, ct);
                }
                await writer.CompleteAsync(ct);
            }

            await using var cmd = new NpgsqlCommand(
                $"""
                WITH upserted AS (
                    INSERT INTO "Customers" AS t ("CreatedAt", {COLS})
                    SELECT now(), {COLS} FROM tmp_customers
                    ORDER BY "Id"
                    ON CONFLICT ("Id") DO UPDATE SET
                        "Name" = EXCLUDED."Name",
                        "Address" = EXCLUDED."Address",
                        "City" = EXCLUDED."City",
                        "Province" = EXCLUDED."Province",
                        "Phone" = EXCLUDED."Phone",
                        "UpdatedAt" = now()
                    WHERE (t."Name", t."Address", t."City", t."Province", t."Phone")
                        IS DISTINCT FROM
                            (EXCLUDED."Name", EXCLUDED."Address", EXCLUDED."City", EXCLUDED."Province", EXCLUDED."Phone")
                    RETURNING (xmax = 0) AS inserted
                )
                SELECT count(*) FILTER (WHERE inserted),
                       count(*) FILTER (WHERE NOT inserted)
                FROM upserted
                """,
                conn
            );
            long inserted = 0;
            long updated = 0;
            await using (var result = await cmd.ExecuteReaderAsync(ct))
            {
                await result.ReadAsync(ct);
                inserted = result.GetInt64(0);
                updated = result.GetInt64(1);
            }

            await tx.CommitAsync(ct);
            return (inserted, updated);
        }
    }
}

[CsvRecord]
public partial class CsvCustomer
{
    [CsvColumn("Id")]
    public string Id { get; set; } = string.Empty;

    [CsvColumn("Name")]
    public string Name { get; set; } = string.Empty;

    [CsvColumn("Address")]
    public string? Address { get; set; }

    [CsvColumn("City")]
    public string? City { get; set; }

    [CsvColumn("Province")]
    public string? Province { get; set; }

    [CsvColumn("Phone")]
    public string? Phone { get; set; }
}
