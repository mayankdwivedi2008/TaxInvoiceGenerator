using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxInvoiceGenerator.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "CompanyProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CompanyProfiles");
        }
    }
}
