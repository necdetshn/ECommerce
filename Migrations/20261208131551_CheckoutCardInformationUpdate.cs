using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnet_Eticaret.Migrations
{
    /// <inheritdoc />
    public partial class CheckoutCardInformationUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Number",
                table: "CheckoutCardInformation",
                newName: "CardNumber");

            migrationBuilder.RenameColumn(
                name: "Holder",
                table: "CheckoutCardInformation",
                newName: "CardHolder");

            migrationBuilder.RenameColumn(
                name: "Expire",
                table: "CheckoutCardInformation",
                newName: "CardExpire");

            migrationBuilder.RenameColumn(
                name: "Cvv",
                table: "CheckoutCardInformation",
                newName: "CardCvv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CardNumber",
                table: "CheckoutCardInformation",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "CardHolder",
                table: "CheckoutCardInformation",
                newName: "Holder");

            migrationBuilder.RenameColumn(
                name: "CardExpire",
                table: "CheckoutCardInformation",
                newName: "Expire");

            migrationBuilder.RenameColumn(
                name: "CardCvv",
                table: "CheckoutCardInformation",
                newName: "Cvv");
        }
    }
}
