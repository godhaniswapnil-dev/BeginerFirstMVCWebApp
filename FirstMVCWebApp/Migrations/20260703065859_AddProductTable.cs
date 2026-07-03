using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FirstMVCWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProductTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Productname",
                table: "Products",
                newName: "ProductName");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Products",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Productprice",
                table: "Products",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "Productdescription",
                table: "Products",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "Products",
                newName: "Productname");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Products",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Products",
                newName: "Productprice");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Products",
                newName: "Productdescription");
        }
    }
}
