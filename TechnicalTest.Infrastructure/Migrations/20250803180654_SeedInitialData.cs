using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechnicalTest.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "BusinessCurrency", "OffsetUTC" },
                values: new object[] { 1, "USD", 0 });

            migrationBuilder.InsertData(
                table: "HeadTransactions",
                columns: new[] { "Id", "CompanyId", "Name" },
                values: new object[] { 1, 1, "Default Vendor Head" });

            migrationBuilder.InsertData(
                table: "ProductServices",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "General Service" });

            migrationBuilder.InsertData(
                table: "Vendors",
                columns: new[] { "Id", "AccountNumber", "CompanyId", "Currency", "Email", "HeadTransactionId", "VendorName" },
                values: new object[] { 1, null, 1, "USD", null, 1, "Default Vendor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "HeadTransactions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProductServices",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
