using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pasteBin.Migrations
{
    /// <inheritdoc />
    public partial class AddPasteExpiration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                schema: "dbo",
                table: "Items",
                type: "datetime",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_ExpiresAt",
                schema: "dbo",
                table: "Items",
                column: "ExpiresAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Items_ExpiresAt",
                schema: "dbo",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                schema: "dbo",
                table: "Items");
        }
    }
}
