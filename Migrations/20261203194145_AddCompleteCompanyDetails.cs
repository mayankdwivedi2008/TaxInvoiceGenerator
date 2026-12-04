using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxInvoiceGenerator.Migrations
{
    /// <inheritdoc />
    public partial class AddCompleteCompanyDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                table: "CompanyProfiles",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlternatePhone",
                table: "CompanyProfiles",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "CompanyProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessType",
                table: "CompanyProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "CompanyProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "CompanyProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IFSCCode",
                table: "CompanyProfiles",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PANNumber",
                table: "CompanyProfiles",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PINCode",
                table: "CompanyProfiles",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationNumber",
                table: "CompanyProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StateCode",
                table: "CompanyProfiles",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TermsAndConditions",
                table: "CompanyProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNumber",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "AlternatePhone",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "BusinessType",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "City",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "IFSCCode",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "PANNumber",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "PINCode",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "RegistrationNumber",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "StateCode",
                table: "CompanyProfiles");

            migrationBuilder.DropColumn(
                name: "TermsAndConditions",
                table: "CompanyProfiles");
        }
    }
}
