using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CheeseAndScrewdriver.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCheeseExpiryDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "ExpiryDate",
                table: "Products",
                type: "date",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [Products]
                SET [ExpiryDate] = CASE WHEN [Id] = 2 THEN '20261210' ELSE '20261129' END
                WHERE [Category] = 0 AND [ExpiryDate] IS NULL;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_CheeseExpiryDate",
                table: "Products",
                sql: "[Category] <> 0 OR [ExpiryDate] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_CheeseExpiryDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "Products");
        }
    }
}
