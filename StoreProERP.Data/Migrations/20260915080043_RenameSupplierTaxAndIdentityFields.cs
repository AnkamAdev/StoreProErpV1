using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreProERP.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameSupplierTaxAndIdentityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GSTIN",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "PAN",
                table: "Suppliers");

            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "Suppliers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxRegistrationNumber",
                table: "Suppliers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "TaxRegistrationNumber",
                table: "Suppliers");

            migrationBuilder.AddColumn<string>(
                name: "GSTIN",
                table: "Suppliers",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PAN",
                table: "Suppliers",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }
    }
}
