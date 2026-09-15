using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreProERP.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerTaxRegistrationNumberField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GSTIN",
                table: "Customers",
                newName: "TaxRegistrationNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TaxRegistrationNumber",
                table: "Customers",
                newName: "GSTIN");
        }
    }
}
