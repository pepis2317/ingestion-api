using System.Runtime.CompilerServices;
using CsvHelper;
using ingestion_api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ingestion_api.Services
{
    public class ItemsCsvIngester<TContext> : BaseCsvIngester<Item>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;
        private const string COLS =
            """ "Code", "Name", "Type", "Brand", "Unit", "BasePrice", "SellPrice" """;

        public ItemsCsvIngester(TContext db, ILogger<ItemsCsvIngester<TContext>> logger)
            : base(logger)
        {
            _db = db;
        }

        public override async IAsyncEnumerable<Item> ImportCsvAsync(
            Stream stream,
            [EnumeratorCancellation] CancellationToken ct
        )
        {
            var options = new CsvReaderOptions { Separator = ';' };
            await using var reader = CsvReader.Create(stream, options);
            await foreach (var i in reader.GetRecordsAsync<CsvItem>(ct))
            {
                yield return new Item
                {
                    Code = i.Code,
                    Name = i.Name,
                    Type = i.Type,
                    Brand = i.Brand,
                    Unit = i.Unit,
                    BasePrice = i.BasePrice,
                    SellPrice = i.SellPrice,
                };
            }
        }

        public override async Task<(long Inserted, long Updated)> InsertToDbAsync(
            IReadOnlyList<Item> batch,
            CancellationToken ct
        )
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            var conn = (NpgsqlConnection)_db.Database.GetDbConnection();
            await _db.Database.ExecuteSqlRawAsync(
                $"""CREATE TEMP TABLE tmp_items ON COMMIT DROP AS SELECT {COLS} FROM "Items" WITH NO DATA""",
                ct
            );

            await using (
                var writer = await conn.BeginBinaryImportAsync(
                    $"COPY tmp_items ({COLS}) FROM STDIN (FORMAT BINARY)",
                    ct
                )
            )
            {
                foreach (var i in batch)
                {
                    await writer.StartRowAsync(ct);
                    await writer.WriteAsync(i.Code, ct);
                    await writer.WriteAsync(i.Name, ct);
                    await writer.WriteAsync(i.Type, ct);
                    await writer.WriteAsync(i.Brand, ct);
                    await writer.WriteAsync(i.Unit, ct);
                    await writer.WriteAsync(i.BasePrice, ct);
                    await writer.WriteAsync(i.SellPrice, ct);
                }
                await writer.CompleteAsync(ct);
            }

            await using var cmd = new NpgsqlCommand(
                $"""
                WITH upserted AS (
                    INSERT INTO "Items" AS t ("Id", "Stock", "CreatedAt", {COLS})
                    SELECT gen_random_uuid(), 0, now(), {COLS} FROM tmp_items
                    ORDER BY "Code"
                    ON CONFLICT ("Code") DO UPDATE SET
                        "Name" = EXCLUDED."Name",
                        "Type" = EXCLUDED."Type",
                        "Brand" = EXCLUDED."Brand",
                        "Unit" = EXCLUDED."Unit",
                        "BasePrice" = EXCLUDED."BasePrice",
                        "SellPrice" = EXCLUDED."SellPrice",
                        "UpdatedAt" = now()
                    WHERE (t."Name", t."Type", t."Brand", t."Unit", t."BasePrice", t."SellPrice")
                        IS DISTINCT FROM
                            (EXCLUDED."Name", EXCLUDED."Type", EXCLUDED."Brand", EXCLUDED."Unit", EXCLUDED."BasePrice", EXCLUDED."SellPrice")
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

    [CsvRecord]
    public partial class CsvItem
    {
        [CsvColumn("Number")]
        public int Number { get; set; }

        [CsvColumn("Code")]
        public string Code { get; set; } = string.Empty;

        [CsvColumn("Name")]
        public string Name { get; set; } = string.Empty;

        [CsvColumn("Type")]
        public string Type { get; set; } = string.Empty;

        [CsvColumn("Brand")]
        public string Brand { get; set; } = string.Empty;

        [CsvColumn("Quantity")]
        public int Quantity { get; set; }

        [CsvColumn("Unit")]
        public string Unit { get; set; } = string.Empty;

        [CsvColumn("Base Price")]
        public decimal BasePrice { get; set; }

        [CsvColumn("Sell Price")]
        public decimal SellPrice { get; set; }
    }
}
