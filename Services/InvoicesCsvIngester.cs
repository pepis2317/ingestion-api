using System.Globalization;
using System.Runtime.CompilerServices;
using CsvHelper;
using ingestion_api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ingestion_api.Services
{
    public class InvoicesCsvIngester<TContext> : BaseCsvIngester<Invoice>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;

        private const string INVOICE_COLS =
            """ "Id", "Date", "CustomerId", "SalesRepId1", "SalesRepId2", "SalesRepId3", "SalesRepId4" """;
        private const string INVOICE_ITEM_COLS =
            """ "InvoiceId", "Quantity", "PriceSnapshot", "Discount1", "Discount2", "Discount3", "Discount4", "ItemId" """;

        public InvoicesCsvIngester(TContext db, ILogger<InvoicesCsvIngester<TContext>> logger)
            : base(logger)
        {
            _db = db;
        }

        private InvoiceItem ToInvoiceItem(CsvInvoice r, Dictionary<string, Guid> itemIds)
        {
            return new InvoiceItem
            {
                InvoiceId = r.Id,
                ItemId = itemIds[r.ItemCode],
                Quantity = r.Quantity,
                PriceSnapshot = decimal.Parse(
                    r.PriceSnapshot,
                    NumberStyles.Number,
                    new CultureInfo("id-ID")
                ),
                Discount1 = r.Discount1,
                Discount2 = r.Discount2,
                Discount3 = r.Discount3,
                Discount4 = r.Discount4,
            };
        }

        private string? CleanSalesRep(string r)
        {
            return r.Trim() == "-" ? null : r.Trim();
        }

        public override async IAsyncEnumerable<Invoice> ImportCsvAsync(
            Stream stream,
            [EnumeratorCancellation] CancellationToken ct
        )
        {
            var options = new CsvReaderOptions { Separator = ';' };
            await using var reader = CsvReader.Create(stream, options);
            var csvInvoices = await reader.GetRecordsAsync<CsvInvoice>(ct).ToListAsync(ct);
            var csvItemCodes = csvInvoices.Select(i => i.ItemCode).ToHashSet();
            var itemIdDict = await _db
                .Items.Where(i => csvItemCodes.Contains(i.Code))
                .ToDictionaryAsync(i => i.Code, i => i.Id, ct);
            var itemsNotFound = csvItemCodes.Where(c => !itemIdDict.ContainsKey(c)).ToList();
            if (itemsNotFound.Count > 0)
            {
                throw new InvalidDataException(
                    $"Unknown item codes: {string.Join(", ", itemsNotFound)}"
                );
            }

            var csvCustomerIds = csvInvoices.Select(i => i.CustomerId).ToHashSet();
            var customerIdSet = await _db
                .Customers.Select(i => i.Id)
                .Where(id => csvCustomerIds.Contains(id))
                .ToHashSetAsync();
            var customersNotFound = csvCustomerIds.Where(c => !customerIdSet.Contains(c)).ToList();
            if (customersNotFound.Count > 0)
            {
                throw new InvalidDataException(
                    $"Unknown customer ids: {string.Join(", ", customersNotFound)}"
                );
            }

            var csvSalesRepIds = csvInvoices
                .SelectMany(i =>
                    new[] { i.SalesRepId1, i.SalesRepId2, i.SalesRepId3, i.SalesRepId4 }
                )
                .Select(CleanSalesRep)
                .OfType<string>()
                .ToHashSet();
            var salesRepIdSet = await _db
                .SalesReps.Select(s => s.Id)
                .Where(id => csvSalesRepIds.Contains(id))
                .ToHashSetAsync();
            var salesRepsNotFound = csvSalesRepIds.Where(s => !salesRepIdSet.Contains(s)).ToList();
            if (salesRepsNotFound.Count > 0)
            {
                throw new InvalidDataException(
                    $"Unknown sales rep ids: {string.Join(", ", salesRepsNotFound)}"
                );
            }

            foreach (var group in csvInvoices.GroupBy(r => r.Id))
            {
                var first = group.First();
                yield return new Invoice
                {
                    Id = group.Key,
                    // TODO: use blob storage so i can set this to whatever i need
                    Date = new DateTimeOffset(
                        DateTime.SpecifyKind(first.Date, DateTimeKind.Unspecified),
                        TimeSpan.FromHours(8)
                    ).UtcDateTime,
                    CustomerId = first.CustomerId,
                    SalesRepId1 = CleanSalesRep(first.SalesRepId1),
                    SalesRepId2 = CleanSalesRep(first.SalesRepId2),
                    SalesRepId3 = CleanSalesRep(first.SalesRepId3),
                    SalesRepId4 = CleanSalesRep(first.SalesRepId4),
                    InvoiceItems = group.Select(r => ToInvoiceItem(r, itemIdDict)).ToList(),
                };
            }
        }

        public override async Task<(long Inserted, long Updated)> InsertToDbAsync(
            IReadOnlyList<Invoice> batch,
            CancellationToken ct
        )
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            var conn = (NpgsqlConnection)_db.Database.GetDbConnection();
            await _db.Database.ExecuteSqlRawAsync(
                $"""CREATE TEMP TABLE tmp_invoices on COMMIT DROP AS SELECT {INVOICE_COLS} FROM "Invoices" WITH NO DATA """,
                ct
            );
            await _db.Database.ExecuteSqlRawAsync(
                $"""CREATE TEMP TABLE tmp_invoice_items on COMMIT DROP AS SELECT {INVOICE_ITEM_COLS} FROM "InvoiceItems" WITH NO DATA """,
                ct
            );
            await using (
                var writer = await conn.BeginBinaryImportAsync(
                    $"COPY tmp_invoices ({INVOICE_COLS}) FROM STDIN (FORMAT BINARY)",
                    ct
                )
            )
            {
                foreach (var i in batch)
                {
                    await writer.StartRowAsync(ct);
                    await writer.WriteAsync(i.Id, ct);
                    await writer.WriteAsync(i.Date, ct);
                    await writer.WriteAsync(i.CustomerId, ct);
                    await writer.WriteAsync(i.SalesRepId1, ct);
                    await writer.WriteAsync(i.SalesRepId2, ct);
                    await writer.WriteAsync(i.SalesRepId3, ct);
                    await writer.WriteAsync(i.SalesRepId4, ct);
                }
                await writer.CompleteAsync(ct);
            }
            await using (
                var writer = await conn.BeginBinaryImportAsync(
                    $"COPY tmp_invoice_items ({INVOICE_ITEM_COLS}) FROM STDIN (FORMAT BINARY)",
                    ct
                )
            )
            {
                foreach (var i in batch)
                {
                    foreach (var r in i.InvoiceItems)
                    {
                        await writer.StartRowAsync(ct);
                        await writer.WriteAsync(r.InvoiceId, ct);
                        await writer.WriteAsync(r.Quantity, ct);
                        await writer.WriteAsync(r.PriceSnapshot, ct);
                        await writer.WriteAsync(r.Discount1, ct);
                        await writer.WriteAsync(r.Discount2, ct);
                        await writer.WriteAsync(r.Discount3, ct);
                        await writer.WriteAsync(r.Discount4, ct);
                        await writer.WriteAsync(r.ItemId, ct);
                    }
                }
                await writer.CompleteAsync(ct);
            }
            await using var cmd = new NpgsqlCommand(
                $"""
                WITH upserted_invoices AS (
                    INSERT INTO "Invoices" AS t ("CreatedAt", {INVOICE_COLS})
                    SELECT now(), {INVOICE_COLS} FROM tmp_invoices
                    ORDER BY "Id"
                    ON CONFLICT ("Id") DO UPDATE SET
                        "Date" = EXCLUDED."Date",
                        "CustomerId" = EXCLUDED."CustomerId",
                        "SalesRepId1" = EXCLUDED."SalesRepId1",
                        "SalesRepId2" = EXCLUDED."SalesRepId2",
                        "SalesRepId3" = EXCLUDED."SalesRepId3",
                        "SalesRepId4" = EXCLUDED."SalesRepId4",
                        "UpdatedAt" = now()
                    WHERE (t."Date", t."CustomerId", t."SalesRepId1", t."SalesRepId2", t."SalesRepId3", t."SalesRepId4")
                        IS DISTINCT FROM
                            (EXCLUDED."Date", EXCLUDED."CustomerId", EXCLUDED."SalesRepId1", EXCLUDED."SalesRepId2", EXCLUDED."SalesRepId3", EXCLUDED."SalesRepId4")
                    RETURNING (xmax = 0) AS inserted_invoices
                ),
                deleted_invoice_items AS (
                    DELETE FROM "InvoiceItems"
                    WHERE "InvoiceId" IN (SELECT "Id" From tmp_invoices)
                    RETURNING 1
                ),
                inserted_invoice_items AS (
                    INSERT INTO "InvoiceItems" ("Id", "CreatedAt", {INVOICE_ITEM_COLS})
                    SELECT gen_random_uuid(), now(), {INVOICE_ITEM_COLS} FROM tmp_invoice_items
                    RETURNING 1
                )
                SELECT
                    (SELECT count(*) FROM upserted_invoices WHERE inserted_invoices),
                    (SELECT count(*) FROM upserted_invoices WHERE NOT inserted_invoices),
                    (SELECT count(*) FROM inserted_invoice_items),
                    (SELECT count(*) FROM deleted_invoice_items)
                """,
                conn
            );
            long inserted = 0;
            long updated = 0;
            await using (var result = await cmd.ExecuteReaderAsync(ct))
            {
                await result.ReadAsync(ct);
                inserted = result.GetInt64(0) + result.GetInt64(2);
                updated = result.GetInt64(1) + result.GetInt64(3);
            }

            await tx.CommitAsync(ct);
            return (inserted, updated);
        }
    }

    [CsvRecord]
    public partial class CsvInvoice
    {
        [CsvColumn("Id")]
        public string Id { get; set; } = string.Empty;

        [CsvColumn("Date")]
        public DateTime Date { get; set; }

        [CsvColumn("Customer Id")]
        public string CustomerId { get; set; } = string.Empty;

        [CsvColumn("SalesRepId1")]
        public string SalesRepId1 { get; set; } = string.Empty;

        [CsvColumn("SalesRepId2")]
        public string SalesRepId2 { get; set; } = string.Empty;

        [CsvColumn("SalesRepId3")]
        public string SalesRepId3 { get; set; } = string.Empty;

        [CsvColumn("SalesRepId4")]
        public string SalesRepId4 { get; set; } = string.Empty;

        [CsvColumn("Quantity")]
        public int Quantity { get; set; }

        [CsvColumn("Price Snapshot")]
        public string PriceSnapshot { get; set; } = string.Empty;

        [CsvColumn("Discount1")]
        public decimal Discount1 { get; set; }

        [CsvColumn("Discount2")]
        public decimal Discount2 { get; set; }

        [CsvColumn("Discount3")]
        public decimal Discount3 { get; set; }

        [CsvColumn("Discount4")]
        public decimal Discount4 { get; set; }

        [CsvColumn("Item Code")]
        public string ItemCode { get; set; } = string.Empty;
    }
}
