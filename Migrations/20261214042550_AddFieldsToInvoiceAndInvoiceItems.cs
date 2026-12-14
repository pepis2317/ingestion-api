using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ingestion_api.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsToInvoiceAndInvoiceItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId",
                table: "Invoices");

            migrationBuilder.RenameColumn(
                name: "SalesRepId",
                table: "Invoices",
                newName: "SalesRepId4");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_SalesRepId",
                table: "Invoices",
                newName: "IX_Invoices_SalesRepId4");

            migrationBuilder.RenameColumn(
                name: "Discount",
                table: "InvoiceItems",
                newName: "Discount4");

            migrationBuilder.AddColumn<string>(
                name: "SalesRepId1",
                table: "Invoices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalesRepId2",
                table: "Invoices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalesRepId3",
                table: "Invoices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Discount1",
                table: "InvoiceItems",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Discount2",
                table: "InvoiceItems",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Discount3",
                table: "InvoiceItems",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_SalesRepId1",
                table: "Invoices",
                column: "SalesRepId1");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_SalesRepId2",
                table: "Invoices",
                column: "SalesRepId2");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_SalesRepId3",
                table: "Invoices",
                column: "SalesRepId3");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId1",
                table: "Invoices",
                column: "SalesRepId1",
                principalTable: "SalesReps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId2",
                table: "Invoices",
                column: "SalesRepId2",
                principalTable: "SalesReps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId3",
                table: "Invoices",
                column: "SalesRepId3",
                principalTable: "SalesReps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId4",
                table: "Invoices",
                column: "SalesRepId4",
                principalTable: "SalesReps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId1",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId2",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId3",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId4",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_SalesRepId1",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_SalesRepId2",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_SalesRepId3",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SalesRepId1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SalesRepId2",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SalesRepId3",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "Discount1",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "Discount2",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "Discount3",
                table: "InvoiceItems");

            migrationBuilder.RenameColumn(
                name: "SalesRepId4",
                table: "Invoices",
                newName: "SalesRepId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_SalesRepId4",
                table: "Invoices",
                newName: "IX_Invoices_SalesRepId");

            migrationBuilder.RenameColumn(
                name: "Discount4",
                table: "InvoiceItems",
                newName: "Discount");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SalesReps_SalesRepId",
                table: "Invoices",
                column: "SalesRepId",
                principalTable: "SalesReps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
