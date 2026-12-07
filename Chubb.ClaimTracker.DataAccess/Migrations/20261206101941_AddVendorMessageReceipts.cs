using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chubb.ClaimTracker.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddVendorMessageReceipts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VendorMessageReceipts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdempotencyKey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    MessageId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorMessageReceipts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VendorMessageReceipts_ExpiresAt",
                table: "VendorMessageReceipts",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_VendorMessageReceipts_IdempotencyKey",
                table: "VendorMessageReceipts",
                column: "IdempotencyKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VendorMessageReceipts");
        }
    }
}
