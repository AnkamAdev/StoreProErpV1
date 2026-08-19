using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreProERP.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestRequiredFieldUpgrade : Migration
    {
        /// <inheritdoc />
        protected override void Up( MigrationBuilder migrationBuilder)
        {
            // Step 1: Add the new field temporarily as nullable.
            migrationBuilder.AddColumn<string>(
                name: "UpgradeTestCategory",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            // Step 2: Give existing products
            // a meaningful initial value.
            migrationBuilder.Sql("""
        UPDATE Products
        SET UpgradeTestCategory = 'General'
        WHERE UpgradeTestCategory IS NULL;
        """);

            // Step 3: Change the column to NOT NULL.
            migrationBuilder.AlterColumn<string>(
                name: "UpgradeTestCategory",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpgradeTestCategory",
                table: "Products");
        }
    }
}
