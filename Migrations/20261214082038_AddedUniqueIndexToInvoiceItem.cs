using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ingestion_api.Migrations
{
    /// <inheritdoc />
    public partial class AddedUniqueIndexToInvoiceItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvoiceItems_InvoiceId",
                table: "InvoiceItems");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId_ItemId",
                table: "InvoiceItems",
                columns: new[] { "InvoiceId", "ItemId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvoiceItems_InvoiceId_ItemId",
                table: "InvoiceItems");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId",
                table: "InvoiceItems",
                column: "InvoiceId");
        }
    }
}
