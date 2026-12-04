using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxInvoiceGenerator.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyBrandingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "GSTIN",
                table: "CompanyProfiles",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AddColumn<string>(
                name: "LogoPath",
                table: "CompanyProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignaturePath",
                table: "CompanyProfiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StampPath",
                table: "CompanyProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoPath",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "SignaturePath",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "StampPath",
                table: "CompanyProfiles");

            migrationBuilder.AlterColumn<string>(
                name: "GSTIN",
                table: "CompanyProfiles",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);
        }
    }
}
